# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | **Deutsch** | [Italiano](../it/README.md) | [Español](../es/README.md) | [Português](../pt/README.md) | [中文](../zh/README.md) | [日本語](../ja/README.md) | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> Maßgeblich sind die englische Oberfläche und die englischen Dokumente: Die Übersetzungen wurden von Claude geschrieben und nicht von Muttersprachlern geprüft.

MCPSoftMaker ist ein grafisches Programm und ein MCP-Server für Claude Code. Sie zeichnen ein Programm mit einem visuellen Bildschirm, und Claude Code schreibt seinen Quellcode in ein echtes Projekt auf Ihrer Festplatte. Es läuft unter Windows, Linux und macOS.

![Ein Shop, gezeichnet in MCPSoftMaker: der Entwurf, die Palette und die Eigenschaften](design.png)

| Dokument | Inhalt |
| --- | --- |
| [Installationsanleitung](Installation.md) ([PDF](Installation.pdf)) | Das Programm herunterladen, installieren und mit Claude verbinden |
| [Benutzerhandbuch](UserGuide.md) ([PDF](UserGuide.pdf)) | Das Programm installieren und benutzen, Schritt für Schritt |
| [Referenzhandbuch](Guide.md) ([PDF](Guide.pdf)) | Jede Seite, jede Option, jedes Format und jede Grenze |
| [Beispiele](../../Examples/README.md) | 77 Projekte zum Importieren (auf Englisch) |
| [Alle Sprachen](../README.md) | Die Dokumente in elf Sprachen |

**Demoversion.** Diese Installationsprogramme enthalten die Demoversion von MCPSoftMaker: alle Funktionen, 10 Minuten lang. Danach warten Sie 10 Minuten, bevor Sie sie erneut starten. Die 10 Minuten laufen weiter, wenn das Fenster geschlossen ist, und der MCP-Server teilt sie. Ihre Projekte sind gespeichert, und die Programme, die Sie erstellen, haben kein Zeitlimit.

## Ein Programm in Minuten erstellen, mit oder ohne Claude Code

Schreiben Sie, was das Programm verwaltet, sehen Sie dabei seine Bildschirme, probieren Sie sie aus und klicken Sie auf RUN. MCPSoftMaker schreibt den Quellcode für die C#-Frameworks und für Python (Tkinter, Flask, Bottle, FastAPI) selbst; Claude Code oder Sie können den Rest schreiben oder weiter gehen.

- **QUICK CREATION**: eine Zeile für jede Sache, die verwaltet wird, etwa `Customers: Name, Email`. Die Tabellen, ihre Verbindungen, die Bildschirme oder Routen und die Funktionen entstehen sofort.
- **Vorschau**: VIEW SCREEN, VIEW PAGE oder VIEW PROCESS unten rechts führt den Entwurf mit Beispielzeilen aus, bevor es Code gibt.
- **WRITE THE PROGRAM**: Aus dem Entwurf wird echter C#- oder Python-Code, ohne jede KI. Ihr eigener Code wird nie geändert.
- **Eine andere Sprache**: In RUN startet derselbe Entwurf auch in den anderen Sprachen seiner Programmart, etwa Python für ein C#-Fenster.
- **PACKAGE**: erstellt Installationsprogramme für Windows, Linux und macOS, auf Wunsch signiert, mit denselben Seiten wie das von MCPSoftMaker.
- **Erster Bildschirm**: Wählen Sie den Bildschirm, der zuerst öffnet, auch mit RUN. VIEW zeichnet den Projektbaum von ihm aus neu.
- **DEFINITION**: Ein Doppelklick oder Rechtsklick auf ein Objekt zeigt, was es ist, seine Verbindungen, alle Eigenschaften und Aktionen.
- **Mehrere Datenbanken**: Verbindungen zwischen ihren Tabellen, Indizes für schnelleres Lesen und eine Ansicht, VIEWER, die alle zeichnet.
- **Fertige Bildschirme**: 127 Sätze aus zwölf Gebieten, darunter Finanzen, System, Netzwerk, OS und Kommunikation. Der Zeiger zeigt ein Bild von jedem. Jedes der zwölf Gebiete hat mindestens zehn Sätze.
- **Wissenschaft und Nachrichten**: Plugs, Schritte und fertige Bildschirme für Mathematik, Physik, Biologie und Kommunikation, mit Formeln, die wirklich rechnen.
- **Vier Farbschemas**: hell, dunkel, hellblau und dunkelblau, mit der kleinen Zeichnung oben rechts.
- **Geräte und Karten**: Lesen Sie einen Sensor oder steuern Sie eine Platine über USB, serielle Schnittstelle oder MQTT, zu Beginn mit einem simulierten Gerät; zeigen Sie GPS-Punkte auf einer Karte und messen Sie Entfernungen.
- **DELETE**: löscht nach einer Bestätigung ein Projekt, seinen Ordner und sein GitHub-Repository.

![VIEW SCREEN](../images/preview.png)

![VIEW SCREEN](../images/devices-preview.png)

*Das Beispiel SensorStation in der Vorschau, mit einem simulierten Gerät. Karte: © OpenStreetMap contributors.*

## Ein Rundgang in Bildern

**1. Beginnen Sie mit einem Beispiel oder einem neuen Projekt.** 30 Beispiele sind vollständige Programme mit ihren Tests, und 47 sind Entwürfe zum Ändern und Schreibenlassen.

![Die Seite EXAMPLES](../images/examples.png)

**2. Zeichnen Sie die Bildschirme und sagen Sie, was geschieht.** Eine Funktion ist eine Kette von Schritten; eine Bedingung hat zwei Wege.

![Die Seite FUNCTIONS](../images/functions.png)

**3. Lassen Sie Claude Code das Programm schreiben.** Es liest den Entwurf, schreibt den Code, kompiliert und testet ihn.

![Die Seite CODE AGENT](../images/claude-code.png)

**4. Starten, testen und finalisieren Sie es.** Jederzeit, ab der ersten Minute des Projekts.

![Die Seite RUN](../images/run.png)

**5. Es weitergeben.** PACKAGE erstellt die Installationsprogramme, auf Wunsch mit Signatur.

![PACKAGE](../images/package.png)

**6. Benutzen Sie die fertigen Programme.** Ein Klick startet sie, und Webprogramme zeigen ihre Ausgabe.

![Die Seite APPLICATIONS](../images/applications.png)

**7. Verwalten Sie alle Projekte.** Duplizieren, umbenennen, in eine Datei exportieren, importieren und entfernen.

![Die Seite PROJECTS](../images/projects.png)

## Funktionen

- **Neues Projekt**: Desktop-Anwendung, Webserver, Web-API oder mobile Anwendung in C#, Python, TypeScript, JavaScript, Java, Rust oder C++. Jedes Framework zeigt seine Lizenz an, und kostenpflichtige Komponenten sind gekennzeichnet. Tests, GitHub Actions, Dockerfile, Lizenz und README sind optional oder enthalten.
- **Ein Programm importieren**: Holen Sie ein außerhalb von MCPSoftMaker geschriebenes Programm herein. Es erkennt die Sprache und das Framework, prüft, ob MCPSoftMaker es bauen kann, zeigt ein Prüffenster und kopiert es nach Ihrer Bestätigung in ein neues Projekt, legt ein Git-Repository an und kann es zu GitHub pushen. Build-Ausgaben, Caches und Dateien, die Geheimnisse enthalten können, bleiben außen vor. Seine Bildschirme, Verbindungen, Funktionen, Daten und Modelle werden aus seinem Code gelesen und in MCPSoftMaker gezeichnet.
- **Mit oder ohne Claude Code**: Entwerfen, Gerüstbau, Bearbeiten im eigenen Editor, Ausführen, Exportieren und Importieren funktionieren alle ohne Claude Code. Es wird nur benötigt, um MCPSoftMaker über die Seite CODE AGENT ein Programm für Sie schreiben zu lassen.
- **Zuerst lokal**: Das Projekt liegt in einem lokalen Ordner mit einem Git-Repository. Ein vorhandenes GitHub-Repository kann verbunden und synchronisiert werden.
- **Editor**: findet Visual Studio Code, Cursor, Visual Studio und Rider und installiert die Erweiterungen der Sprache in Visual Studio Code und Cursor.
- **Arbeitsbereiche**: ein Arbeitsbereich pro Projekt, in Gruppen. Ein Baum zeigt das ganze Projekt. Ein Arbeitsbereich kann gesperrt werden.
- **EASY, SIMPLE und EXPERT**: Drei Schaltflächen oben rechts wählen die Ansicht. EASY ist für Personen, die noch nie ein Programm erstellt haben: Jede Seite erklärt sich selbst, und **EASY ASSISTANCE** erstellt mit Ihnen etwas, eine Frage nach der anderen, mit Beispielen und der Hilfe einer KI, wenn es eine gibt. SIMPLE, die Ansicht beim ersten Start, zeigt nur, was ein kleines Programm braucht. EXPERT zeigt alle Seiten und Optionen.
- **DESIGN**: Ziehen Sie Plugs (Steuerelemente oder Endpunkte) auf einen Bildschirm, verschieben Sie sie und ändern Sie ihre Größe, und ziehen Sie dann von einem orangefarbenen Punkt zu einem anderen Plug, um sie zu verbinden.
- **LINKS**: Karte der Fenster, MDI-Unterfenster, Arbeitsbereiche, Dialoge, Seiten oder Ressourcen und der Verbindungen zwischen ihnen.
- **FUNCTIONS**: Schritte, die miteinander und mit den Objekten des Projekts verbunden sind.
- **Eigenschaften und Aktionen**: Bildschirme, Plugs, Verbindungen, Funktionen, Schritte und Daten haben eigene Eigenschaften, die vor dem Schreiben des Codes durch Claude Code eingestellt werden. Das Menü ACTIONS erledigt übliche Arbeiten sofort: duplizieren, ausrichten, eine Verbindung umkehren, einen Schritt einfügen, ordnen.
- **DATA**: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV oder XML, mit Tabellen. SQLite und Dateispeicher können im Projektordner angelegt werden. Ein Editor baut die Tabellen, zeigt und ändert die Zeilen der Datei und führt SQL-Befehle aus.
- **MODELS**: ein Assistent (Scenario, Data, Train, Evaluate, Use), der ein kleines Modell auf Ihrem Computer trainiert: Texterzeugung, Einordnung von Texten, Fragen und Antworten, Vorhersage einer Zahl oder Textgruppen. Er verwendet auch die Modelle von Ollama und 24 Mikromodelle von Microsoft und anderen Firmen, trainiert ein Modell erneut und verbindet mehrere Modelle zu einem einzigen.
- **AGENTS**: einfache oder rekursive KI-Agenten für Ihr Programm, mit Claude oder Ollama.
- **CLAUDE TOOLS**: Skills, Sub-Agenten, Hooks und MCP-Server für Claude Code.
- **CODE AGENT**: eine Eingabe, die den Entwurf und Ihre Anfrage an Claude Code sendet.
- **Wahl des Agenten**: Die Liste links bestimmt jederzeit, wer den Code schreibt: Claude Code, Codex (ChatGPT), Mistral Vibe, GitHub Copilot, Gemini CLI, Cursor und 16 weitere, Ihr eigener Befehl oder eine Webseite wie ChatGPT oder Le Chat.
- **COLORS** (FARBEN): fertige Farbschemas oder eigene Farben für Hintergrund, Texte und Schaltflächen, für einen Plug, einen Bildschirm oder das ganze Programm, in Fenstern und Webseiten.
- **RUN**: startet und testet das Programm jederzeit, installiert die Pakete von Python- und Node.js-Projekten und öffnet ein Webprogramm im Browser. Nach einem Fehler bereitet ein Klick die Anfrage vor, mit der Claude Code ihn beheben soll.
- **APPLICATIONS**: die finalisierten Programme mit Version und Notizen, zum Starten, Beenden, Aktualisieren oder Entfernen.
- **PROJECTS**: die Projekte der Datenbank duplizieren, umbenennen, exportieren, importieren oder entfernen. Ein exportiertes Projekt ist eine einzige `.softmaker`-Datei, mit oder ohne Quellcode. Geheimnisse und von Git ignorierte Dateien bleiben draußen.
- **Elf Sprachen**: Die Oberfläche startet auf Englisch. Die Liste oben rechts stellt sie auf Französisch, Deutsch, Italienisch, Spanisch, Portugiesisch, Chinesisch, Japanisch, Arabisch, Russisch oder Hindi um, und jede Seite behält ihren Aufbau.
- **EXAMPLES**: 77 Projekte für jedes Framework, im Ordner [Examples](../../Examples/README.md).

### Desktop-Anwendungen

| Sprache | Frameworks |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

WPF- und Windows-Forms-Programme starten nur unter Windows. Linux und macOS können sie trotzdem kompilieren. Ein .NET-MAUI-Projekt braucht eine weitere Installation, die Administratorrechte verlangt: `dotnet workload install maui-windows`.

### Websites und Web-APIs

| Sprache | Website | Web-API |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django, Flask mit Jinja2, FastAPI mit Jinja2, Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React (TSX oder JSX), Vue (Vite), Express mit EJS | Express, Fastify |
| Java | Spring Boot mit Thymeleaf | Spring Boot REST, Javalin |
| Rust | Axum mit Askama | Axum |
| C++ | Drogon mit CSP-Seiten (CMake) | Crow (CMake) |

- **Django** bringt seine Verwaltungsseite und SQLite mit. Setzen Sie auf einem echten Server `DJANGO_SECRET_KEY`, `DJANGO_ALLOWED_HOSTS` und, hinter HTTPS, `DJANGO_TRUSTED_ORIGINS`.
- **React** verwendet Vite. Die Seiten laufen im Browser: Ihre Daten kommen von einer Web-API. Das Dockerfile liefert sie mit nginx aus.

### Mobile Anwendungen

| Framework | Sprache | Läuft auf |
| --- | --- | --- |
| Avalonia | C# | Android, iPhone und Computer |
| .NET MAUI | C# | Android und iPhone |
| Blazor PWA | C# | Dem Browser jedes Telefons, ohne App-Store |
| Kivy | Python | Android und iPhone |
| Expo | TypeScript | Android und iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android, iPhone und Computer |

Das README jedes Projekts nennt die Befehle für ein Telefon. Android braucht das Android SDK und Java; ein iPhone braucht einen Mac mit Xcode.

### Plugs nach Fachgebiet und fertige Bildschirme

Die Paletten von DESIGN und FUNCTIONS enthalten Plugs und Schritte für Wissenschaft, Verwaltung, Finanzen, Video und Audio, Spiele, E-Mail und Mobilgeräte. **ADD READY-MADE SCREENS** zeichnet die Bildschirme, Verbindungen und Funktionen eines ganzen Fachgebiets. Das ist ein Entwurf: Claude Code schreibt danach den Code.

![DESIGN: Physics](../images/science.png)

![DESIGN: Farben](../images/colors.png)

### C#-Code, der dem Projekt hinzugefügt wird

Dieser Code braucht weder MCPSoftMaker noch Windows. Ein Programm in einer anderen Sprache ruft ihn über den REST-Server auf.

| Projekt | Inhalt |
| --- | --- |
| `<Name>.Models` | Die trainierten Modelle und die Ollama-Clients, ohne jedes Paket |
| `<Name>.Agents` | Die KI-Agenten mit ihren Grenzen (Runden, Ebenen, Agenten, Tokens, Minuten) und Freigaben |
| `<Name>.Api` | REST-Server für die Modelle und die Agenten |
| `<Name>.Security` | Die hauseigene Sicherheitsbibliothek: Chiffren, TCP und das postquantensichere ML-KEM, ohne Paket |

Ein Claude-Agent verwendet die Claude-API, die getrennt von Claude Code abgerechnet wird:

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

Sein Standardmodell, Claude Opus 5.6, verlangt eine Datenaufbewahrung von 30 Tagen. Wenn Claude eine Anfrage ablehnt, kann ein Ersatzmodell antworten.

### Sicherheit, Verschlüsselung und Kommunikation

Ein Projekt kann eine hauseigene Sicherheitsbibliothek erhalten, **ohne externes Paket**, geschrieben für C# und für Rust. Sie wird als `<Name>.Security` in das Projekt kopiert (ein Rust-Modul `security`), und die Paletten DESIGN und FUNCTIONS erhalten Sicherheitsschritte (verschlüsseln, entschlüsseln, hashen, signieren, eine Signatur prüfen, einen Schlüssel austauschen, einen Schlüssel aus einem Passwort ableiten sowie der TCP-Server, verbinden, senden und empfangen).

| Teil | Inhalt |
| --- | --- |
| Chiffren | AES-256-GCM und ChaCha20-Poly1305 (authentifiziert), PBKDF2-Passwörter, SHA-2, HMAC; in C# außerdem RSA-OAEP, ECDH und ECDSA |
| Post-Quanten | ML-KEM-768 (FIPS 203), von Grund auf auf einem hauseigenen Keccak geschrieben, mit einer Hülle, die es mit einer schnellen Chiffre verbindet. Die C#- und die Rust-Fassung stimmen Byte für Byte überein |
| Kommunikation | Ein TCP-Client und -Server über IPv4 und IPv6 zugleich, mit einem optionalen sicheren Modus: TLS in C#, ein mit ML-KEM verschlüsselter Kanal in Rust |

Die gängigen Chiffren in C# nutzen die in die Plattform eingebaute Kryptografie, die geprüft ist; das postquantensichere ML-KEM und die Hashes sind hauseigen, damit ein Programm von nichts Äußerem abhängt. Die hauseigene Kryptografie wird für dieses Produkt bereitgestellt; prüfen Sie sie vor einem sicherheitskritischen Einsatz.

Ein C#-Projekt kann beim Finalisieren auch **verschleiert und geschützt** werden:

- **Verschleiern** verbirgt die Klartext-Zeichenketten des Programms. Die Arbeit geschieht an einer Kopie, sodass Ihre eigene Quelle nie verändert wird, und Stellen, an denen eine Zeichenkette nicht zu einem Aufruf werden kann (Konstanten, Attribute, `case`-Marken, interpolierte, wörtliche und rohe Zeichenketten), bleiben unangetastet.
- **Manipulationsschutz** erstellt eine gehärtete Release-Fassung (keine Symbole, keine Debugger-Unterstützung), lässt das fertige Programm die Ausführung unter einem Debugger verweigern und versiegelt es mit seinem eigenen Hash, sodass eine spätere Änderung der Datei bemerkt wird. Ein verwaltetes Programm kann kein echtes Geheimnis bewahren; das stoppt also gelegentliche Manipulation und gewöhnliches Debugging, nicht einen geduldigen Reverse-Engineer.

Wählen Sie die Optionen beim Anlegen eines Projekts, oder fügen Sie sie später mit dem Werkzeug `add_security` hinzu.

### E-Mail

Die FUNCTIONS-Palette hat eine Gruppe **Email**, damit ein Programm E-Mail als Client, als Server oder als beides nutzen kann: ein Postfach öffnen und mit SMTP senden, mit IMAP oder POP3 abrufen und lesen, eine Nachricht mit ihren Anhängen verfassen, einen Server betreiben, der über SMTP auf IPv4 und IPv6 empfängt, und die eingehende Post durch Auswerten und Filtern nach Regeln verarbeiten. Claude Code schreibt dies mit der Mail-Bibliothek des Projekts, etwa MailKit für C#; der Entwurf speichert nur die Absicht und die Namen, niemals ein Konto oder ein Passwort.

## Start

Laden Sie das Installationsprogramm für Ihr System aus dem Ordner [Installation](../../Installation) herunter und folgen Sie der [Installationsanleitung](Installation.md). Der Quellcode liegt in einem privaten Repository.

## Verwendung aus Claude Code

Claude kann die Oberfläche öffnen, ein Beispiel importieren, Projekte anlegen, duplizieren und exportieren, Bildschirme, Steuerelemente, Verbindungen, Datenquellen, Funktionen, fertige Bildschirme, Modelle, Agenten, einen REST-Server und Claude-Code-Werkzeuge hinzufügen, einen Entwurf lesen und die mit **LEAVE FOR THE AGENT** gespeicherten Anfragen bearbeiten. Die geöffnete Oberfläche zeigt die Änderungen innerhalb von zwei Sekunden.

## Was Claude Code tun darf

**GENERATE** führt Claude Code im Projektordner aus, mit Ihrem Konto und dessen Nutzungsgrenzen. Es darf Dateien bearbeiten und die Kompilier-, Test- und Paketbefehle der Sprache ausführen. Andere Befehle werden abgelehnt. Prüfen Sie den Code, bevor Sie ihn veröffentlichen.

## Grenzen

- MCPSoftMaker wird unter Windows, Linux (Ubuntu) und macOS von GitHub Actions kompiliert, installiert und getestet. Unter macOS laufen alle Tests außer dem, der prüft, ob das Layout in allen Sprachen gleich ist, da dieser von der Textmessung des Systems abhängt. Unter Linux und macOS hat noch niemand sein Fenster von Hand benutzt. Ein anderes Unix-System wie FreeBSD braucht eine eigene Version von .NET 11 und wurde nicht ausprobiert.
- Unter Linux und macOS beendet **STOP** ein finalisiertes Programm mit Fenster sofort, ohne nach dem Speichern zu fragen.
- RUN und FINALIZE wurden mit C#-, Python- und Rust-Projekten getestet. Die Befehle für Node.js und Java wurden aus RUN noch nicht ausprobiert. Eine Anwendung für ein Telefon kann nicht finalisiert werden.
- Die Programme, die MCPSoftMaker selbst schreibt, wurden mit den C#-Frameworks gebaut und ausprobiert. Die mobile Version wurde nur auf einem Computer ausprobiert.
- Die Programme, die Claude Code aus den 47 Entwurfsbeispielen schreibt, wurden nicht getestet.
- Ein importiertes Projekt enthält Code, den jemand anderes geschrieben haben kann: Führen Sie ihn nur aus, wenn Sie dem Autor vertrauen.
- Das GitHub-Repository muss bereits existieren: MCPSoftMaker legt es nicht an.
- Ein Synchronisierungskonflikt wird nie erzwungen: Der Abgleich wird abgebrochen, und der Konflikt muss in einem Editor gelöst werden.
- Der Entwurf wird beim Import eines Programms aus dem Code gelesen. Spätere Änderungen im Code erscheinen nicht in der Oberfläche.
- Die Projekte mit C#, Django, Flask, FastAPI, React, Express, Swing und Spring Boot, Tkinter, PySide6, Electron, die Desktop-Version von Avalonia mobil, die PWA, Expo und die Rust-Projekte wurden kompiliert oder getestet. Das Kivy-Fenster und das Android-Java-Projekt wurden noch nicht ausgeführt.
- Die Dockerfiles und die GitHub-Actions-Workflows wurden noch nicht ausgeführt.
- Auf einem Telefon wurde noch keine Anwendung installiert. Der Code für Android, iPhone und MAUI mobil lässt sich kompilieren, aber die Installationspakete wurden nicht erstellt.
- .NET MAUI für Computer wurde unter Windows kompiliert und gestartet, nicht auf einem Mac.
- Die Agenten wurden mit simulierten Claude- und Ollama-Servern getestet, nicht mit den echten Diensten.
- Ein kleines trainiertes Modell ahmt den Stil Ihrer Texte nach: Es kennt keine Fakten. Multimodale Modelle werden über Ollama verwendet, nicht erstellt.
- Der REST-Server antwortet nur dem lokalen Computer und hat keine Anmeldung. Fügen Sie eine hinzu, mit HTTPS, bevor Sie ihn veröffentlichen.
- Serverdatenbanken werden im Entwurf beschrieben; Claude Code schreibt die Verbindung.
- Die Python-Programme, die MCPSoftMaker schreibt, wurden unter Windows mit Python 3.13 ausprobiert.
- Die Installationsprogramme von PACKAGE wurden unter Windows für die drei Systeme erstellt. Die für Windows wurden ausprobiert: installieren und deinstallieren. Die für Linux und macOS wurden nicht gestartet, die für Rust-Programme wurden nicht erstellt, und die Signatur von Apple wurde nicht ausprobiert.

## Speicherung und Sicherheit

Arbeitsbereiche werden in `softmaker.db` (SQLite) im Datenordner gespeichert:

| System | Datenordner |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux und andere Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

Setzen Sie `MCPSOFTMAKER_DB`, um eine andere Datei zu verwenden. Die finalisierten C#- und Rust-Programme liegen daneben im Ordner `apps`. Schreiben Sie nie ein Passwort in eine Anfrage oder eine Datenquelle: Beide sind nicht verschlüsselt. Der Entwurf wird auch in `.softmaker/DESIGN.md` im Projekt geschrieben und damit an sein GitHub-Repository gesendet.

## Aufbau

- `src/MCPSoftMaker.Core`: Metadaten, Projektdateien, Pakete, Ausführung, Anwendungen, Modelle, Agenten, Git, Editoren und Claude Code. `Portable` und `Templates` enthalten den Code, der in Projekte kopiert wird.
- `src/MCPSoftMaker`: Avalonia-Oberfläche und MCP-Server mit `--mcp`.
- `Examples`: ein Ordner für jedes Beispiel, neben das Programm kopiert.
- `Install`: das grafische Assistenten-Installationsprogramm für Windows, Linux und macOS.
- `Documents`: die Dokumente in elf Sprachen, ein Ordner für jede Übersetzung. `python build.py` schreibt ihre PDF-Dateien.
- `tests/MCPSoftMaker.Tests`: Kern, Pakete, Oberfläche (simulierte Maus), MCP-Server, erzeugter Code und Beispiele. `Screenshots.cs` zeichnet die Bilder der Handbücher neu.

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Die `GeneratedCodeTests` und die `ExampleRunTests` kompilieren und starten echte Projekte und dauern mehrere Minuten. Die zweiten brauchen Python 3 und für seine Beispiele Rust. GitHub Actions führt alle Tests unter Windows, Linux und macOS aus. Nur für die schnellen Tests fügen Sie `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"` hinzu.
