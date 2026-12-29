# MCPSoftMaker: guida all'installazione

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | **Italiano** | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> L'interfaccia e i documenti inglesi sono il riferimento: le traduzioni sono state scritte da Claude e non sono state verificate da persone madrelingua.

MCPSoftMaker è un programma con una finestra e un server MCP per Claude. Una volta installato, Claude Code può creare e modificare i tuoi disegni con i suoi strumenti. Un solo programma installa tutto: non servono né .NET né diritti di amministratore.

**Demo e chiave di licenza.** Questi programmi di installazione contengono la versione normale di MCPSoftMaker. Senza chiave di licenza è una demo: tutte le funzioni, per 10 minuti. Poi si aspettano 10 minuti prima di riavviarla. I 10 minuti continuano quando la finestra è chiusa, e il server MCP li condivide. I progetti sono salvati, e i programmi che crei non hanno limiti di tempo. Con una chiave di licenza, inserita all’avvio, non ci sono limiti di tempo. Se hai il programma precedente «MCPSoftMaker Demo», disinstallalo: i progetti restano.

## 1. Scaricare il programma di installazione

| Sistema | Programma di installazione |
| --- | --- |
| Windows 10 o 11, 64 bit | [WINDOWS/MCPSoftMakerSetup.exe](../../Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| Linux con un desktop grafico, 64 bit (x64) | [LINUX/MCPSoftMakerSetup](../../Installation/LINUX/MCPSoftMakerSetup) |
| macOS, chip Apple (M1 o successivo) | [MACOS/MCPSoftMakerSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) |
| macOS, processore Intel | [MACOS/MCPSoftMakerSetup-Intel](../../Installation/MACOS/MCPSoftMakerSetup-Intel) |

Nella pagina del file, fai clic su **Download raw file**.

Per controllare il file, confronta il suo SHA-256 con quello in [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Avviare il programma di installazione

### Windows

Fai doppio clic su `MCPSoftMakerSetup.exe`. Il programma non è firmato: se Windows mostra un avviso blu, fai clic su **Ulteriori informazioni**, poi su **Esegui comunque**.

### Linux

In un terminale, nella cartella del download:

```
chmod +x MCPSoftMakerSetup
./MCPSoftMakerSetup
```

Se la finestra non si apre su Debian o Ubuntu, installa le sue librerie:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

In un terminale, nella cartella del download. Il secondo comando serve perché Apple non ha controllato il programma. Su un Mac Intel, sostituisci `AppleSilicon` con `Intel`.

```
chmod +x MCPSoftMakerSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerSetup-AppleSilicon
./MCPSoftMakerSetup-AppleSilicon
```

## 3. Seguire i passaggi

1. Scegli la lingua in alto a destra.
2. Fai clic su **Installa**.
3. Leggi le note legali, accettale, poi fai clic su **Avanti**.
4. Lascia selezionato **Claude Code** per aggiungere il server MCP. Puoi aggiungere anche **Claude Desktop**, **Visual Studio Code** e **Visual Studio**.
5. Deseleziona i programmi che non hai: senza Claude Code, per esempio, alla fine viene segnalato un errore, ma MCPSoftMaker è installato.
6. Fai clic su **Installa** in basso, poi su **Chiudi**.

## 4. Usarlo da Claude

1. Riavvia Claude Code, o l'altro programma scelto.
2. In un terminale, `claude mcp list` deve mostrare `softmaker`.
3. Chiedi a Claude: «apri MCPSoftMaker».

Per aggiungere più tardi il server MCP a Claude Code, senza il programma di installazione:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Aggiornare, riparare o disinstallare

Per aggiornare, chiudi MCPSoftMaker e le sessioni di Claude Code che lo usano, scarica il nuovo programma di installazione e fai clic su **Ripara**. Lo stesso pulsante ripara un'installazione danneggiata.

Per rimuovere MCPSoftMaker, avvia il programma di installazione e fai clic su **Disinstalla**. Rimuove anche il server MCP da Claude e dagli editor.

I tuoi progetti e il loro elenco sono conservati in ogni caso.
