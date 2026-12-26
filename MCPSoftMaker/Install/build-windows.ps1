# Builds the Windows installer: a self-contained MCPSoftMakerSetup.exe with MCPSoftMaker bundled beside it.
# Run on Windows with the .NET SDK. The result is Install\dist\windows, ready to zip and share.
param([string]$Runtime = 'win-x64')
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$dist = Join-Path $root "dist\windows"
$payload = Join-Path $dist 'payload'
$work = Join-Path ([IO.Path]::GetTempPath()) 'MCPSoftMaker-setup-build'

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory -Force -Path $payload | Out-Null

Write-Host 'Publishing MCPSoftMaker (the program to install)...'
dotnet publish (Join-Path $root '..\src\MCPSoftMaker\MCPSoftMaker.csproj') -c Release -r $Runtime --self-contained true `
    -p:PublishSingleFile=false -o $payload --artifacts-path (Join-Path $work 'app')
if ($LASTEXITCODE -ne 0) { throw 'MCPSoftMaker could not be built.' }

Write-Host 'Publishing the installer...'
dotnet publish (Join-Path $root 'src\MCPSoftMaker.Installer\MCPSoftMaker.Installer.csproj') -c Release -r $Runtime --self-contained true `
    -p:PublishSingleFile=true -o $dist --artifacts-path (Join-Path $work 'setup')
if ($LASTEXITCODE -ne 0) { throw 'The installer could not be built.' }

Write-Host "Done. Share the whole folder: $dist (MCPSoftMakerSetup.exe with its payload folder)."
