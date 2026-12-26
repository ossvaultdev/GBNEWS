# Publishes the store for a Windows server (IIS or a standalone service).
# Output: dist\windows — copy it to the server and point IIS or Kestrel at it.
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$out = Join-Path $here "dist\windows"

Write-Host "Publishing MCPSoftMaker store for Windows (win-x64)..."
dotnet publish (Join-Path $here "WebServer.csproj") `
    -c Release -r win-x64 --self-contained false `
    -o $out

Write-Host ""
Write-Host "Done: $out"
Write-Host "Deploy:"
Write-Host "  - IIS: create a site whose physical path is this folder (web.config is included)."
Write-Host "  - Standalone: run MCPSoftMakerStore.exe behind a reverse proxy on port 80/443."
Write-Host "Set the payment accounts and legal version with environment variables or"
Write-Host "an appsettings.Production.json on the server (never commit secrets)."
