# MCPSoftMaker: Benutzerhandbuch

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | **Deutsch** | [Italiano](../it/UserGuide.md) | [Español](../es/UserGuide.md) | [Português](../pt/UserGuide.md) | [中文](../zh/UserGuide.md) | [日本語](../ja/UserGuide.md) | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> Maßgeblich sind die englische Oberfläche und die englischen Dokumente: Die Übersetzungen wurden von Claude geschrieben und nicht von Muttersprachlern geprüft.

Wie Sie MCPSoftMaker installieren und dann Ihre Programme erstellen, starten, weitergeben und benutzen, Schritt für Schritt. Die Beschreibung jeder Seite, jeder Option und jedes Formats finden Sie im [Referenzhandbuch](Guide.md).

![Die Seite DESIGN eines Projekts](design.png)

*Ein Arbeitsbereich: die Projekte, der Baum des Entwurfs, die Palette, der gezeichnete Bildschirm und die Eigenschaften.*

## 1. Was Sie damit tun können

MCPSoftMaker erstellt Programme, ohne dass Sie den Code selbst schreiben. Sie zeichnen die Bildschirme, die Verbindungen und die Funktionen mit einem visuellen Bildschirm. Claude Code schreibt dann den Quellcode in ein echtes Projekt auf Ihrer Festplatte, das Sie starten, testen, ändern und veröffentlichen können.

Schreiben Sie, was das Programm verwaltet, sehen Sie dabei seine Bildschirme, probieren Sie sie aus und klicken Sie auf RUN. MCPSoftMaker schreibt den Quellcode für die C#-Frameworks selbst; Claude Code oder Sie können den Rest schreiben oder weiter gehen.

| Sie möchten | Lesen Sie |
| --- | --- |
| Das Programm installieren | Kapitel 2 |
| In fünf Minuten ein Programm laufen sehen | Kapitel 3 |
| Ihr eigenes Programm erstellen | Kapitel 4 bis 7 |
| Ein Projekt aufbewahren, kopieren oder weitergeben | Kapitel 8 |
| Ihre fertigen Programme täglich benutzen | Kapitel 9 |
| Aus einem Gespräch mit Claude arbeiten | Kapitel 10 |
| Ein Problem lösen | Kapitel 12 |

## 2. Installieren

### 2.1 Was Sie brauchen

| Werkzeug | Gebraucht für | Im Terminal prüfen |
| --- | --- | --- |
| Windows 10 oder 11, Linux mit grafischem Desktop oder macOS | MCPSoftMaker |  |
| .NET 11 SDK, https://dotnet.microsoft.com | Die C#-Projekte | `dotnet --version` |
| Git, https://git-scm.com | Den Verlauf jedes Projekts | `git --version` |
| Claude Code oder seine Visual-Studio-Code-Erweiterung, angemeldet | Das Schreiben der Programme. Die vollständigen Beispiele brauchen es nicht | `claude --version` |

Jede Sprache braucht ihre eigenen Werkzeuge. Installieren Sie nur die, die Sie verwenden:

| Sprache | Installieren Sie |
| --- | --- |
| C# | Nichts weiter. Für .NET MAUI auf einem Computer einmal als Administrator ausführen: `dotnet workload install maui-windows` |
| Python | Python 3 von https://www.python.org |
| TypeScript oder JavaScript | Node.js von https://nodejs.org |
| Java | Ein Java JDK und Maven, https://maven.apache.org |
| Rust | Rust von https://rustup.rs. Unter Windows bietet das Installationsprogramm auch die C++-Werkzeuge von Visual Studio an: Nehmen Sie sie an |
| Android application | Android Studio, das Java und das Android SDK mitbringt |
| Local language models | Ollama, https://ollama.com |

**Sie müssen sie nicht selbst installieren.** Wenn Sie in **NEW PROJECT** oder in der Liste von **RUN** eine fehlende Sprache wählen, zeigt ein Fenster, was fehlt, wer es veröffentlicht, wie viel ungefähr heruntergeladen wird und den genauen Befehl. Klicken Sie auf **INSTALL NOW**, um es zu installieren, oder auf **NOT NOW**, um ohne es weiterzumachen: **CREATE PROJECT** und **RUN** arbeiten wie bisher, und **RUN** schlägt es erneut vor.

![INSTALL NOW](../images/language-setup.png)

*Das Fenster zeigt, was installiert wird, bevor etwas beginnt.*

MCPSoftMaker verwendet winget unter Windows, Homebrew auf dem Mac und die Paketverwaltung des Systems unter Linux; Ihr System kann nach Ihrer Zustimmung oder Ihrem Passwort fragen. Fehlt dieses Werkzeug, öffnet **WEBSITE** die Seite des Herstellers. Die C++-Werkzeuge von Microsoft sind groß: etwa 2,5 GB. Android Studio wird von diesem Fenster nicht installiert.

Sagen Sie Git, wer Sie sind, einmal pro Computer:

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 Das Programm holen

Laden Sie das Installationsprogramm für Ihr System aus dem Ordner [Installation](../../Installation) herunter und folgen Sie der [Installationsanleitung](Installation.md). Der Quellcode liegt in einem privaten Repository.

**Demo und Lizenzschlüssel.** Diese Installationsprogramme enthalten die normale Version von MCPSoftMaker. Ohne Lizenzschlüssel ist sie eine Demo: alle Funktionen, 10 Minuten lang. Danach warten Sie 10 Minuten, bevor Sie sie erneut starten. Die 10 Minuten laufen weiter, wenn das Fenster geschlossen ist, und der MCP-Server teilt sie. Ihre Projekte sind gespeichert, und die Programme, die Sie erstellen, haben kein Zeitlimit. Mit einem Lizenzschlüssel, den Sie beim Start eingeben, gibt es kein Zeitlimit. Wenn Sie das ältere Programm „MCPSoftMaker Demo“ haben, deinstallieren Sie es: Ihre Projekte bleiben.

### 2.3 Mit einem Symbol installieren

Sobald MCPSoftMaker installiert ist, starten Sie es über sein Symbol:

| System | Symbol | Programmordner |
| --- | --- | --- |
| Windows | Auf dem Desktop | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux und andere Unix | Im Anwendungsmenü. In einem Terminal: `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | Im Ordner „Applications“ Ihres persönlichen Ordners | `~/Applications/MCPSoftMaker.app` |

### 2.4 Ihre Sprache wählen

Öffnen Sie die Liste oben rechts im Fenster: Englisch, Französisch, Deutsch, Italienisch, Spanisch, Portugiesisch, Chinesisch, Japanisch, Arabisch, Russisch oder Hindi. Die ganze Oberfläche wechselt sofort, und Ihre Wahl bleibt für das nächste Mal erhalten.

Was Sie schreiben, die Beispiele und die Entwürfe bleiben unverändert. Die Dokumente nennen die Wörter der Oberfläche auf Englisch, wie in ihren Bildern; Anhang E jeder übersetzten [Referenz](Guide.md) nennt sie in ihrer Sprache.

Die Schaltfläche mit einer kleinen Zeichnung (Sonne, Mond, Wolke oder Stern) neben der Sprachliste öffnet die vier Farbschemas des Fensters: **Light mode** (hell), **Dark mode** (dunkel), **Light blue** (hellblau) und **Dark blue** (dunkelblau). Auch diese Wahl bleibt erhalten.

![DESIGN](../images/design-sky.png)

*Das Farbschema Light blue.*

![DESIGN](../images/design-night.png)

*Das Farbschema Dark blue.*

### 2.5 Mit Claude Code verbinden

Das ist optional: Damit können Sie Entwürfe aus einem Gespräch erstellen und ändern (Kapitel 10).

Das Installationsprogramm erledigt das, wenn **Claude Code** angekreuzt ist. Um es selbst zu tun:

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Starten Sie Claude Code neu und bitten Sie dann: „öffne MCPSoftMaker“.

### 2.6 Aktualisieren

Schließen Sie MCPSoftMaker und die Claude-Code-Sitzungen, die es verwenden, und installieren Sie dann die neue Version.

Ihre Projekte bleiben erhalten. Die Datenbank einer früheren Version wird beim ersten Start von selbst aktualisiert.

### 2.7 Entfernen

1. Starten Sie das Installationsprogramm und klicken Sie auf **Deinstallieren**: Es entfernt das Programm, sein Symbol und den MCP-Server.
2. Um auch die Liste Ihrer Projekte, ihre Entwürfe und die finalisierten Programme zu löschen, löschen Sie den Datenordner: `%LOCALAPPDATA%\MCPSoftMaker` unter Windows, `~/.local/share/MCPSoftMaker` unter Linux, `~/Library/Application Support/MCPSoftMaker` unter macOS. Die Ordner Ihrer Projekte liegen anderswo und bleiben.

## 3. Erste Schritte: ein Beispiel in fünf Minuten starten

![Die Seite EXAMPLES](../images/examples.png)

*Die Beispiele, mit dem, was mit jedem zu tun ist und was es enthält.*

1. Klicken Sie links auf **EXAMPLES**.
2. Wählen Sie in der ersten Liste **Working programs**, dann **ContactsApi**. Die rechte Seite erklärt das Beispiel.
3. Behalten Sie den Namen oder geben Sie Ihren ein, wählen Sie den lokalen Ordner (**local folder**) und klicken Sie auf **IMPORT THIS EXAMPLE**. Das Projekt bekommt darin seinen eigenen Ordner.
4. Der Arbeitsbereich des Projekts öffnet sich. Klicken Sie in der schwarzen Leiste auf **RUN**, dann auf die Schaltfläche **RUN**.
5. Das erste Kompilieren dauert etwas länger. Wenn der Server bereit ist, erscheint **OPEN IN BROWSER**: Klicken Sie darauf.
6. Klicken Sie auf **STOP**, wenn Sie fertig sind.

Es gibt 77 Beispiele:

- **WORKING PROGRAM** (30): Der Code und seine Tests sind enthalten. Sie brauchen kein Claude-Konto.
- **DESIGN** (47): Die Bildschirme, Verbindungen, Funktionen und Daten sind gezeichnet, und das Projekt beginnt mit einem leeren ersten Bildschirm. Ändern Sie den Entwurf nach Wunsch und lassen Sie dann Claude Code das Programm schreiben (Kapitel 6).

Ein **DESIGN**-Beispiel ist eine Struktur, kein fertiges Programm. Öffnen Sie nach dem Import **CODE AGENT**, klicken Sie auf **WHOLE DESIGN** und dann auf **GENERATE**, um das fertige Programm zu erhalten. MCPSoftMaker erinnert Sie daran.

![Zwei Beispiele im Browser](../images/example-sites.png)

*Zwei vollständige Beispiele: PollSite (C#, Blazor) und QuizSite (Python, FastAPI).*

Gute Beispiele für den Anfang:

| Beispiel | Sie lernen |
| --- | --- |
| Calculator, TaskList, TextEditor | Wie ein kleines Desktop-Programm aufgebaut ist |
| NotesSite, Guestbook | Eine Website, die Daten speichert |
| ContactsApi, WeatherStationApi | Eine Web-API und ihre Tests |
| InventoryAdmin | Eine Website mit Verwaltungsseite. Legen Sie zuerst Ihr Konto an: siehe die Anleitung des Beispiels |
| PointOfSale | Ein vollständiger Entwurf mit einer Bedingung, die zwei Wege hat |
| DocumentAssistant, ResearchTeam | Ein KI-Agent in einem Programm |

Die [Liste der Beispiele](../../Examples/README.md) beschreibt sie alle (auf Englisch).

## 4. Ihr eigenes Projekt anlegen

![Die Seite NEW PROJECT](../images/new-project.png)

*NEW PROJECT: der Name, der Ort, die Technik und die Optionen.*

1. Klicken Sie auf **NEW PROJECT**.
2. Geben Sie einen Namen (**name**) ein: 2 bis 50 Buchstaben, Ziffern, "-" oder "_", beginnend mit einem Buchstaben.
3. Schreiben Sie eine Beschreibung (**description**) in ein oder zwei Sätzen. Claude Code liest sie: Sagen Sie, wer das Programm wofür benutzt.
4. Wählen Sie den lokalen Ordner (**local folder**). MCPSoftMaker lehnt einen Projektordner ab, der schon etwas enthält, also wird nichts von Ihnen überschrieben.
5. Ein GitHub-Repository (**GitHub repository**) ist optional. Es muss bereits existieren, am besten leer.
6. Wählen Sie die Sprache (**language**), die Projektart (**type of project**) und das **framework**.
7. Kreuzen Sie die nötigen Optionen an und klicken Sie auf **CREATE PROJECT**.

Das Projekt ist ein kleines Programm, das bereits startet. Sie können es sofort prüfen: Klicken Sie auf **RUN**.

### EASY, SIMPLE oder EXPERT

![Die Ansicht SIMPLE](../images/new-project-simple.png)

*NEW PROJECT in der Ansicht SIMPLE.*

Drei Schaltflächen oben rechts im Fenster wählen die Ansicht:

- **EASY** (LEICHT): Für Personen, die noch nie ein Programm erstellt haben. NEW PROJECT fragt nur nach dem Namen, danach, was das Programm verwaltet, und nach dem Typ. Jede Seite erklärt dann mit einfachen Worten, wozu sie dient, und bietet die Schaltfläche **EASY ASSISTANCE** an.
- **SIMPLE**: Die Ansicht beim ersten Start. Sie fragt nur nach Name, Beschreibung, Ordner, Sprache, Typ und Speicher und hat fünf Seiten: DESIGN, LINKS, DATA, CODE AGENT und RUN. MCPSoftMaker wählt den Rest.
- **EXPERT**: Alle Optionen und alle Seiten. Dieses Handbuch beschreibt diese Ansicht.

Sie können jederzeit wechseln: Nichts geht verloren, und die Wahl bleibt für das nächste Mal erhalten. Lassen Sie den Zeiger zwei Sekunden auf einem Framework oder einer Komponente, um zu lesen, wozu sie dient. Die Optionen für GitHub sind am Anfang nicht angehakt: Haken Sie sie an, wenn das Projekt auf GitHub liegt.

### EASY ASSISTANCE

Die Schaltfläche **EASY ASSISTANCE** (LEICHTE HILFE) öffnet einen Assistenten, der auf der geöffneten Seite mit Ihnen etwas erstellt, eine Frage nach der anderen. Es gibt ihn auf den neun Seiten: DESIGN, LINKS, FUNCTIONS, DATA, MODELS, AGENTS, CLAUDE TOOLS, CODE AGENT und RUN. Die Schaltfläche erscheint nur in der Ansicht EASY.

![EASY](../images/easy.png)

*Die Ansicht EASY: Die Seite erklärt sich selbst.*

1. Klicken Sie auf **EASY ASSISTANCE** und wählen Sie, was Sie tun möchten. Eine Wahl, die noch nicht möglich ist, sagt, was fehlt.
2. Beantworten Sie die Frage, oder klicken Sie auf ein Beispiel und ändern Sie es, dann klicken Sie auf **NEXT** (WEITER). **BACK** (ZURÜCK) führt zur vorigen Frage.
3. Lesen Sie die Zusammenfassung und klicken Sie dann auf die Schaltfläche unten rechts. Vor diesem Klick ändert sich nichts im Projekt.
4. Klicken Sie auf **GO TO THE NEXT PAGE** (ZUR NÄCHSTEN SEITE), um weiterzumachen, oder auf **MAKE SOMETHING ELSE HERE** (HIER NOCH ETWAS ERSTELLEN), um zu bleiben.

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE: eine Frage, ihre Beispiele und die Hilfe einer KI.*

Rechts beantwortet **Ask an AI for help** (Eine KI um Hilfe bitten) Ihre Fragen zur Seite. Der Assistent benutzt die KI, die er auf diesem Computer findet: Ihren Code-Agenten oder ein Modell von Ollama. Sie erhält die Beschreibung der Seite und Ihres Programms, die Namen Ihrer Bildschirme und Tabellen und Ihre Antworten, und sie ändert nichts. **PUT IT IN THE FIELD** (INS FELD SETZEN) übernimmt ihren Vorschlag in Ihre Antwort. Ohne KI auf diesem Computer wird die Frage für die KI Ihres Browsers kopiert. Der Assistent funktioniert auch ganz ohne KI.

### Schnell erstellen

Schreiben Sie in **What does the program manage?** eine Sache pro Zeile und dann ihre Felder, oder wählen Sie ein Beispiel aus der Liste. Die Bildschirme erscheinen sofort rechts:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker errät die Typen und Verbindungen aus den Namen: *Date* ist ein Datum, und *Customer* in *Orders* zeigt auf *Customers*. Ein Typ kann auf einen Namen folgen, etwa `Grade real`. Es erstellt die Tabellen, ein Menü, eine Liste und ein Formular für jede Tabelle und die Funktionen zum Suchen, Speichern und Löschen; für eine Web-API die Routen. In einem bestehenden Projekt verwenden Sie **QUICK CREATION** in **DESIGN**.

### Welche Art und welches Framework?

| Sie möchten | Wählen Sie |
| --- | --- |
| Ein Programm für Windows, Linux und Mac | GUI application, C#, Avalonia |
| Ein Windows-Programm | GUI application, C#, WPF or Windows Forms |
| Ein schnelles Programm in einer einzigen kleinen Datei | Grafische Anwendung, Webserver oder Web-API in Rust |
| Ein einfaches Programm in Python | GUI application, Python, Tkinter |
| Eine Website mit wenig JavaScript | Web server, C# Razor Pages, or Python Django |
| Seiten, die sich ohne Neuladen ändern | Web server, Blazor or React |
| Einen Dienst für andere Programme | Web API, ASP.NET Core Minimal API or FastAPI |
| Eine Anwendung für jedes Telefon, ohne App-Store | Mobile application, C#, Blazor WebAssembly |
| Eine Anwendung für Android und iPhone | Mobile application, Avalonia, .NET MAUI or Expo |

### Optionen

| Option | Ankreuzen, wenn |
| --- | --- |
| Automated tests<br>Automatische Tests | Immer, wenn möglich: RUN und FINALIZE prüfen damit das Programm |
| Build on GitHub at each push<br>Kompilieren auf GitHub bei jedem Push | Das Projekt auf GitHub liegt |
| Dockerfile | Sie einen Webserver in einem Container veröffentlichen |
| REST API server in C#<br>REST-API-Server in C# | Ein anderes Programm oder ein Telefon Ihre Modelle oder Agenten verwenden soll |
| Ready-made screens<br>Fertige Bildschirme | Ein Fachgebiet zu Ihnen passt: Wissenschaft, Verwaltung, Finanzen, Video und Audio, Spiele |
| AI agents, Claude Code tools<br>KI-Agenten, Claude-Code-Werkzeuge | Sie schon wissen, welche Sie möchten. Beides kann später hinzugefügt werden |
| Security library<br>Sicherheitsbibliothek | Ihr Programm muss Daten verschlüsseln, über TCP kommunizieren oder postquantensichere Kryptografie nutzen |
| Obfuscate, Anti-tamper (C#)<br>Verschleiern, Manipulationsschutz (C#) | Das fertige C#-Programm soll seine Zeichenketten verbergen und die Ausführung unter einem Debugger verweigern |

## 5. Das Programm zeichnen

Alles wird während der Arbeit gespeichert: Es gibt keine Schaltfläche zum Speichern.

### 5.1 Bildschirme und Plugs: DESIGN

1. Wählen Sie einen Bildschirm im Baum **PROJECT**.
2. Ziehen Sie einen Plug, etwa eine Schaltfläche oder eine Tabelle, aus der **PALETTE** auf den Bildschirm. Ein Doppelklick fügt ihn auch hinzu. Die Liste über der Palette wählt ein Fachgebiet.
3. Verschieben Sie ihn mit der Maus oder den Pfeiltasten. Ziehen Sie das Quadrat unten rechts, um die Größe zu ändern. **Delete** entfernt ihn.
4. Geben Sie ihm rechts einen klaren Namen (**name**) (`SaveButton`, nicht `Button7`) und schreiben Sie in einem Satz, was er tut (**what it does**). Diesem Satz folgt Claude Code.
5. **ADD READY-MADE SCREENS** zeichnet die Bildschirme eines ganzen Fachgebiets, die Sie dann ändern. Jedes der zwölf Gebiete hat mindestens zehn Sätze.

### 5.2 Von einem Bildschirm zum anderen: LINKS

![Die Seite LINKS](../images/links.png)

*LINKS: Der erste Bildschirm öffnet drei andere.*

1. Ziehen Sie eine Bildschirmart aus der Palette, um einen Bildschirm hinzuzufügen.
2. Ziehen Sie den orangefarbenen Punkt eines Bildschirms auf einen anderen: Eine Verbindung entsteht.
3. Klicken Sie auf die Verbindung, um sie zu benennen und die Schaltfläche zu wählen, die sie öffnet.

### 5.3 Was geschieht: FUNCTIONS

![Die Seite FUNCTIONS](../images/functions.png)

*FUNCTIONS: ein Ereignis, dann die Schritte. Die Bedingung hat zwei Wege, „yes“ und „no“.*

1. Klicken Sie auf **NEW FUNCTION** und geben Sie ihr einen Namen, zum Beispiel `SaveCustomer`.
2. Ziehen Sie die Schritte aus der Palette und verbinden Sie sie, vom orangefarbenen Punkt zum nächsten Schritt.
3. Wählen Sie rechts für jeden Schritt das Objekt, das er verwendet, und schreiben Sie das Detail.
4. Nennen Sie nach einer **Condition** die Verbindungen `yes` und `no`.
5. Wenn kein Schritt passt, verwenden Sie **Instruction** und beschreiben Sie ihn in eigenen Worten.

Die Liste über der Zeichnung enthält alle Funktionen des Projekts, und **DELETE FUNCTION** löscht die gewählte. DESIGN und LINKS haben die gleiche Liste für die Bildschirme und die Verknüpfungen.

### 5.4 Daten: DATA

![Die Seite DATA](../images/data.png)

*DATA: eine SQLite-Datenbank und ihre Tabellen.*

Ziehen Sie eine Speicherart in den Bereich und beschreiben Sie dann eine Tabelle pro Zeile:

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

Die Typen sind integer (Ganzzahl), real (Dezimalzahl), text (Text), boolean (wahr oder falsch) und date (Datum). **CREATE THE FILE** schreibt die SQLite-Datenbank oder die JSON-, CSV- oder XML-Datei. Eine vorhandene Datei wird nie ersetzt.

Der Editor der Tabellen ist in der Mitte der Seite:

| Schaltfläche | Was sie tut |
| --- | --- |
| STRUCTURE | Die Tabellen und ihre Felder. |
| CONTENT | Die Zeilen der Datei: lesen, hinzufügen, ändern, löschen. |
| SQL | Die Befehle, die die Tabellen erstellen, und Ihre eigenen Befehle. |
| READ THE FILE | Übernimmt die Tabellen der Datei in den Entwurf. |
| UPDATE THE FILE | Passt die Datenbank an den Entwurf an. Ihre Zeilen bleiben, und vorher wird eine Kopie erstellt. |
| WIDE VIEW | Verbirgt oder zeigt die Bereiche neben dem Editor. |

![Der Editor der Zeilen](../images/data-content.png)

*CONTENT: die Zeilen einer Tabelle, direkt geändert.*

Im Text einer Tabelle können diese Wörter auf den Typ eines Feldes folgen: `key` (Schlüssel), `required` (Pflicht), `unique` (eindeutig), `default` mit einem Wert und `references` mit einer anderen Tabelle und ihrem Feld:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

Schreiben Sie hier nie ein Passwort, auch nicht in eine Anfrage: Diese Texte sind nicht verschlüsselt, und der Entwurf geht mit dem Projekt zu GitHub.

Ein Projekt kann mehrere Datenbanken haben: Klicken Sie auf **NEW DATABASE**. Ein Feld kann auf eine Tabelle einer anderen Datenbank zeigen, und eine Zeile, die mit `index` beginnt, beschleunigt die Suche nach diesen Feldern:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

Innerhalb einer Datei sichert die Datenbank eine Verbindung selbst. Bei einer Verbindung zwischen zwei Datenbanken prüft das Programm. **VIEWER** zeichnet alle Datenbanken, ihre Tabellen, Indizes und Verbindungen. **CREATE ITS SCREENS** erstellt die Liste, das Formular und die Funktionen der Tabellen, die noch keine haben.

![VIEWER](../images/viewer.png)

*VIEWER: die Tabellen der Datenbanken und die Verbindungen zwischen ihnen.*

### 5.5 Ein Modell oder ein Agent

- **MODELS**: ein Assistent (Scenario, Data, Train, Evaluate, Use), der ein kleines Modell auf Ihrem Computer trainiert: Texterzeugung, Einordnung von Texten, Fragen und Antworten, Vorhersage einer Zahl oder Textgruppen. Er verwendet auch die Modelle von Ollama und 24 Mikromodelle von Microsoft und anderen Firmen, trainiert ein Modell erneut und verbindet mehrere Modelle zu einem einzigen.
- **Micro models**: Eine Liste nennt 24 kleine Modelle von Microsoft, Google, Meta, IBM und anderen, die ein gewöhnlicher Computer mit Ollama ausführt. **OPEN ITS PAGE** und **OPEN IT IN OLLAMA** öffnen ihre Links. Eine Rolle und einige Beispiele machen daraus einen Spezialisten.
- **TRAIN AGAIN OR CHANGE**: Ein Modell lernt neue Daten und behält, was es weiß. Das Ergebnis vergleicht die beiden Versionen mit denselben Daten.
- **CARD**: Jedes Modell hat seine Etiketten, seine Versionen, seine gemessene Qualität und seine Anleitung.
- **PLUG IT IN A SCREEN** und **TOOL OF THE AGENTS**: Das Modell wird zu einem Plug mit eigenem Bildschirm oder zu einem Werkzeug, das die Agenten des Programms aufrufen.
- **Combined model**: Legen Sie die Modelle in eine Zeichenfläche und verbinden Sie ihre Kästen. Die Antwort des einen geht an das nächste, ein Wort an einer Verbindung wählt den Weg, und **VOTE** behält die häufigste Antwort. Das Ergebnis ist ein einziges Modell.
- **AGENTS** fügt einen KI-Agenten hinzu. Wählen Sie **Assistant** oder **Researcher** in **Start from**, ändern Sie seine Anweisungen und Grenzen und fügen Sie ihn dann hinzu.

![MODELS](../images/combine.png)

*MODELS: mehrere Modelle, zu einem verbunden.*

Ein Claude-Agent wird pro Verwendung abgerechnet, mit einem Schlüssel in der Variablen `ANTHROPIC_API_KEY`. Ein Ollama-Agent läuft kostenlos auf Ihrem Computer.

### 5.6 Eigenschaften und Aktionen

Die Eigenschaften bereiten die Arbeit vor, bevor Claude Code den Code schreibt, und er hält sie ein. Die Schaltfläche **ACTIONS** über den Eigenschaften erledigt übliche Arbeiten sofort, ohne Claude Code. Einige Beispiele:

| Objekt | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Bildschirm | **Title** (Titel), **Color theme** (Farbschema), **First screen** (Erster Bildschirm), **Sign-in required** (Anmeldung nötig) | **DUPLICATE** (DUPLIZIEREN), **ADD A SCREEN OPENED BY THIS ONE** (VON HIER GEÖFFNETEN BILDSCHIRM HINZUFÜGEN), **WRITE THIS SCREEN WITH AI** (DIESEN BILDSCHIRM MIT KI SCHREIBEN) |
| Plug | **Data shown** (Gezeigte Daten), **Required** (Pflicht), **Format to check** (Zu prüfendes Format), **Text color** (Textfarbe), **Keyboard shortcut** (Tastenkürzel) | **DUPLICATE** (DUPLIZIEREN), **CENTER** (ZENTRIEREN), **FULL WIDTH** (VOLLE BREITE), **ADD ITS FUNCTION** (SEINE FUNKTION HINZUFÜGEN) |
| Verbindung | **How it opens** (Art des Öffnens), **Transition** (Übergang), **Only when** (Nur wenn) | **REVERSE** (UMKEHREN), **ADD THE LINK BACK** (RÜCKVERBINDUNG HINZUFÜGEN), **ADD THE BUTTON THAT OPENS IT** (ÖFFNENDE SCHALTFLÄCHE HINZUFÜGEN) |
| Funktion und Schritt | **When it runs** (Wann sie läuft), **Keep the result as** (Ergebnis behalten als), **If it fails** (Bei Fehlschlag), **Number of tries** (Anzahl der Versuche) | **DUPLICATE** (DUPLIZIEREN), **ADD THE NEXT STEP** (NÄCHSTEN SCHRITT HINZUFÜGEN), **INSERT A STEP** (SCHRITT EINFÜGEN), **ARRANGE THE STEPS** (SCHRITTE ORDNEN) |
| Daten | **First rows to add** (Erste Zeilen zum Hinzufügen), **Back up** (Sichern), **Encrypted connection** (Verschlüsselte Verbindung) | **DUPLICATE** (DUPLIZIEREN) |

### 5.7 Ausprobieren und definieren

- **VIEW SCREEN**, **VIEW PAGE** oder **VIEW PROCESS** unten rechts öffnet die Live-Vorschau: Schaltflächen, Listen und Funktionen arbeiten mit Beispielzeilen im Speicher. Nichts wird auf die Platte geschrieben, und die Vorschau folgt Ihren Änderungen.
- **Start with** unten wählt den ersten Bildschirm des Programms. **RUN** öffnet ihn zuerst.
- **VIEW** über dem Baum zeigt die Hierarchie des Programms ab seinem ersten Bildschirm: was was öffnet, und die Funktionen jedes Teils.
- **DEFINITION** unten rechts oder ein Doppelklick oder Rechtsklick auf ein Objekt öffnet das Fenster mit allen Eigenschaften, Verbindungen und Aktionen.
- In **LINKS** listet das Feld die Aktionen des Programms auf: den Bildschirm, was die Aktion startet, die Aktion und den Bildschirm, der sich öffnet. Ein kleines Schild an jeder Verbindung sagt dasselbe.
- Lassen Sie den Zeiger zwei Sekunden auf einer Aktion, um zu lesen, was sie tut, und auf einem Satz fertiger Bildschirme, um sein Bild zu sehen.
- Die Zeile unten schlägt den nächsten Schritt vor, mit einer Schaltfläche, die ihn ausführt.

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*Die Live-Vorschau: Das Programm arbeitet, bevor sein Code geschrieben ist.*

### 5.8 Farben

Die Schaltfläche **COLORS** (FARBEN) in DESIGN ändert die Farben der Bildschirme und der Webseiten, in SIMPLE und in EXPERT:

- Wählen Sie ein Farbschema: Hell, Nacht, Ozean, Wald, Sonnenuntergang, Rosa, Violett, Sand, Schiefer oder hoher Kontrast.
- Oder wählen Sie die Farbe des Hintergrunds, der Texte und der Schaltflächen selbst. **On every screen** (auf jedem Bildschirm) ändert das ganze Programm auf einmal.
- Ein Plug hat in seinen Eigenschaften eine eigene Textfarbe (**Text color**) und Hintergrundfarbe (**Background color**). **USE THESE COLORS EVERYWHERE** gibt sie den anderen derselben Art.

![DESIGN](../images/colors.png)

*DESIGN mit den Farben Ozean.*

Ein Text ohne eigene Farbe bleibt lesbar: MCPSoftMaker wählt je nach Hintergrund eine dunkle oder helle. Die Vorschau und das Programm, das MCPSoftMaker schreibt, verwenden dieselben Farben.

### 5.9 Ein Gerät oder eine Karte

So lesen Sie eine Platine wie einen Arduino über USB:

1. Setzen Sie in DESIGN **SerialConnection**, **SensorGauge** und **SerialMonitor** ein. Oder klicken Sie auf **ADD READY-MADE SCREENS** und nehmen Sie **Sensor station** (Sensorstation) unter Science.
2. In FUNCTIONS nimmt der Schritt **Read sensor value** die Zahl nach einem Namen: `temp` in der Zeile `temp=21.5`.
3. Klicken Sie auf **VIEW SCREEN**: Die Vorschau verwendet ein simuliertes Gerät. Wählen Sie im fertigen Programm den Anschluss Ihrer Platine oder **Simulator**.

![VIEW SCREEN](../images/devices-preview.png)

*Das Beispiel SensorStation in der Vorschau, mit einem simulierten Gerät. Karte: © OpenStreetMap contributors.*

Um Orte auf einer Karte zu zeigen, geben Sie **MapView** eine Tabelle mit Breite, Länge und Name. Der fertige Satz **Places on a map** (Orte auf einer Karte) unter Administration erledigt das für Sie.

![VIEW SCREEN](../images/map-preview.png)

*Das Beispiel PlacesMap. Karte: © OpenStreetMap contributors.*

## 6. Claude Code das Programm schreiben lassen

![Die Seite CODE AGENT](../images/claude-code.png)

*CODE AGENT: Ihre Anfrage, dann die Antwort.*

1. Öffnen Sie **CODE AGENT**.
2. Klicken Sie auf **WHOLE DESIGN**, um das ganze Programm anzufordern, oder schreiben Sie eine kleinere Anfrage wie: „Schreibe die Funktion Checkout und ihre Tests“.
3. Klicken Sie auf **GENERATE**. Claude Code liest den Entwurf, schreibt die Dateien, kompiliert und testet.
4. Lesen Sie die Antwort: Sie sagt, was funktioniert und was noch fehlt.
5. Öffnen Sie **RUN** und probieren Sie das Programm aus (Kapitel 7).

Ratschläge:

- Bitten Sie um eine Funktion auf einmal. Das Ergebnis ist leichter zu prüfen und kostet weniger.
- Sagen Sie, was Sie erwarten: „Ein leerer Name muss mit einer Meldung abgelehnt werden“.
- **STOP** beendet die Arbeit. Die schon geschriebenen Dateien bleiben erhalten.
- Lesen Sie den Code, bevor Sie ihn veröffentlichen.

Claude Code darf die Dateien des Projekts ändern und dessen Kompilier-, Test- und Paketbefehle ausführen. Jeder andere Befehl wird abgelehnt. Es verwendet Ihr Claude-Konto und dessen Grenzen.

### Den Agenten wählen

Die Liste **Agent that writes the code** (Agent, der den Code schreibt) links auf jeder Seite wählt den Agenten. Sie können ihn jederzeit wechseln: Design und Code bleiben, und der nächste Agent arbeitet damit weiter.

Manche Agenten können nur arbeiten, wenn sie jeden Befehl ohne Rückfrage ausführen dürfen. MCPSoftMaker startet sie erst, wenn Sie das Kästchen ankreuzen, das dies erlaubt. Tun Sie das nur in einem Projekt, das Sie mit Git wiederherstellen können.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen und Kimi lassen sich auch als Webseiten nutzen. Sie können Ihren Ordner nicht lesen: MCPSoftMaker kopiert die Anfrage und das Design, Sie fügen beides in die Seite ein und legen dann die Dateien der Antwort in den Quellordner.

Die anderen Agenten werden so gestartet, wie es die Dokumentation ihrer Hersteller im Dezember 2026 angab, und können sich ändern.

Die Tabelle der Agenten mit ihrer Installation steht in Kapitel 11 des [Referenzhandbuchs](Guide.md).

### Ohne Claude Code

Bei einem C#-Projekt schreibt **RUN** das Programm aus dem Entwurf, bevor es startet, und **WRITE THE PROGRAM** tut es jederzeit. Weder eine KI noch ein Konto ist nötig. Das funktioniert mit Avalonia (Computer und Mobil), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers und FastEndpoints sowie mit SQLite, JSON und CSV.

| Ordner | Inhalt |
| --- | --- |
| `src/<Name>/Designed` | Was MCPSoftMaker schreibt: Tabellen, Bildschirme, Verbindungen, Funktionen, Routen. Es wird nach jeder Änderung des Entwurfs neu geschrieben. Eine Datei, die Sie hier ändern, bleibt, wie sie ist |
| `src/<Name>/Custom` | Was Ihnen gehört: wer sich anmelden darf, besondere Plugs, besondere Schritte. Es wird einmal geschrieben und dann nie geändert |
| `tests/<Name>.Tests/DesignTests.cs` | Die Tests des Entwurfs |

Die Liste unter den Schaltflächen sagt, was noch zu ergänzen ist, mit der Datei. Eine Bedingung oder Berechnung muss eine Formel sein, etwa `Stock > 0` oder `Price * Quantity`: Ein Satz wird dem Benutzer als Frage gestellt. Alles, was eine Anmeldung oder eine Rolle verlangt, bleibt geschlossen, bis Sie in `AppRights.cs` geschrieben haben, wer das Recht hat. Für andere Sprachen, für .NET MAUI und Blazor WebAssembly sowie für XML-Dateien und Datenbankserver verwenden Sie Claude Code oder Ihren Editor.

**Auch Python.** Dasselbe geht mit Tkinter, Flask, Bottle und FastAPI (Seiten oder Routen), mit dem Python des Computers (3.10 oder neuer). Die Ordner heißen dann `app/designed` und `app/custom`, und die Tests stehen in `tests/test_designed.py`.

Das Programm befolgt auch diese Eigenschaften: **First rows to add**, **Value at the start**, **Started by Enter** und **Keyboard shortcut**.

## 7. Starten, testen und finalisieren

![Die Seite RUN](../images/run.png)

*RUN: Die Tests einer Web-API sind bestanden.*

Sie können **RUN** jederzeit öffnen, ab der ersten Minute des Projekts.

| Schaltfläche | Was sie tut |
| --- | --- |
| RUN | Kompiliert und startet das Programm. Beim ersten Mal installiert sie auch die Pakete eines Python- oder Node.js-Projekts in dessen Ordner |
| TEST | Führt die automatischen Tests aus |
| STOP | Beendet das Programm. Das Schließen seines Fensters bewirkt dasselbe |
| PACKAGE | Erstellt die Installationsprogramme für Windows, Linux und macOS |
| OPEN IN BROWSER | Erscheint, wenn ein Webprogramm bereit ist |
| ASK AI TO FIX | Erscheint nach einem Fehler. Sie bereitet eine Anfrage mit dem Ende der Ausgabe vor: Lesen Sie sie und klicken Sie dann auf GENERATE |

Wenn das Projekt einen REST-API-Server hat, wählt die Liste links von **RUN**, was gestartet wird.

Während ein Programm läuft, bleibt sein Arbeitsbereich geöffnet: Beenden Sie es, bevor Sie eine andere Seite öffnen.

### Finalisieren

Wenn das Programm fertig ist:

1. Geben Sie eine **version** ein, etwa `1.0`, und was darin neu ist.
2. Klicken Sie auf **FINALIZE**. Zuerst laufen die Tests: Wenn einer fehlschlägt, wird nichts finalisiert.
3. Das Programm erscheint in **APPLICATIONS** (Kapitel 9).

Wenn Sie Verschleierung oder Manipulationsschutz verlangt haben, wird ein C#-Programm hier gehärtet: seine Zeichenketten werden auf einer Kopie verborgen, sodass Ihre eigene Quelle nie verändert wird, und das fertige Programm verweigert die Ausführung unter einem Debugger und wird mit seinem eigenen Hash versiegelt.

Eine Telefonanwendung kann nicht finalisiert werden, weil sie auf einem Telefon läuft. Die PWA und die Computerversion einer mobilen Avalonia-Anwendung schon.

### Dasselbe Programm in einer anderen Sprache

Die erste Liste von **RUN** enthält alle Frameworks für dieselbe Art von Programm, das des Projekts zuerst. Wählen Sie für ein C#-Fenster zum Beispiel **Python - Tkinter** und klicken Sie auf **RUN**: Das Programm wird in `versions/<framework>` geschrieben, gebaut und gestartet. Entwurf und Daten sind dieselben, und das erste Programm wird nicht geändert.

![RUN](../images/run-language.png)

*RUN: derselbe Entwurf, bereit zum Start in Python.*

MCPSoftMaker schreibt das ganze Programm in C# und in Python, mit den Frameworks aus Kapitel 6. Für die anderen schreibt es die ersten Dateien, und **WRITE WITH AI** bereitet die Anfrage vor. **FINALIZE** gilt nur für die Sprache des Projekts.

### Das Programm weitergeben: PACKAGE

**PACKAGE**, rechts von **STOP**, erstellt Installationsprogramme. Sie haben dieselben Seiten wie das von MCPSoftMaker, in elf Sprachen: installieren, reparieren und deinstallieren.

![PACKAGE](../images/package.png)

*PACKAGE: die Systeme, die Texte des Installationsprogramms und die Signatur.*

1. Wählen Sie **WINDOWS**, **LINUX**, **MACOS** oder alle zugleich.
2. Prüfen Sie Name, Version, Herausgeber, den Hinweis zum Akzeptieren und das Symbol.
3. Wählen Sie eine Signatur, wenn Sie ein Zertifikat haben, und klicken Sie auf **CREATE**. Die Tests laufen nur, wenn Sie **Run the tests of the program first** ankreuzen. Weder bei der Installation noch beim Start des Programms erscheint ein Konsolenfenster. Bei einem C#-Programm kreuzen Sie **Encrypt the strings in the source code** an, um die Texte des Programms zu verschlüsseln (AES-256-GCM). Das geschieht in einer Kopie: Ihr Quellcode bleibt unverändert. Konstanten, Attribute und zusammengesetzte Texte (`$"…"`) bleiben lesbar.

| Programm | Systeme | Was der Benutzer braucht |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF und Windows Forms: nur Windows) | Nichts |
| Python | Windows, Linux, macOS | Python 3.10 oder neuer und Internet beim ersten Start für die Pakete |
| Rust | Das System Ihres Computers | Nichts |
| Andere Sprachen, Telefone | Keine | Wählen Sie C# oder Python in RUN: Der Entwurf ist derselbe |

Die Installationsprogramme und ihre `SHA256SUMS` liegen in `dist/installers` des Projekts oder im gewählten Ordner. Ihre Daten, Ihre `.env`-Dateien und die Tests kommen nicht hinein. Ein installiertes Programm behält seine Daten im Ordner seines Benutzers, und das Deinstallieren löscht sie nicht. Zum Erstellen ist das .NET SDK nötig, auch für ein Python-Programm.

**Signatur.** Unter Windows signiert ein Zertifikat des Computers (auch von einer Karte oder einem Onlinedienst wie SimplySign) oder eine PFX-Datei das Programm und sein Installationsprogramm, mit Zeitstempel. Das Passwort wird nie gespeichert. Für Linux schreibt GnuPG eine Signatur neben das Installationsprogramm. Für macOS entsteht die Signatur nur auf einem Mac.

## 8. Ihre Projekte verwalten

![Die Seite PROJECTS](../images/projects.png)

*PROJECTS: jedes Projekt der Datenbank mit seinem Zustand.*

Klicken Sie auf **PROJECTS** und wählen Sie ein Projekt. Das Suchfeld findet einen Namen, eine Gruppe, ein Framework oder einen Zustand.

| Schaltfläche | Was sie tut | Was sie nicht tut |
| --- | --- | --- |
| OPEN | Öffnet den Arbeitsbereich. Ein Doppelklick tut das auch |  |
| DUPLICATE | Kopiert den Entwurf und die Dateien in einen neuen Ordner neben dem Original | Die Kopie hat kein GitHub-Repository |
| RENAME | Ändert den Namen in MCPSoftMaker | Der Ordner und die Namen im Code bleiben gleich |
| EXPORT | Schreibt eine einzige `.softmaker`-Datei mit dem Entwurf und dem Quellcode | Geheimnisse und von Git ignorierte Dateien werden ausgelassen |
| EXPORT DESIGN ONLY | Schreibt eine kleine Datei ohne den Quellcode |  |
| REMOVE | Löscht das Projekt aus der Datenbank, mit seinem finalisierten Programm | Die Dateien des Projekts und GitHub werden nicht angetastet |
| DELETE | Löscht den Entwurf, den Ordner des Projekts und sein Repository auf GitHub endgültig, nach einer Bestätigung | Nichts kann sie zurückbringen. Um das Repository zu löschen, braucht Ihre GitHub-Anmeldung das Recht `delete_repo`; sonst öffnet sich die Seite des Repositorys |

| Zustand | Bedeutung |
| --- | --- |
| IN PROGRESS | Sie arbeiten daran |
| LOCKED | Sein Entwurf kann nicht geändert werden. UNLOCK befindet sich in seinem Arbeitsbereich |
| FINALIZED 1.0 | Diese Version ist in APPLICATIONS |
| FOLDER MISSING | Sein Ordner wurde verschoben oder gelöscht. Sie können den Entwurf noch exportieren oder das Projekt entfernen |

### Ein Projekt an jemanden weitergeben

1. Wählen Sie das Projekt und klicken Sie auf **EXPORT**. Die untere Leiste nennt die Dateien, die ausgelassen wurden, weil sie Geheimnisse enthalten können.
2. Senden Sie die `.softmaker`-Datei.
3. Die andere Person klickt auf **PROJECTS**, **IMPORT A PROJECT**, wählt die Datei und dann einen Namen.

Ein Projekt enthält Code, der auf Ihrem Computer läuft. Importieren und starten Sie nur Projekte von Menschen, denen Sie vertrauen, und lesen Sie **CLAUDE TOOLS**, wenn die untere Leiste meldet, dass das Projekt Hooks oder MCP-Server enthält.

### Ein außerhalb von MCPSoftMaker geschriebenes Programm importieren

1. Klicken Sie in **PROJECTS** auf **IMPORT A PROGRAM** und wählen Sie seinen Ordner.
2. MCPSoftMaker erkennt die Sprache und das Framework und sagt, ob das Programm kompatibel ist. Prüfen Sie das Framework und bestätigen Sie.
3. Das Programm wird in ein neues Projekt kopiert. Sein Code wird gelesen, nie ausgeführt, und der Entwurf wird gefüllt: die Bildschirme in **DESIGN**, die Verbindungen in **LINKS**, die Funktionen in **FUNCTIONS**, die Tabellen in **DATA** und die Modelle in **MODELS**.
4. Prüfen und ändern Sie den Entwurf. **WHOLE DESIGN** in **CODE AGENT** schickt ihn danach an den Agenten.

Ein nicht erkannter Teil bleibt im Code: Zeichnen Sie ihn in **DESIGN**, oder fragen Sie den Agenten.

### Eine Sicherung machen

Verwenden Sie **EXPORT** vor einer großen Änderung oder bevor Sie ein Projekt entfernen. Um alles zu sichern, kopieren Sie auch den Datenordner (Kapitel 2.7), während MCPSoftMaker geschlossen ist.

## 9. Ihre Anwendungen benutzen

![Die Seite APPLICATIONS](../images/applications.png)

*APPLICATIONS: Eine Web-API läuft.*

Klicken Sie auf **APPLICATIONS**. Die Liste zeigt jedes finalisierte Programm, seine Version, seine Notizen und den letzten Start.

| Schaltfläche | Was sie tut |
| --- | --- |
| LAUNCH | Startet das Programm. Ein Programm mit Fenster öffnet sich eigenständig und bleibt offen, wenn MCPSoftMaker schließt |
| STOP | Schließt es |
| OPEN IN BROWSER | Öffnet die Seite eines Webprogramms |
| OPEN WORKSPACE | Geht zu seinem Entwurf |
| NEW VERSION | Öffnet RUN, wo FINALIZE diese Version ersetzt |
| REMOVE | Nimmt es von der Liste. Das Projekt bleibt erhalten |

- Ein Webprogramm endet, wenn Sie MCPSoftMaker schließen.
- Zwei C#- oder Rust-Webprogramme können zusammen laufen: Das zweite bekommt von selbst einen anderen Port.
- Die Dateien, die ein C#- oder Rust-Programm in seinen eigenen Ordner geschrieben hat, bleiben erhalten, wenn Sie eine neue Version finalisieren. **REMOVE** löscht sie.
- Ein Python-, Node.js- oder Java-Programm startet aus dem Ordner seines Projekts: Verschieben Sie diesen Ordner nicht.

## 10. Aus einem Gespräch mit Claude arbeiten

Wenn MCPSoftMaker mit Claude Code verbunden ist (Kapitel 2.5), bitten Sie in eigenen Worten. Das geöffnete Fenster zeigt jede Änderung innerhalb von zwei Sekunden.

| Sie sagen | Was geschieht |
| --- | --- |
| „Öffne MCPSoftMaker“ | Das Fenster öffnet sich |
| „Welche MCPSoftMaker-Beispiele handeln von Finanzen?“ | Claude liest die Liste |
| „Importiere das Beispiel BankApi in C:\Projects als MyBank“ | Das Projekt wird angelegt |
| „Erstelle ein WPF-Projekt namens Shop mit einem Arbeitsbereich für die Verkäufe“ | Das Projekt und seine Bildschirme werden angelegt |
| „Füge eine SQLite-Datenbank mit Kunden und Bestellungen hinzu“ | Die Daten erscheinen in DATA |
| „Dupliziere Shop als ShopTest“, „Exportiere Shop nach D:\Backup\shop.softmaker“ | Das Projekt wird kopiert oder exportiert |
| „/softmaker work“, im Repository GBNEWS | Claude erledigt die Anfragen, die Sie mit LEAVE FOR THE AGENT hinterlassen haben |

## 11. Ihr Projekt zu GitHub senden

1. Legen Sie auf GitHub ein leeres Repository an.
2. Geben Sie seine Adresse in **NEW PROJECT** ein.
3. Klicken Sie auf **SYNCHRONIZE**: Ihre Änderungen werden festgehalten, die von GitHub empfangen und dann Ihre gesendet. Ohne Repository wird nur eine lokale Version festgehalten.

Wenn dieselben Zeilen auf beiden Seiten geändert wurden, wird der Abgleich abgebrochen, und nichts geht verloren. Lösen Sie den Konflikt in Ihrem Editor und synchronisieren Sie dann erneut.

## 12. Ein Problem lösen

| Meldung oder Situation | Lösung |
| --- | --- |
| Close MCPSoftMaker... before installing<br>Schließen Sie MCPSoftMaker... vor der Installation | Schließen Sie das Fenster und die Claude-Code-Sitzungen, die es verwenden |
| Claude Code was not found<br>Claude Code wurde nicht gefunden | Installieren Sie Claude Code oder seine Visual-Studio-Code-Erweiterung und melden Sie sich an |
| Python, npm, Maven or Rust was not found<br>Python, npm, Maven oder Rust wurde nicht gefunden | Installieren Sie das Werkzeug der Sprache (Kapitel 2.1) und starten Sie MCPSoftMaker neu |
| No example was found<br>Kein Beispiel wurde gefunden | Installieren Sie erneut: Die Beispiele werden neben das Programm kopiert |
| The project folder is not empty<br>Der Projektordner ist nicht leer | Wählen Sie einen anderen Namen oder einen anderen Ordner |
| A project is already named...<br>Ein Projekt heißt bereits... | Wählen Sie einen anderen Namen, oder benennen Sie das erste in PROJECTS um |
| The workspace is locked<br>Der Arbeitsbereich ist gesperrt | Klicken Sie in seiner Kopfzeile auf UNLOCK |
| RUN: a port or an address is already in use<br>RUN: Ein Port oder eine Adresse wird bereits verwendet | Ein anderes Programm verwendet sie. Beenden Sie es, in APPLICATIONS oder in seinem eigenen Fenster |
| RUN: the build fails<br>RUN: Das Kompilieren schlägt fehl | Klicken Sie auf ASK AI TO FIX, oder öffnen Sie den Editor |
| A test fails, the application was not finalized<br>Ein Test schlägt fehl, die Anwendung wurde nicht finalisiert | Korrigieren Sie das Programm und finalisieren Sie erneut |
| The previous version is still running<br>Die vorherige Version läuft noch | Schließen Sie das Programm und finalisieren Sie erneut |
| The package is damaged, or was not exported by MCPSoftMaker<br>Das Paket ist beschädigt oder wurde nicht von MCPSoftMaker exportiert | Exportieren Sie das Projekt erneut: Die Datei wurde vielleicht bei der Übertragung abgeschnitten |
| This package was made by a newer version<br>Dieses Paket wurde mit einer neueren Version erstellt | Aktualisieren Sie MCPSoftMaker (Kapitel 2.6) |
| Git asks for a name and an e-mail<br>Git fragt nach einem Namen und einer E-Mail-Adresse | Siehe Kapitel 2.1 |
| An Ollama model does not answer<br>Ein Ollama-Modell antwortet nicht | Starten Sie Ollama und laden Sie das Modell herunter, zum Beispiel `ollama pull llama3.2` |
| A Claude agent does not start<br>Ein Claude-Agent startet nicht | Setzen Sie `ANTHROPIC_API_KEY` und starten Sie das Programm erneut |
| The build runs out of memory<br>Beim Kompilieren reicht der Speicher nicht | Schließen Sie andere Programme |

## 13. Gute Gewohnheiten

- Probieren Sie das Programm nach jeder Anfrage an Claude Code in **RUN** aus.
- Verwenden Sie **DUPLICATE** für ein Projekt, bevor Sie eine große Änderung ausprobieren.
- Bewahren Sie Geheimnisse in Umgebungsvariablen auf, nie in einem Entwurf, einer Anfrage oder im Code.
- Fügen Sie eine Anmeldung und HTTPS hinzu, bevor Sie ein Webprogramm für andere veröffentlichen.
- Eine KI kann sich irren: Prüfen Sie die Ergebnisse, auf die es ankommt.
