$ErrorActionPreference = "Stop"

$projectPath = Join-Path $PSScriptRoot "NightCamp.csproj"
$outputDirectory = Join-Path $PSScriptRoot "Build"
$clientDirectory = Join-Path $outputDirectory "NightCamp"
$publishDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ("NightCamp-publish-" + [Guid]::NewGuid().ToString("N"))

try {
    New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
    New-Item -ItemType Directory -Path $clientDirectory -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $clientDirectory "BrowserData") -Force | Out-Null

    & dotnet publish $projectPath -c Release -r win-x64 --self-contained true -o $publishDirectory
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }

    $executablePath = Join-Path $publishDirectory "Night Camp.exe"
    if (-not (Test-Path $executablePath)) {
        throw "Published executable was not found: $executablePath"
    }

    $legacyExecutablePath = Join-Path $clientDirectory "NightCamp.exe"
    if (Test-Path -LiteralPath $legacyExecutablePath) {
        Remove-Item -LiteralPath $legacyExecutablePath -Force
    }

    Copy-Item $executablePath $clientDirectory -Force
    Copy-Item (Join-Path $PSScriptRoot "README.md") $clientDirectory -Force

    Write-Output "Client folder created: $clientDirectory"
    Write-Output "WebView2 Runtime: installed Windows runtime"
}
finally {
    if (Test-Path $publishDirectory) {
        Remove-Item -LiteralPath $publishDirectory -Recurse -Force
    }
}
