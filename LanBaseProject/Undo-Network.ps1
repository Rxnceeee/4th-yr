# Run on either PC when you are finished, by double-clicking Undo-Network.cmd.
# Gives the cable port its automatic address back and closes the firewall openings. The database is not changed.
. "$PSScriptRoot\Network.ps1"
Start-AsAdmin $PSCommandPath

function Find-ChangedPorts {
    Get-NetAdapter -Physical | Where-Object {
        $saved = (Get-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\$($_.InterfaceGuid)" -ErrorAction SilentlyContinue).IPAddress
        $saved -contains $ServerIP -or $saved -contains $ClientIP
    }
}

foreach ($port in @(Find-ChangedPorts)) {
    netsh interface ipv4 set address name=$($port.ifIndex) source=dhcp | Out-Null
    Write-Host "'$($port.Name)' gets its address automatically again."
}
Get-NetFirewallRule -DisplayName 'Student LAN *' -ErrorAction SilentlyContinue | Remove-NetFirewallRule
Write-Host 'Done.' -ForegroundColor Green
Read-Host 'Press Enter to close'