# Run on the SERVER PC by double-clicking Setup-Server.cmd.
# Safe to run again, for example to change the database password.
try { . "$PSScriptRoot\..\Network.ps1" } catch { }
if (-not $ServerIP) { Read-Host 'Network.ps1 is missing. Copy the whole LanBaseProject folder to this PC. Press Enter to close'; exit }
Start-AsAdmin $PSCommandPath
$ErrorActionPreference = 'Stop'
$login = 'student_app'

function Get-Source($instance) { if ($instance -eq 'MSSQLSERVER') { '.' } else { ".\$instance" } }
function Get-ServiceName($instance) { if ($instance -eq 'MSSQLSERVER') { $instance } else { "MSSQL`$$instance" } }

# The SQL Server where StudentDatabase.sql was run.
function Find-Instance {
    $key = Get-Item 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL' -ErrorAction SilentlyContinue
    if (-not $key) { throw 'SQL Server is not installed on this PC.' }
    $found = @(foreach ($name in $key.GetValueNames()) {
        if ((Get-Service (Get-ServiceName $name)).Status -ne 'Running') { continue }
        $con = New-Object Data.SqlClient.SqlConnection "Data Source=$(Get-Source $name);Integrated Security=True;Connect Timeout=10"
        try {
            $con.Open()
            $cmd = $con.CreateCommand()
            $cmd.CommandText = "SELECT ISNULL(DB_ID('StudentDB'), 0)"
            if ($cmd.ExecuteScalar() -gt 0) { $name }
        } catch { Write-Host "Could not look in $name`: $($_.Exception.InnerException.Message)" } finally { $con.Close() }
    })
    if ($found.Count -eq 0) { throw 'StudentDB was not found. Open SSMS, run StudentDatabase.sql, then try again.' }
    if ($found.Count -eq 1) { return $found[0] }
    $choice = Read-Host "StudentDB is in more than one SQL Server ($($found -join ', ')). Type the name of the one to use"
    if ($found -notcontains $choice) { throw 'That name is not in the list.' }
    return $choice
}

try {
    $instance = Find-Instance
    $service = Get-ServiceName $instance
    Write-Host "SQL Server: $instance"
    $mine = (Get-CimInstance Win32_Service -Filter "Name='$service'").ProcessId
    if (Get-NetTCPConnection -LocalPort 1433 -State Listen -ErrorAction SilentlyContinue | Where-Object { $_.OwningProcess -ne $mine }) {
        throw 'Another program on this PC, probably another SQL Server, already uses port 1433. Run StudentDatabase.sql in that SQL Server instead, and delete StudentDB from this one.'
    }

    $port = Get-CablePort
    Confirm-Change $port $ServerIP "SQL Server $instance will restart, so close the programs that use it."
    do { $password = Read-Host "`nChoose a database password (at least 8 letters and numbers, no spaces or symbols)" } until ($password -match '^[A-Za-z0-9]{8,}$')

    Set-CableAddress $port $ServerIP

    Write-Host 'Creating the database login...'
    $con = New-Object Data.SqlClient.SqlConnection "Data Source=$(Get-Source $instance);Initial Catalog=StudentDB;Integrated Security=True"
    $con.Open()
    $cmd = $con.CreateCommand()
    $cmd.CommandText = @"
DECLARE @sql NVARCHAR(MAX);
SET @sql = CASE WHEN SUSER_ID('$login') IS NULL THEN N'CREATE' ELSE N'ALTER' END + N' LOGIN $login WITH PASSWORD = ' + QUOTENAME(@password, '''');
EXEC (@sql);
IF USER_ID('$login') IS NULL CREATE USER $login FOR LOGIN $login;
GRANT SELECT, INSERT ON dbo.students TO $login;
"@
    [void]$cmd.Parameters.AddWithValue('@password', $password)
    [void]$cmd.ExecuteNonQuery()
    $con.Close()

    Write-Host 'Turning on network access for SQL Server...'
    $id = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL').$instance
    $key = "HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server\$id\MSSQLServer"
    Set-ItemProperty $key LoginMode 2
    Set-ItemProperty "$key\SuperSocketNetLib\Tcp" Enabled 1
    Set-ItemProperty "$key\SuperSocketNetLib\Tcp\IPAll" TcpPort '1433'
    Set-ItemProperty "$key\SuperSocketNetLib\Tcp\IPAll" TcpDynamicPorts ''
    Restart-Service $service -Force

    Write-Host 'Letting the client PC in...'
    Open-Firewall 'Student LAN database' @{ Protocol = 'TCP'; LocalPort = '1433' }
    Open-Ping

    Write-Host 'Testing the connection...'
    for ($i = 1; $true; $i++) {
        $test = New-Object Data.SqlClient.SqlConnection "Data Source=$ServerIP,1433;Initial Catalog=StudentDB;User ID=$login;Password=$password;Connect Timeout=5"
        try { $test.Open(); $test.Close(); break } catch { if ($i -eq 10) { throw }; Start-Sleep 2 }
    }
    Write-Host "`nThe server is ready." -ForegroundColor Green
    Write-Host 'Now run Setup-Client on the other PC. Use this password in Connection.vb.'
}
catch { Write-Host "`nSetup stopped: $($_.Exception.Message)" -ForegroundColor Red }
Read-Host 'Press Enter to close'