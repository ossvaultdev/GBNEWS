# Install LM Market Pulse

*Languages: **English** · [Français](README.fr.md)*

One file installs LM Market Pulse. .NET is not needed, nor are administrator rights. Take the installer of your system, and click **Download raw file** on its page:

| System | Installer |
| --- | --- |
| Windows 10 or 11, 64-bit | [WINDOWS/LMMarketPulseSetup.exe](WINDOWS/LMMarketPulseSetup.exe) |
| Linux with a graphical desktop, 64-bit (x64) | [LINUX/LMMarketPulseSetup](LINUX/LMMarketPulseSetup) |
| macOS, Apple silicon (M1 or later) | [MACOS/LMMarketPulseSetup-AppleSilicon](MACOS/LMMarketPulseSetup-AppleSilicon) |
| macOS, Intel processor | [MACOS/LMMarketPulseSetup-Intel](MACOS/LMMarketPulseSetup-Intel) |

To check the file, compare its SHA-256 with the one in [SHA256SUMS](SHA256SUMS).

## 1. Start the installer

The installers are not signed: Windows and macOS warn you.

**Windows.** Double-click `LMMarketPulseSetup.exe`. If a blue warning appears, click **More info**, then **Run anyway**.

**Linux.** In a terminal, in the folder of the download:

```
chmod +x LMMarketPulseSetup
./LMMarketPulseSetup
```

If the window does not open on Debian or Ubuntu: `sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev`

**macOS.** In a terminal, in the folder of the download. On an Intel Mac, replace `AppleSilicon` with `Intel`:

```
chmod +x LMMarketPulseSetup-AppleSilicon
xattr -d com.apple.quarantine LMMarketPulseSetup-AppleSilicon
./LMMarketPulseSetup-AppleSilicon
```

## 2. Follow the steps

1. Choose your language at the top right: eleven languages are available.
2. Click **Install**, read the notice and accept it, then click **Next**.
3. Click **Install** at the bottom, then **Close**.

LM Market Pulse is then on your desktop, in the applications menu of Linux, or in the `Applications` folder of your home on a Mac. The program itself is in English and in French.

An internet connection is needed for the prices, the news and the first download of the Chronos model.

If a Chronos forecast does not start on Windows, install the [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), then restart the program.

## 3. Update, repair or remove

Close LM Market Pulse and start the installer again. **Repair** updates it or writes its files again; **Uninstall** removes it.

Your data is outside the program folder, and the installer never deletes it: `%LOCALAPPDATA%\LMMarketPulse` on Windows, `~/.local/share/LMMarketPulse` on Linux, `~/Library/Application Support/LMMarketPulse` on macOS.

## Conditions of use

LM Market Pulse is © Antonio Scrima, all rights reserved. You may install and use LM Market Pulse for personal use or to evaluate it. Professional use requires the prior written permission of its author: see [LICENSE](../../LICENSE).
