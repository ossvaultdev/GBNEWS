# MCPSoftMaker：安装指南

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | **中文** | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> 以英文界面和英文文档为准：译文由 Claude 撰写，未经母语人士审核。

MCPSoftMaker 是一个带窗口的程序，也是 Claude 的 MCP 服务器。安装后，Claude Code 可以用它的工具创建和修改您的设计。一个程序即可安装全部内容：不需要 .NET，也不需要管理员权限。

**演示版。** 这些安装程序包含 MCPSoftMaker 的演示版：所有功能，可用 10 分钟。之后需等待 10 分钟才能再次启动。关闭窗口后 10 分钟继续计时，MCP 服务器也共用这段时间。您的项目会被保存，您制作的程序没有时间限制。

## 1. 下载安装程序

| 系统 | 安装程序 |
| --- | --- |
| Windows 10 或 11，64 位 | [WINDOWS/MCPSoftMakerDemoSetup.exe](../../Installation/WINDOWS/MCPSoftMakerDemoSetup.exe) |
| 带图形桌面的 Linux，64 位 (x64) | [LINUX/MCPSoftMakerDemoSetup](../../Installation/LINUX/MCPSoftMakerDemoSetup) |
| macOS，Apple 芯片（M1 或更新） | [MACOS/MCPSoftMakerDemoSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerDemoSetup-AppleSilicon) |
| macOS，Intel 处理器 | [MACOS/MCPSoftMakerDemoSetup-Intel](../../Installation/MACOS/MCPSoftMakerDemoSetup-Intel) |

在文件页面上，点击 **Download raw file**。

要检查文件，请将其 SHA-256 与 [SHA256SUMS](../../Installation/SHA256SUMS) 中的值进行比较。

## 2. 启动安装程序

### Windows

双击 `MCPSoftMakerDemoSetup.exe`。安装程序没有签名：如果 Windows 显示蓝色警告，请点击 **更多信息**，然后点击 **仍要运行**。

### Linux

在终端中，进入下载文件夹：

```
chmod +x MCPSoftMakerDemoSetup
./MCPSoftMakerDemoSetup
```

如果在 Debian 或 Ubuntu 上窗口没有打开，请安装它所需的库：

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

在终端中，进入下载文件夹。需要第二条命令，因为 Apple 没有检查过此安装程序。在 Intel Mac 上，请将 `AppleSilicon` 换成 `Intel`。

```
chmod +x MCPSoftMakerDemoSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerDemoSetup-AppleSilicon
./MCPSoftMakerDemoSetup-AppleSilicon
```

## 3. 按步骤操作

1. 在右上角选择您的语言。
2. 点击 **安装**。
3. 阅读法律声明并接受，然后点击 **下一步**。
4. 保持勾选 **Claude Code** 以添加 MCP 服务器。您也可以添加 **Claude Desktop**、**Visual Studio Code** 和 **Visual Studio**。
5. 取消勾选您没有的程序：例如没有 Claude Code 时，安装程序最后会报告错误，但 MCPSoftMaker 已经安装。
6. 点击底部的 **安装**，然后点击 **关闭**。

## 4. 从 Claude 中使用

1. 重新启动 Claude Code 或您选择的其他程序。
2. 在终端中，`claude mcp list` 必须显示 `softmaker`。
3. 对 Claude 说：“打开 MCPSoftMaker”。

以后不用安装程序，将 MCP 服务器添加到 Claude Code：

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. 更新、修复或卸载

要更新，请关闭 MCPSoftMaker 和正在使用它的 Claude Code 会话，下载新的安装程序，然后点击 **修复**。同一个按钮也可以修复损坏的安装。

要删除 MCPSoftMaker，请启动安装程序并点击 **卸载**。它还会从 Claude 和编辑器中删除 MCP 服务器。

在任何情况下，您的项目及其列表都会保留。

Windows 安装程序已打开并检查过内容。Linux 和 macOS 安装程序尚未在真实的计算机上试用。
