# MCPSoftMaker: installation guide

**English** | [Français](fr/Installation.md) | [Deutsch](de/Installation.md) | [Italiano](it/Installation.md) | [Español](es/Installation.md) | [Português](pt/Installation.md) | [中文](zh/Installation.md) | [日本語](ja/Installation.md) | [العربية](ar/Installation.md) | [Русский](ru/Installation.md) | [हिन्दी](hi/Installation.md)

MCPSoftMaker is a program with a window and an MCP server for Claude. Once it is installed, Claude Code can create and change your designs with its tools. One program installs everything: .NET is not needed, nor are administrator rights.

**Demo and license key.** These installers hold the normal version of MCPSoftMaker. Without a license key it is a demo: every function, for 10 minutes. Then you wait 10 minutes before you start it again. The 10 minutes go on when the window is closed, and the MCP server shares them. Your projects are saved, and the programs that you make have no time limit. With a license key, entered at the start, there is no time limit. If you have the older program “MCPSoftMaker Demo”, uninstall it: your projects stay.

## 1. Download the installer

| System | Installer |
| --- | --- |
| Windows 10 or 11, 64-bit | [WINDOWS/MCPSoftMakerSetup.exe](../Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| Linux with a graphical desktop, 64-bit (x64) | [LINUX/MCPSoftMakerSetup](../Installation/LINUX/MCPSoftMakerSetup) |
| macOS, Apple silicon (M1 or later) | [MACOS/MCPSoftMakerSetup-AppleSilicon](../Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) |
| macOS, Intel processor | [MACOS/MCPSoftMakerSetup-Intel](../Installation/MACOS/MCPSoftMakerSetup-Intel) |

On the page of the file, click **Download raw file**.

To check the file, compare its SHA-256 with the one in [SHA256SUMS](../Installation/SHA256SUMS).

## 2. Start the installer

### Windows

Double-click `MCPSoftMakerSetup.exe`. The installer is not signed: if Windows shows a blue warning, click **More info**, then **Run anyway**.

### Linux

In a terminal, in the folder of the download:

```
chmod +x MCPSoftMakerSetup
./MCPSoftMakerSetup
```

If the window does not open on Debian or Ubuntu, install its libraries:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

In a terminal, in the folder of the download. The second command is needed because Apple has not checked the installer. On an Intel Mac, replace `AppleSilicon` with `Intel`.

```
chmod +x MCPSoftMakerSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerSetup-AppleSilicon
./MCPSoftMakerSetup-AppleSilicon
```

## 3. Follow the steps

1. Choose your language at the top right.
2. Click **Install**.
3. Read the legal notice, accept it, then click **Next**.
4. Keep **Claude Code** checked to add the MCP server. You can also add **Claude Desktop**, **Visual Studio Code** and **Visual Studio**.
5. Uncheck the programs that you do not have: without Claude Code, for example, the installer reports an error at the end, but MCPSoftMaker is installed.
6. Click **Install** at the bottom, then **Close**.

## 4. Use it from Claude

1. Restart Claude Code, or the other program that you chose.
2. In a terminal, `claude mcp list` must show `softmaker`.
3. Ask Claude: "open MCPSoftMaker".

To add the MCP server to Claude Code later, without the installer:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Update, repair or remove

To update, close MCPSoftMaker and the Claude Code sessions that use it, download the new installer and click **Repair**. The same button repairs a damaged installation.

To remove MCPSoftMaker, start the installer and click **Uninstall**. It also removes the MCP server from Claude and from the editors.

Your projects and their list are kept in every case.
