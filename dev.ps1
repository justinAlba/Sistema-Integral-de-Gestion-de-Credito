# Lanza backend + frontend asignando en cada ejecución el primer puerto libre.
# El puerto real del backend se escribe en frontend/.env.local para que el
# frontend siempre apunte a la API que acaba de arrancar.
#
#   .\dev.ps1                 -> backend desde 5076, frontend desde 5173 (solo localhost)
#   .\dev.ps1 -BackendPort 6000 -FrontendPort 4000
#   .\dev.ps1 -Lan             -> además escucha en la red local (otra máquina puede
#                                 entrar por http://<tu-ip-lan>:<puerto-frontend>).
#                                 Requiere permitir el puerto en el Firewall de Windows
#                                 (perfil privado) la primera vez que lo pida.

param(
    [int]$BackendPort = 5076,
    [int]$FrontendPort = 5173,
    [int]$MaxIntentos = 50,
    [switch]$Lan
)

$ErrorActionPreference = 'Stop'
$raiz = $PSScriptRoot

function Test-PuertoLibre {
    param([int]$Puerto)
    # Get-NetTCPConnection sólo ve sockets del stack local; basta para dev.
    $enUso = Get-NetTCPConnection -State Listen -LocalPort $Puerto -ErrorAction SilentlyContinue
    return $null -eq $enUso
}

function Get-PuertoLibre {
    param([int]$Desde, [string]$Nombre)
    for ($p = $Desde; $p -lt ($Desde + $MaxIntentos); $p++) {
        if (Test-PuertoLibre -Puerto $p) {
            if ($p -ne $Desde) {
                Write-Host "  $Nombre : $Desde ocupado, uso $p" -ForegroundColor Yellow
            }
            return $p
        }
    }
    throw "No hay puerto libre para $Nombre entre $Desde y $($Desde + $MaxIntentos)."
}

Write-Host "Resolviendo puertos..." -ForegroundColor Cyan
$apiPort = Get-PuertoLibre -Desde $BackendPort -Nombre 'backend'
$webPort = Get-PuertoLibre -Desde $FrontendPort -Nombre 'frontend'

# Con -Lan, Kestrel escucha en todas las interfaces (0.0.0.0) pero el frontend necesita
# la IP real de la máquina para llamar a la API -- "0.0.0.0" no sirve como destino desde
# otra máquina. Sin -Lan, todo sigue atado a localhost como antes.
$bindHost = if ($Lan) { '0.0.0.0' } else { 'localhost' }
$apiHost = 'localhost'
if ($Lan) {
    $apiHost = Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue |
        Where-Object {
            $_.IPAddress -notlike '169.254.*' -and
            $_.InterfaceAlias -notmatch 'Loopback|vEthernet|WSL'
        } |
        Select-Object -First 1 -ExpandProperty IPAddress
    if (-not $apiHost) {
        throw "-Lan: no se pudo detectar una IP de LAN. Revisá el adaptador de red o levantá sin -Lan."
    }
}

$apiUrlBind = "http://${bindHost}:$apiPort"       # a qué interfaces escucha Kestrel
$apiUrl = "http://${apiHost}:$apiPort"            # lo que el frontend usa para llamar a la API

# El frontend lee VITE_API_BASE_URL en build/dev; .env.local tiene prioridad
# sobre .env y está ignorado por git.
$envLocal = Join-Path $raiz 'frontend\.env.local'
"VITE_API_BASE_URL=$apiUrl/api" | Out-File -FilePath $envLocal -Encoding utf8 -NoNewline

Write-Host "  backend  -> $apiUrl" -ForegroundColor Green
Write-Host "  frontend -> http://${apiHost}:$webPort" -ForegroundColor Green
if ($Lan) {
    Write-Host "  (LAN: escuchando en 0.0.0.0, compartí la URL de arriba con la otra máquina)" -ForegroundColor Yellow
}

$apiDir = Join-Path $raiz 'backend\SIGEC.API'
$webDir = Join-Path $raiz 'frontend'

# ASPNETCORE_URLS gana sobre applicationUrl de launchSettings.json. Se define en
# esta sesión para que el proceso hijo lo herede (-Environment no existe en PS 5.1).
$env:ASPNETCORE_URLS = $apiUrlBind
$env:ASPNETCORE_ENVIRONMENT = 'Development'
# --no-launch-profile: el perfil "http" de launchSettings.json trae su propio
# applicationUrl (http://localhost:5076) que le gana a ASPNETCORE_URLS seteado
# arriba -- con -Lan el bind quedaba pegado a localhost aunque quisiéramos 0.0.0.0.
# ASPNETCORE_ENVIRONMENT ya lo ponemos nosotros como variable de entorno, así que
# no perdemos nada del perfil.
$backend = Start-Process -FilePath 'dotnet' `
    -ArgumentList 'run', '--project', $apiDir, '--no-launch-profile' `
    -WorkingDirectory $apiDir -NoNewWindow -PassThru

# --strictPort: si el puerto ya no estuviera libre preferimos fallar a que Vite
# se mueva por su cuenta y quede desalineado con lo que ya escribimos arriba.
$frontendArgs = @('run', 'dev', '--', '--port', $webPort, '--strictPort')
if ($Lan) { $frontendArgs += @('--host', '0.0.0.0') }
$frontend = Start-Process -FilePath 'npm.cmd' `
    -ArgumentList $frontendArgs `
    -WorkingDirectory $webDir -NoNewWindow -PassThru

Write-Host "`nCtrl+C para detener ambos." -ForegroundColor Cyan
try {
    Wait-Process -Id $backend.Id, $frontend.Id
}
finally {
    foreach ($p in @($backend, $frontend)) {
        if ($p -and -not $p.HasExited) { Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue }
    }
}
