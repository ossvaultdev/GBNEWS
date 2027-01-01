# Install DPRM

*Languages: **English** · [Français](README.fr.md)*

One file installs DPRM. .NET is not needed, nor are administrator rights. Take the installer of your system, and click **Download raw file** on its page:

| System | Installer |
| --- | --- |
| Windows 10 or 11, 64-bit | [WINDOWS/DPRMSetup.exe](WINDOWS/DPRMSetup.exe) |
| Linux with a graphical desktop, 64-bit (x64) | [LINUX/DPRMSetup](LINUX/DPRMSetup) |
| macOS, Apple silicon (M1 or later) | [MACOS/DPRMSetup-AppleSilicon](MACOS/DPRMSetup-AppleSilicon) |
| macOS, Intel processor | [MACOS/DPRMSetup-Intel](MACOS/DPRMSetup-Intel) |

To check the file, compare its SHA-256 with the one in [SHA256SUMS](SHA256SUMS).

## 1. Start the installer

The installers are not signed: Windows and macOS warn you.

**Windows.** Double-click `DPRMSetup.exe`. If a blue warning appears, click **More info**, then **Run anyway**.

**Linux.** In a terminal, in the folder of the download:

```
chmod +x DPRMSetup
./DPRMSetup
```

If the window does not open on Debian or Ubuntu: `sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev`

**macOS.** In a terminal, in the folder of the download. On an Intel Mac, replace `AppleSilicon` with `Intel`:

```
chmod +x DPRMSetup-AppleSilicon
xattr -d com.apple.quarantine DPRMSetup-AppleSilicon
./DPRMSetup-AppleSilicon
```

## 2. Follow the steps

1. Choose your language at the top right: eleven languages are available.
2. Click **Install**, read the notice and accept it, then click **Next**.
3. Click **Install** at the bottom, then **Close**.

DPRM is then on your desktop, in the applications menu of Linux, or in the `Applications` folder of your home on a Mac. The program itself is in English and in French.

DPRM is a web site that runs on your computer. Its shortcut starts it and opens your browser at `http://localhost:5167`. On Windows, close the message *The program is running* to stop it; on Linux and macOS, close its terminal.

## 3. Update, repair or remove

Close DPRM and start the installer again. **Repair** updates it or writes its files again; **Uninstall** removes it.

Your accounts and workspaces are in `App_Data/gbnews.db`, in the program folder, and your AI models in `App_Data/ai`. The installer never deletes them: to erase your data, delete the `App_Data` folder yourself after the uninstall.

## Conditions of use

DPRM is © Antonio Scrima, all rights reserved. You may install and use DPRM for personal use or to evaluate it. Professional use requires the prior written permission of its author: see [LICENSE](../../LICENSE).
