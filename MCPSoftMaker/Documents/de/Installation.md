# MCPSoftMaker: Installationsanleitung

[English](../Installation.md) | [Français](../fr/Installation.md) | **Deutsch** | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> Maßgeblich sind die englische Oberfläche und die englischen Dokumente: Die Übersetzungen wurden von Claude geschrieben und nicht von Muttersprachlern geprüft.

MCPSoftMaker ist ein Programm mit einem Fenster und ein MCP-Server für Claude. Nach der Installation kann Claude Code Ihre Entwürfe mit seinen Werkzeugen erstellen und ändern. Ein einziges Programm installiert alles: Weder .NET noch Administratorrechte sind nötig.

**Demoversion.** Diese Installationsprogramme enthalten die Demoversion von MCPSoftMaker: alle Funktionen, 10 Minuten lang. Danach warten Sie 10 Minuten, bevor Sie sie erneut starten. Die 10 Minuten laufen weiter, wenn das Fenster geschlossen ist, und der MCP-Server teilt sie. Ihre Projekte sind gespeichert, und die Programme, die Sie erstellen, haben kein Zeitlimit.

## 1. Das Installationsprogramm herunterladen

| System | Installationsprogramm |
| --- | --- |
| Windows 10 oder 11, 64 Bit | [WINDOWS/MCPSoftMakerDemoSetup.exe](../../Installation/WINDOWS/MCPSoftMakerDemoSetup.exe) |
| Linux mit grafischer Oberfläche, 64 Bit (x64) | [LINUX/MCPSoftMakerDemoSetup](../../Installation/LINUX/MCPSoftMakerDemoSetup) |
| macOS, Apple-Chip (M1 oder neuer) | [MACOS/MCPSoftMakerDemoSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerDemoSetup-AppleSilicon) |
| macOS, Intel-Prozessor | [MACOS/MCPSoftMakerDemoSetup-Intel](../../Installation/MACOS/MCPSoftMakerDemoSetup-Intel) |

Klicken Sie auf der Seite der Datei auf **Download raw file**.

Um die Datei zu prüfen, vergleichen Sie ihren SHA-256-Wert mit dem in [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Das Installationsprogramm starten

### Windows

Doppelklicken Sie auf `MCPSoftMakerDemoSetup.exe`. Das Installationsprogramm ist nicht signiert: Zeigt Windows eine blaue Warnung, klicken Sie auf **Weitere Informationen** und dann auf **Trotzdem ausführen**.

### Linux

In einem Terminal, im Ordner des Downloads:

```
chmod +x MCPSoftMakerDemoSetup
./MCPSoftMakerDemoSetup
```

Wenn sich das Fenster unter Debian oder Ubuntu nicht öffnet, installieren Sie seine Bibliotheken:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

In einem Terminal, im Ordner des Downloads. Der zweite Befehl ist nötig, weil Apple das Installationsprogramm nicht geprüft hat. Ersetzen Sie auf einem Intel-Mac `AppleSilicon` durch `Intel`.

```
chmod +x MCPSoftMakerDemoSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerDemoSetup-AppleSilicon
./MCPSoftMakerDemoSetup-AppleSilicon
```

## 3. Den Schritten folgen

1. Wählen Sie oben rechts Ihre Sprache.
2. Klicken Sie auf **Installieren**.
3. Lesen Sie den rechtlichen Hinweis, akzeptieren Sie ihn und klicken Sie auf **Weiter**.
4. Lassen Sie **Claude Code** angekreuzt, um den MCP-Server hinzuzufügen. Sie können auch **Claude Desktop**, **Visual Studio Code** und **Visual Studio** hinzufügen.
5. Entfernen Sie das Häkchen bei Programmen, die Sie nicht haben: Ohne Claude Code zum Beispiel meldet das Installationsprogramm am Ende einen Fehler, MCPSoftMaker ist aber installiert.
6. Klicken Sie unten auf **Installieren** und dann auf **Schließen**.

## 4. Aus Claude verwenden

1. Starten Sie Claude Code oder das andere gewählte Programm neu.
2. In einem Terminal muss `claude mcp list` den Eintrag `softmaker` zeigen.
3. Bitten Sie Claude: „Öffne MCPSoftMaker“.

Um den MCP-Server später ohne das Installationsprogramm zu Claude Code hinzuzufügen:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Aktualisieren, reparieren oder entfernen

Zum Aktualisieren schließen Sie MCPSoftMaker und die Claude-Code-Sitzungen, die es verwenden, laden das neue Installationsprogramm herunter und klicken auf **Reparieren**. Dieselbe Schaltfläche repariert eine beschädigte Installation.

Um MCPSoftMaker zu entfernen, starten Sie das Installationsprogramm und klicken auf **Deinstallieren**. Es entfernt auch den MCP-Server aus Claude und den Editoren.

Ihre Projekte und deren Liste bleiben in jedem Fall erhalten.

Das Windows-Installationsprogramm wurde geöffnet und sein Inhalt geprüft. Die Installationsprogramme für Linux und macOS wurden noch nicht auf einem echten Computer ausprobiert.
