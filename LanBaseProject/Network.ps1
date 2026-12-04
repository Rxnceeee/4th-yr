# Shared by the setup scripts. You do not need to open this file.
$ServerIP = '192.168.10.200'
$ClientIP = '192.168.10.201'
$Cable = '192.168.10.0/24'

# Network and SQL Server settings need administrator rights.
function Start-AsAdmin($script) {
    $user = [Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()
    if ($user.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) { return }
    Start-Process powershell.exe -Verb RunAs -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$script`""
    exit
}

# The network port that the cable is plugged into.
function Get-CablePort {
    $ports = @(Get-NetAdapter -Physical | Where-Object { $_.MediaType -eq '802.3' -and $_.Status -eq 'Up' })
    if ($ports.Count -eq 0) { throw 'No cable was found. Connect the two PCs with the cable, turn both on, and try again.' }
    if ($ports.Count -eq 1) { return $ports[0] }
    Write-Host 'This PC has more than one cable connected:'
    for ($i = 0; $i -lt $ports.Count; $i++) { Write-Host "  $($i + 1). $($ports[$i].Name) - $($ports[$i].InterfaceDescription)" }
    $choice = Read-Host 'Type the number of the one that goes to the other PC'
    if ($choice -notmatch '^\d+$' -or [int]$choice -lt 1 -or [int]$choice -gt $ports.Count) { throw 'That number is not in the list.' }
    return $ports[[int]$choice - 1]
}

function Confirm-Change($port, $address, $more) {
    $now = (Get-NetIPAddress -InterfaceIndex $port.ifIndex -AddressFamily IPv4 -ErrorAction SilentlyContinue | ForEach-Object { $_.IPAddress }) -join ', '
    Write-Host "`nThis will change the cable port '$($port.Name)' from $now to $address."
    Write-Host 'That port will have no internet until you run Undo-Network. Wi-Fi is not changed.'
    if ($more) { Write-Host $more }
    if ((Read-Host 'Continue? (Y/N)') -notmatch '^[Yy]') { throw 'You chose not to continue. Nothing was changed.' }
}

function Set-CableAddress($port, $address) {
    $other = Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.IPAddress -like '192.168.10.*' -and $_.InterfaceIndex -ne $port.ifIndex } | Select-Object -First 1
    if ($other) { throw "'$($other.InterfaceAlias)' already uses the same kind of address ($($other.IPAddress)). Disconnect it, then try again." }
    Write-Host "Setting the address to $address..."
    netsh interface ipv4 set address name=$($port.ifIndex) source=static address=$address mask=255.255.255.0 gateway=none | Out-Null
    for ($i = 0; $i -lt 20; $i++) {
        Start-Sleep -Milliseconds 500
        $state = (Get-NetIPAddress -InterfaceIndex $port.ifIndex -IPAddress $address -ErrorAction SilentlyContinue).AddressState
        if ($state -eq 'Preferred') { return }
        if ($state -eq 'Duplicate') { throw "The other PC already uses $address. Run Setup-Server on one PC and Setup-Client on the other." }
    }
    throw "The address $address could not be set."
}

# Lets the other PC in through the Windows firewall, and nobody else.
function Open-Firewall($name, $rule) {
    Get-NetFirewallRule -DisplayName $name -ErrorAction SilentlyContinue | Remove-NetFirewallRule
    New-NetFirewallRule -DisplayName $name -Direction Inbound -RemoteAddress $Cable -Action Allow @rule | Out-Null
}
function Open-Ping { Open-Firewall 'Student LAN ping' @{ Protocol = 'ICMPv4'; IcmpType = '8' } }