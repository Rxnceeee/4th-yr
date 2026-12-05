# Run this on the SERVER PC (it has VB 2010), after Setup-Server.
# It puts the database password in Connection.vb, builds the student program, and puts it in Client\App.
# Copy the Client\App folder to the client PC and double-click StudentLAN.exe there. The client PC does not need VB 2010.
param([string]$Password, [switch]$NoTest, [switch]$NoPause)
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'Client\StudentLAN\StudentLAN'
$settings = Join-Path $project 'Modules\Connection.vb'
$output = Join-Path $project 'bin\Release'
$app = Join-Path $PSScriptRoot 'Client\App'
$msbuild = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\MSBuild.exe'

try {
    if (-not (Test-Path $settings)) { throw 'The StudentLAN project was not found. Run this file from the LanBaseProject folder.' }
    if (-not (Test-Path $msbuild)) { throw '.NET Framework 4 is not on this PC. Run this on the PC that has VB 2010.' }
    if (Get-Process StudentLAN -ErrorAction SilentlyContinue) { throw 'StudentLAN is running on this PC. Close it, then try again.' }

    while ($Password -notmatch '^[A-Za-z0-9]{8,}$') {
        if ($Password) { Write-Host 'The password has at least 8 letters and numbers, with no spaces or symbols.' -ForegroundColor Yellow }
        $Password = Read-Host 'Type the database password you chose in Setup-Server'
    }

    if (-not $NoTest) {
        Write-Host 'Checking the password with SQL Server on this PC...'
        $test = New-Object Data.SqlClient.SqlConnection "Data Source=127.0.0.1,1433;Initial Catalog=StudentDB;User ID=student_app;Password=$Password;Connect Timeout=5"
        try { $test.Open(); $test.Close() }
        catch [Data.SqlClient.SqlException] {
            if ($_.Exception.Number -eq 18456) { throw 'SQL Server refused that password. Type the one you chose in Setup-Server, or run Setup-Server again to choose a new one.' }
            if ($_.Exception.Number -eq 4060) { throw 'StudentDB was not found. Run Server\StudentDatabase.sql in SSMS, then Setup-Server.' }
            throw 'SQL Server on this PC cannot be reached on port 1433. Run Server\Setup-Server.cmd first.'
        }
        Write-Host 'The password is right.' -ForegroundColor Green
    }

    Write-Host 'Putting the password in Modules\Connection.vb...'
    $text = [IO.File]::ReadAllText($settings)
    $line = '(Public Const DatabasePassword As String = )"[^"]*"'
    if ($text -notmatch $line) { throw 'The DatabasePassword line in Connection.vb was changed. Put it back as: Public Const DatabasePassword As String = ""' }
    [IO.File]::WriteAllText($settings, [regex]::Replace($text, $line, "`$1`"$Password`""), (New-Object Text.UTF8Encoding $true))

    Write-Host 'Building StudentLAN...'
    & $msbuild (Join-Path $project 'StudentLAN.vbproj') /t:Rebuild /p:Configuration=Release /p:Platform=x86 /v:minimal /nologo
    if ($LASTEXITCODE -ne 0) { throw 'The build failed. The errors are above.' }

    Write-Host 'Copying the program to Client\App...'
    New-Item -ItemType Directory -Force $app | Out-Null
    Get-ChildItem $app -File | ForEach-Object { [IO.File]::Delete($_.FullName) }
    foreach ($file in 'StudentLAN.exe', 'StudentLAN.exe.config', 'Guna.UI2.dll') { Copy-Item (Join-Path $output $file) $app }
    [IO.File]::WriteAllText((Join-Path $app 'READ ME.txt'), "Student LAN program, built $(Get-Date -Format 'MMM d, yyyy h:mm tt').`r`n`r`n" + `
        "1. Copy this whole App folder to the client PC.`r`n2. On the client PC, run Client\Setup-Client.cmd once.`r`n3. Double-click StudentLAN.exe.`r`n`r`n" + `
        "Keep the three files together. VB 2010 is not needed on the client PC.`r`nIf the database password changes, run Build-App.cmd on the server PC again and copy this folder again.`r`n")

    Write-Host "`nThe program is ready in Client\App." -ForegroundColor Green
    Write-Host 'Copy that folder to the client PC (USB is fine) and double-click StudentLAN.exe there.'
}
catch { Write-Host "`nBuild stopped: $($_.Exception.Message)" -ForegroundColor Red; if ($NoPause) { exit 1 } }
if (-not $NoPause) { Read-Host 'Press Enter to close' }
