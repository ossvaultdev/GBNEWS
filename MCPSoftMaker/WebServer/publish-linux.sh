#!/usr/bin/env bash
# Publishes the store for a Linux server. Output: dist/linux
# Copy it to the server, then use deploy/mcpsoftmaker-store.service and deploy/nginx.conf.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
out="$here/dist/linux"

echo "Publishing MCPSoftMaker store for Linux (linux-x64)..."
dotnet publish "$here/WebServer.csproj" \
    -c Release -r linux-x64 --self-contained false \
    -o "$out"

echo
echo "Done: $out"
echo "Deploy:"
echo "  1. Copy dist/linux to /opt/mcpsoftmaker-store on the server."
echo "  2. Install deploy/mcpsoftmaker-store.service into /etc/systemd/system and enable it."
echo "  3. Put deploy/nginx.conf in place as a reverse proxy with TLS."
echo "Set payment accounts and the legal version with environment variables in the"
echo "systemd unit (never commit secrets)."
