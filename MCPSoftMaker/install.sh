#!/bin/sh
# Installs MCPSoftMaker for the current user of Linux, macOS or another Unix, with its icon among the applications.
# --claude-code also makes the MCP server available in every folder opened with Claude Code.
set -eu

fail() { echo "$1" >&2; exit 1; }

claude_code=no
for option in "$@"; do
    case $option in
        --claude-code) claude_code=yes ;;
        *) fail "Unknown option: $option. The only one is --claude-code." ;;
    esac
done
[ "$(id -u)" != 0 ] || fail 'Install MCPSoftMaker as yourself, without sudo: it only belongs to you.'

here=$(cd "$(dirname "$0")" && pwd)
PATH=$PATH:$HOME/.dotnet:/usr/local/share/dotnet:/opt/homebrew/bin:/usr/local/bin:$HOME/.local/bin
command -v dotnet >/dev/null || fail 'The .NET SDK was not found. Install it from https://dotnet.microsoft.com.'
# The folder of .NET, which an application started from its icon could not find.
dotnet_root=$(dotnet --list-runtimes | sed -n 's/^Microsoft\.NETCore\.App .*\[\(.*\)\/shared\/Microsoft\.NETCore\.App\]$/\1/p' | tail -n 1)
[ -n "$dotnet_root" ] || fail 'The folder of .NET was not found.'

system=$(uname -s)
if [ "$system" = Darwin ]; then
    bundle=$HOME/Applications/MCPSoftMaker.app
    target=$bundle/Contents/MacOS
    start=$target/start
else
    target=$HOME/.local/opt/mcpsoftmaker
    start=$HOME/.local/bin/mcpsoftmaker
fi
if pgrep -f "$target/MCPSoftMaker" >/dev/null 2>&1; then
    fail 'Close MCPSoftMaker, and the Claude Code sessions that use it, before installing.'
fi

# Built in a folder of its own: an open Claude Code session uses the files of the usual one.
build=$(mktemp -d)
trap 'rm -rf "$build"' EXIT
dotnet publish "$here/src/MCPSoftMaker/MCPSoftMaker.csproj" -c Release -o "$build/program" --artifacts-path "$build/work" \
    || fail 'The program could not be built.'
rm -rf "$target"
mkdir -p "$target" "$(dirname "$start")"
cp -R "$build/program/." "$target/"

cat > "$start" <<EOF
#!/bin/sh
export DOTNET_ROOT="\${DOTNET_ROOT:-$dotnet_root}"
exec "$target/MCPSoftMaker" "\$@"
EOF
chmod +x "$start"

if [ "$system" = Darwin ]; then
    mkdir -p "$bundle/Contents/Resources"
    sips -s format icns "$here/src/MCPSoftMaker/softmaker.png" --out "$bundle/Contents/Resources/softmaker.icns" >/dev/null
    cat > "$bundle/Contents/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleName</key><string>MCPSoftMaker</string>
  <key>CFBundleIdentifier</key><string>app.mcpsoftmaker</string>
  <key>CFBundleExecutable</key><string>start</string>
  <key>CFBundleIconFile</key><string>softmaker</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleShortVersionString</key><string>1.0</string>
  <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
EOF
    echo "Installed in $bundle. Open MCPSoftMaker from the Applications folder of your home."
else
    applications=${XDG_DATA_HOME:-$HOME/.local/share}/applications
    mkdir -p "$applications"
    cp "$here/src/MCPSoftMaker/softmaker.png" "$target/softmaker.png"
    cat > "$applications/mcpsoftmaker.desktop" <<EOF
[Desktop Entry]
Type=Application
Name=MCPSoftMaker
Comment=Design programs and have Claude Code write them
Exec="$start"
Icon=$target/softmaker.png
Terminal=false
Categories=Development;
EOF
    echo "Installed in $target. MCPSoftMaker is in the menu of the applications, and $start starts it."
fi

if [ "$claude_code" = yes ]; then
    claude=$(command -v claude) || claude=$(ls -t "$HOME"/.vscode/extensions/anthropic.claude-code-*/resources/native-binary/claude 2>/dev/null | head -n 1)
    [ -n "$claude" ] || fail 'Claude Code was not found.'
    "$claude" mcp add --scope user softmaker -- "$start" --mcp \
        || fail 'Claude Code refused the MCP server. It may already be registered.'
fi
