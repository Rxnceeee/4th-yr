# Run on the SERVER PC only, by double-clicking Setup-Server.cmd.
# Lets the client PCs (192.168.10.x) reach the clinic database on port 1433.
# Safe to run again, for example to change the database password.
$instance = 'SQL2019'
$login = 'clinic_app'
$clients = '192.168.10.0/24'

$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $admin) {
    Start-Process powershell.exe -Verb RunAs -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    exit
}

$ErrorActionPreference = 'Stop'
try {
    $secure = Read-Host "Choose a password for the database login '$login' (client PCs will ask for it once)" -AsSecureString
    $password = (New-Object Net.NetworkCredential '', $secure).Password

    Write-Host 'Turning on network access for SQL Server...'
    $id = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL').$instance
    $key = "HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\$id\MSSQLServer"
    Set-ItemProperty $key LoginMode 2
    Set-ItemProperty "$key\SuperSocketNetLib\Tcp" Enabled 1
    Set-ItemProperty "$key\SuperSocketNetLib\Tcp\IPAll" TcpPort '1433'
    Set-ItemProperty "$key\SuperSocketNetLib\Tcp\IPAll" TcpDynamicPorts ''
    Restart-Service "MSSQL`$$instance" -Force

    Write-Host 'Creating the database and login...'
    $con = New-Object Data.SqlClient.SqlConnection "Data Source=.\$instance;Initial Catalog=master;Integrated Security=True;Connect Timeout=60"
    $con.Open()
    $script = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..\DentalClinic\Database.sql'))
    foreach ($batch in ($script -split '(?m)^GO\s*$')) {
        if ($batch.Trim()) { $cmd = $con.CreateCommand(); $cmd.CommandText = $batch; [void]$cmd.ExecuteNonQuery() }
    }
    $cmd = $con.CreateCommand()
    $cmd.CommandText = @"
DECLARE @sql NVARCHAR(MAX) = CASE WHEN SUSER_ID('$login') IS NULL THEN N'CREATE' ELSE N'ALTER' END
    + N' LOGIN $login WITH PASSWORD = ' + QUOTENAME(@password, '''');
EXEC (@sql);
USE DentalClinicDB;
IF USER_ID('$login') IS NULL CREATE USER $login FOR LOGIN $login;
ALTER ROLE db_datareader ADD MEMBER $login;
ALTER ROLE db_datawriter ADD MEMBER $login;
"@
    [void]$cmd.Parameters.AddWithValue('@password', $password)
    [void]$cmd.ExecuteNonQuery()
    $con.Close()

    Write-Host 'Opening port 1433 for the client PCs only...'
    Get-NetFirewallRule -DisplayName 'Dental Clinic database' -ErrorAction SilentlyContinue | Remove-NetFirewallRule
    New-NetFirewallRule -DisplayName 'Dental Clinic database' -Direction Inbound -Protocol TCP -LocalPort 1433 -RemoteAddress $clients -Action Allow | Out-Null

    Write-Host "`nDone. On each client PC, connect to 192.168.10.200,1433 with the login $login." -ForegroundColor Green
}
catch { Write-Host "`nSetup stopped: $($_.Exception.Message)" -ForegroundColor Red }
Read-Host 'Press Enter to close'
