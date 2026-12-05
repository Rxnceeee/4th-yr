# Run on the CLIENT PC by double-clicking Setup-Client.cmd, after Setup-Server is done on the server.
try { . "$PSScriptRoot\..\Network.ps1" } catch { }
if (-not $ServerIP) { Read-Host 'Network.ps1 is missing. Copy the whole LanBaseProject folder to this PC. Press Enter to close'; exit }
Start-AsAdmin $PSCommandPath
$ErrorActionPreference = 'Stop'

function Test-Server {
    $tcp = New-Object Net.Sockets.TcpClient
    try { return $tcp.ConnectAsync($ServerIP, 1433).Wait(3000) } catch { return $false } finally { $tcp.Close() }
}

try {
    $port = Get-CablePort
    Confirm-Change $port $ClientIP
    Set-CableAddress $port $ClientIP
    Open-Ping

    Write-Host "Looking for the server at $ServerIP..."
    if (Test-Server) {
        Write-Host "`nThe client can reach the server." -ForegroundColor Green
        Write-Host 'Now double-click StudentLAN.exe in the App folder you copied from the server PC (Build-App makes it).'
    }
    elseif (Test-Connection $ServerIP -Count 2 -Quiet) { throw 'The server PC answers, but its SQL Server does not. Run Setup-Server on the server PC, then try again.' }
    else { throw 'The server PC does not answer. Check the cable, and run Setup-Server on the server PC first.' }
}
catch { Write-Host "`nSetup stopped: $($_.Exception.Message)" -ForegroundColor Red }
Read-Host 'Press Enter to close'