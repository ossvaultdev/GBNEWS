#!/bin/sh
# Builds the macOS installer: a self-contained MCPSoftMakerSetup with MCPSoftMaker bundled beside it.
# Run on macOS with the .NET SDK. Pass osx-arm64 (Apple silicon) or osx-x64 (Intel); the default is the Mac's own.
set -eu
default=osx-x64
[ "$(uname -m)" = arm64 ] && default=osx-arm64
runtime=${1:-$default}
root=$(cd "$(dirname "$0")" && pwd)
dist="$root/dist/macos"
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
