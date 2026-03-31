param(
    [switch]$KeepApiOpen
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSCommandPath
$apiProject = Join-Path $root "baitaptuan8\baitaptuan8.csproj"
$winFormsProject = Join-Path $root "BookManagerWinForms\BookManagerWinForms.csproj"
$apiUrl = "http://localhost:9999/"

function Test-BookApi {
    try {
        $null = Invoke-RestMethod -Uri $apiUrl -TimeoutSec 2
        return $true
    }
    catch {
        return $false
    }
}

$apiStartedByScript = $false
$apiProcess = $null

try {
    if (-not (Test-BookApi)) {
        Write-Host "Dang khoi dong BookAPI tren port 9999..."

        $apiCommand = "Set-Location '$root'; dotnet run --project '$apiProject'"
        $apiProcess = Start-Process -FilePath "powershell" -ArgumentList @("-NoExit", "-Command", $apiCommand) -PassThru
        $apiStartedByScript = $true

        $isReady = $false
        for ($i = 0; $i -lt 30; $i++) {
            Start-Sleep -Seconds 1
            if (Test-BookApi) {
                $isReady = $true
                break
            }
        }

        if (-not $isReady) {
            throw "BookAPI khong khoi dong duoc tren http://localhost:9999."
        }
    }
    else {
        Write-Host "BookAPI da dang chay san tren http://localhost:9999."
    }

    Write-Host "Dang mo Windows Forms..."
    & dotnet run --project $winFormsProject
}
finally {
    if ($apiStartedByScript -and -not $KeepApiOpen -and $apiProcess -and -not $apiProcess.HasExited) {
        Stop-Process -Id $apiProcess.Id -Force
    }
}
