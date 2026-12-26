# MCPSoftMaker installers

This folder holds a graphical, wizard-style installer for MCPSoftMaker, written in
C# and Avalonia so that the same program runs on **Windows, Linux and macOS**. Each
operating system gets its own build, with the MCPSoftMaker executable compiled for
that operating system bundled beside the installer.

The wizard can:

- **Install** MCPSoftMaker for the current user (no administrator rights needed);
- **Repair** an existing installation by writing the files again;
- **Uninstall** MCPSoftMaker, its shortcuts and its editor registrations.

A **language picker at the top right** switches the whole wizard between the eleven
languages of MCPSoftMaker (English, French, German, Italian, Spanish, Portuguese,
Chinese, Japanese, Arabic — right to left —, Russian and Hindi).

During an install or a repair the wizard can add the MCPSoftMaker tools to:

- **Claude Code** (`claude mcp add --scope user softmaker -- <program> --mcp`);
- **Claude Desktop** (its `claude_desktop_config.json`);
- **Visual Studio Code** (the user `mcp.json`);
- **Visual Studio** (the user `~/.mcp.json`).

MCPSoftMaker itself works **without Claude Code**: you can design, scaffold, edit in
your own editor, run, export and import without it. These integrations only let an
assistant drive MCPSoftMaker through its MCP server.

## Where it installs

| System  | Program folder                                            | Shortcut |
|---------|-----------------------------------------------------------|----------|
| Windows | `%LOCALAPPDATA%\Programs\MCPSoftMaker`                     | Desktop `.lnk` |
| Linux   | `~/.local/opt/mcpsoftmaker`                               | Desktop entry + applications menu |
| macOS   | `~/Applications/MCPSoftMaker.app`                         | The app bundle |

## Building the three installers

Each build publishes MCPSoftMaker **self-contained** (the .NET runtime is included, so
the user needs nothing installed) into a `payload/` folder, then publishes the
installer as a single file beside it. Share the whole `dist/<system>` folder.

```sh
# On Windows (PowerShell)
Install\build-windows.ps1

# On Linux
Install/build-linux.sh            # linux-x64 by default

# On macOS
Install/build-macos.sh            # osx-arm64 on Apple silicon, osx-x64 on Intel
Install/build-macos.sh osx-x64    # force Intel
```

The installer finds its `payload/` folder beside its own executable at run time, so
keep the two together. For a quick test from source, put a published MCPSoftMaker in
`src/MCPSoftMaker.Installer/payload/` and run `dotnet run` in that project.

## The code

- `src/MCPSoftMaker.Installer/Core/InstallPaths.cs` — per-system folders and shortcuts.
- `src/MCPSoftMaker.Installer/Core/InstallerEngine.cs` — copy, repair and remove.
- `src/MCPSoftMaker.Installer/Core/Integrations.cs` — Claude Code, Claude Desktop, VS Code and Visual Studio.
- `src/MCPSoftMaker.Installer/Core/Strings.cs` — the wizard's texts in the eleven languages.
- `src/MCPSoftMaker.Installer/Views/InstallerWindow.axaml` — the wizard window.
