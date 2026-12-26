#!/bin/sh
# Builds the Linux installer: a self-contained MCPSoftMakerSetup with MCPSoftMaker bundled beside it.
# Run on Linux with the .NET SDK. The result is Install/dist/linux, ready to tar and share.
set -eu
runtime=${1:-linux-x64}
root=$(cd "$(dirname "$0")" && pwd)
dist="$root/dist/linux"
payload="$dist/payload"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

rm -rf "$dist"
mkdir -p "$payload"

echo 'Publishing MCPSoftMaker (the program to install)...'
dotnet publish "$root/../src/MCPSoftMaker/MCPSoftMaker.csproj" -c Release -r "$runtime" --self-contained true \
    -p:PublishSingleFile=false -o "$payload" --artifacts-path "$work/app"

echo 'Publishing the installer...'
dotnet publish "$root/src/MCPSoftMaker.Installer/MCPSoftMaker.Installer.csproj" -c Release -r "$runtime" --self-contained true \
    -p:PublishSingleFile=true -o "$dist" --artifacts-path "$work/setup"
chmod +x "$dist/MCPSoftMakerSetup" 2>/dev/null || true

echo "Done. Share the whole folder: $dist (MCPSoftMakerSetup with its payload folder)."
