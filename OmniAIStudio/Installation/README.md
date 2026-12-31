# Install OmniAI Studio

*Languages: **English** · [Français](README.fr.md)*

One file installs OmniAI Studio. .NET is not needed, nor are administrator rights. Take the installer of your system, and click **Download raw file** on its page:

| System | Installer |
| --- | --- |
| Windows 10 or 11, 64-bit | [WINDOWS/OmniAIStudioSetup.exe](WINDOWS/OmniAIStudioSetup.exe) |
| Linux with a graphical desktop, 64-bit (x64) | [LINUX/OmniAIStudioSetup](LINUX/OmniAIStudioSetup) |
| macOS, Apple silicon (M1 or later) | [MACOS/OmniAIStudioSetup-AppleSilicon](MACOS/OmniAIStudioSetup-AppleSilicon) |
| macOS, Intel processor | [MACOS/OmniAIStudioSetup-Intel](MACOS/OmniAIStudioSetup-Intel) |

To check the file, compare its SHA-256 with the one in [SHA256SUMS](SHA256SUMS).

## 1. Start the installer

The installers are not signed: Windows and macOS warn you.

**Windows.** Double-click `OmniAIStudioSetup.exe`. If a blue warning appears, click **More info**, then **Run anyway**.

**Linux.** In a terminal, in the folder of the download:

```
chmod +x OmniAIStudioSetup
./OmniAIStudioSetup
```

If the window does not open on Debian or Ubuntu: `sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev`

**macOS.** In a terminal, in the folder of the download. On an Intel Mac, replace `AppleSilicon` with `Intel`:

```
chmod +x OmniAIStudioSetup-AppleSilicon
xattr -d com.apple.quarantine OmniAIStudioSetup-AppleSilicon
./OmniAIStudioSetup-AppleSilicon
```

## 2. Follow the steps

1. Choose your language at the top right: eleven languages are available.
2. Click **Install**, read the notice and accept it, then click **Next**.
3. Click **Install** at the bottom, then **Close**.

OmniAI Studio is then on your desktop, in the applications menu of Linux, or in the `Applications` folder of your home on a Mac. The program itself is in English and in French.

The chat also needs [Ollama](https://ollama.com/download), and the pictures need ComfyUI: they are separate programs. The transcription needs a processor with AVX2.

If a model or a transcription does not start on Windows, install the [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), then restart the program.

## 3. Update, repair or remove

Close OmniAI Studio and start the installer again. **Repair** updates it or writes its files again; **Uninstall** removes it.

Your projects are outside the program folder, and the installer never deletes them: `%LOCALAPPDATA%\OmniAI Studio` on Windows, `~/.local/share/OmniAI Studio` on Linux, `~/Library/Application Support/OmniAI Studio` on macOS.

## Conditions of use

OmniAI Studio is © Antonio Scrima, all rights reserved. You may install and use OmniAI Studio for personal use or to evaluate it. Professional use requires the prior written permission of its author: see [LICENSE](../../LICENSE).
