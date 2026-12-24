# Installs MCPSoftMaker for the current user, with an icon on the desktop.
# -ClaudeCode also makes the MCP server available in every folder opened with Claude Code.
param([switch]$ClaudeCode)
$ErrorActionPreference = 'Stop'

$target = Join-Path $env:LOCALAPPDATA 'Programs\MCPSoftMaker'
$program = Join-Path $target 'MCPSoftMaker.exe'
if (Get-Process MCPSoftMaker -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $program }) {
    throw 'Close MCPSoftMaker, and the Claude Code sessions that use it, before installing.'
}

# Built in a folder of its own: an open Claude Code session holds the files of the usual one.
$build = Join-Path ([IO.Path]::GetTempPath()) 'MCPSoftMaker-build'
dotnet publish (Join-Path $PSScriptRoot 'src\MCPSoftMaker\MCPSoftMaker.csproj') -c Release -o $target --artifacts-path $build
if ($LASTEXITCODE -ne 0) { throw 'The program could not be built.' }

$shortcut = (New-Object -ComObject WScript.Shell).CreateShortcut(
    (Join-Path ([Environment]::GetFolderPath('Desktop')) 'MCPSoftMaker.lnk'))
$shortcut.TargetPath = $program
$shortcut.WorkingDirectory = $target
$shortcut.Description = 'Design programs and have Claude Code write them'
$shortcut.Save()
Write-Host "Installed in $target. The MCPSoftMaker icon is on the desktop."

if ($ClaudeCode) {
    $claude = (Get-Command claude -ErrorAction SilentlyContinue).Source
    if (-not $claude) {
        # The Claude Code extension of Visual Studio Code contains the same program.
        $claude = Get-ChildItem "$env:USERPROFILE\.vscode\extensions\anthropic.claude-code-*\resources\native-binary\claude.exe" -ErrorAction SilentlyContinue |
            Sort-Object LastWriteTime | Select-Object -Last 1 -ExpandProperty FullName
    }
    if (-not $claude) { throw 'Claude Code was not found.' }
    & $claude mcp add --scope user softmaker -- $program --mcp
    if ($LASTEXITCODE -ne 0) { throw 'Claude Code refused the MCP server. It may already be registered.' }
}
