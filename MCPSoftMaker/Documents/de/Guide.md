# MCPSoftMaker: Referenzhandbuch

[English](../Guide.md) | [Français](../fr/Guide.md) | **Deutsch** | [Italiano](../it/Guide.md) | [Español](../es/Guide.md) | [Português](../pt/Guide.md) | [中文](../zh/Guide.md) | [日本語](../ja/Guide.md) | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> Maßgeblich sind die englische Oberfläche und die englischen Dokumente: Die Übersetzungen wurden von Claude geschrieben und nicht von Muttersprachlern geprüft.

Die Beschreibung von MCPSoftMaker: jede Seite und Option, wie es innen arbeitet, seine Dateien, seine Formate und seine Grenzen. Um es zu installieren und seine Benutzung Schritt für Schritt zu lernen, lesen Sie das [Benutzerhandbuch](UserGuide.md).

![Ein Arbeitsbereich](design.png)

*Ein Arbeitsbereich: links die Projekte und Seiten, dann der Baum, die Palette, die Zeichenfläche und die Eigenschaften.*

## 1. Überblick

MCPSoftMaker ist zwei Programme in einem:

Schreiben Sie, was das Programm verwaltet, sehen Sie dabei seine Bildschirme, probieren Sie sie aus und klicken Sie auf RUN. MCPSoftMaker schreibt den Quellcode für die C#-Frameworks selbst; Claude Code oder Sie können den Rest schreiben oder weiter gehen.

- eine **Desktop-Anwendung**, in der Sie ein Programm mit einem visuellen Bildschirm zeichnen;
- ein **MCP-Server** für Claude Code, gestartet mit `--mcp`, mit dem Claude dieselben Entwürfe liest und ändert.

Beide arbeiten mit derselben SQLite-Datenbank. Das Fenster sucht nach Änderungen und zeigt innerhalb von zwei Sekunden, was Claude getan hat.

### Von der Zeichnung zum Programm

1. **Anlegen** oder **importieren**: MCPSoftMaker schreibt ein echtes Projekt auf die Festplatte, mit einem kleinen Programm, das startet, und einem Git-Repository.
2. **Zeichnen**: Bildschirme, Verbindungen, Funktionen und Daten werden in der Datenbank gespeichert.
3. **Beschreiben**: Der Entwurf wird auch als Text in `.softmaker/DESIGN.md` im Projekt geschrieben.
4. **Erzeugen**: Claude Code liest diese Datei und schreibt den Quellcode.
5. **Starten und testen**: Das Programm startet jederzeit von der Seite RUN.
6. **Finalisieren**: Das Programm wird getestet, kompiliert und zu APPLICATIONS hinzugefügt.
7. **Exportieren**: Das Projekt wird zu einer Datei, zum Aufbewahren oder Weitergeben.

Das Projekt hängt nie von MCPSoftMaker ab: Es ist ein gewöhnliches Projekt mit eigenem README und eigenen Befehlen.

### Die Seiten

| Ort | Seite | Zweck |
| --- | --- | --- |
| Links | NEW PROJECT | Legt ein Projekt an |
| Links | PROJECTS | Öffnet, dupliziert, benennt um, exportiert, importiert und entfernt die Projekte |
| Links | EXAMPLES | Importiert ein fertiges Projekt |
| Links | APPLICATIONS | Startet und verwaltet die finalisierten Programme |
| Arbeitsbereich | DESIGN | Platziert die Plugs auf einem Bildschirm |
| Arbeitsbereich | LINKS | Verbindet die Bildschirme, Seiten oder Ressourcen |
| Arbeitsbereich | FUNCTIONS | Beschreibt Schritt für Schritt, was geschieht |
| Arbeitsbereich | DATA | Beschreibt Datenbanken und Dateien |
| Arbeitsbereich | MODELS | Erstellt ein kleines Sprachmodell oder verwendet ein großes |
| Arbeitsbereich | AGENTS | Fügt dem Programm KI-Agenten hinzu |
| Arbeitsbereich | CLAUDE TOOLS | Gibt Claude Code Werkzeuge für dieses Projekt |
| Arbeitsbereich | CODE AGENT | Lässt das Programm schreiben |
| Arbeitsbereich | RUN | Startet, testet und finalisiert das Programm |

Eine arbeitende Seite behält ihren Platz: MCPSoftMaker bittet Sie, die Arbeit zu beenden oder zu warten, bevor es eine andere Seite öffnet.

## 2. Der Arbeitsbereich

| Bereich | Zweck |
| --- | --- |
| Liste links | Die Projekte, nach Gruppe gefiltert |
| Schwarze Leiste | Die Reiter |
| Kopfzeile | Nummer, Gruppe, Name, Framework und Ordner, dann OPEN EDITOR, SOURCE FOLDER, SYNCHRONIZE und LOCK |
| EASY, SIMPLE, EXPERT | Die Ansicht: geführt für Anfänger, nur das Nötige für ein kleines Programm oder alles. Oben rechts |
| EASY ASSISTANCE | Öffnet den Assistenten der Seite: eine Frage nach der anderen, mit Beispielen und der Hilfe einer KI (nur in der Ansicht EASY) |
| Sprachliste | Die Sprache der Oberfläche, oben rechts |
| PROJECT | Der Baum des ganzen Projekts. Ein Klick öffnet das Objekt im richtigen Reiter |
| PALETTE | Was Sie auf die Zeichenfläche ziehen können. Die Liste oben wählt ein Fachgebiet. Ziehen Sie den rechten Rand, um sie breiter zu machen und lange Namen zu lesen. Jedes Fachgebiet hat mindestens acht Plugs oder Schritte |
| Liste über der Zeichnung | Wählt einen Bildschirm in DESIGN, eine Verknüpfung in LINKS oder eine Funktion in FUNCTIONS. DELETE SCREEN, DELETE LINK oder DELETE FUNCTION daneben löscht das gewählte Objekt |
| Show the links<br>Links zeigen | Zeigt oder verbirgt die Linien zwischen den Plugs in DESIGN |
| PROPERTIES | Die Einstellungen des gewählten Objekts. Ein Wert wird gespeichert, wenn Sie das Feld verlassen oder die Eingabetaste drücken. Die Liste darüber wählt einen Plug des Bildschirms, und ACTIONS erledigt übliche Arbeiten |
| Liste über den Eigenschaften | Die Objekte der offenen Seite: die Plugs des Bildschirms, die Objekte der Verknüpfung, die Schritte der Funktion, die Daten oder die Modelle. Eigenschaften und Aktionen folgen Ihrer Wahl. Sie ist in DESIGN, LINKS, FUNCTIONS, DATA und MODELS |
| Untere Leiste | Das Ergebnis der letzten Aktion oder der Grund einer Ablehnung |

Wählen Sie den Namen des Projekts oben im Baum, um Gruppe und Beschreibung zu ändern, das Raster zu zeigen, vor jedem Löschen eine Bestätigung zu verlangen oder nach jeder Erzeugung zu synchronisieren.

**LOCK** lehnt jede Änderung des Entwurfs ab, auch von Claude.

### Die Sprache der Oberfläche

Die Oberfläche startet auf Englisch. Die Liste oben rechts stellt sie sofort auf Französisch, Deutsch, Italienisch, Spanisch, Portugiesisch, Chinesisch, Japanisch, Arabisch, Russisch oder Hindi um. Die Wahl bleibt für das nächste Mal erhalten.

Eine Übersetzung nimmt den Platz ihres englischen Textes ein und wird etwas kleiner geschrieben, wenn sie länger ist: Jede Seite behält in allen Sprachen denselben Aufbau.

Was Sie schreiben, der Inhalt der Beispiele, die Entwürfe in der Datenbank, die Antworten des MCP-Servers und die Ausgabe der Programme werden nicht übersetzt.

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| Feld | Regel |
| --- | --- |
| Name | 2 bis 50 Buchstaben, Ziffern, "-" oder "_", beginnend mit einem Buchstaben. Einige Namen wie System sind reserviert. Er wird zum Namen des Ordners und des Codes |
| Description<br>Beschreibung | Freier Text, den Claude Code liest |
| Workspace group<br>Gruppe von Arbeitsbereichen | Ordnet die Liste links |
| Author, Project license<br>Autor, Projektlizenz | MIT, Proprietary (proprietär) oder None (keine). Die ersten beiden schreiben eine LICENSE-Datei |
| Local folder<br>Lokaler Ordner | Das Projekt bekommt darin seinen eigenen Ordner. Ein Ordner, der etwas enthält, wird abgelehnt |
| GitHub repository<br>GitHub-Repository | Optional. Es muss existieren. Wenn es schon ein Programm enthält, bleiben dessen Dateien erhalten |
| Screen system<br>Bildschirmsystem | Unabhängige Fenster, MDI oder Arbeitsbereiche für eine Desktop-Anwendung; übereinanderliegende Bildschirme oder Reiter unten für ein Telefon |
| Main data storage<br>Hauptdatenspeicher | SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV oder XML |
| Optional components<br>Optionale Komponenten | Bibliotheken, die Claude Code beim Schreiben des Programms hinzufügt. „Free only“ blendet die kostenpflichtigen aus. Lassen Sie den Zeiger auf einer Komponente, um zu lesen, wozu sie dient |
| Security<br>Sicherheit | Die hauseigene Sicherheitsbibliothek, und für C# die Verschleierung der Zeichenketten und der Manipulationsschutz |
| Editor | Visual Studio Code, Cursor, Visual Studio oder Rider, auf dem Computer gefunden. In den ersten beiden werden die Erweiterungen der Sprache installiert |

### Schnell erstellen

Schreiben Sie in **What does the program manage?** eine Sache pro Zeile und dann ihre Felder, oder wählen Sie ein Beispiel aus der Liste. Die Bildschirme erscheinen sofort rechts:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker errät die Typen und Verbindungen aus den Namen: *Date* ist ein Datum, und *Customer* in *Orders* zeigt auf *Customers*. Ein Typ kann auf einen Namen folgen, etwa `Grade real`. Es erstellt die Tabellen, ein Menü, eine Liste und ein Formular für jede Tabelle und die Funktionen zum Suchen, Speichern und Löschen; für eine Web-API die Routen. In einem bestehenden Projekt verwenden Sie **QUICK CREATION** in **DESIGN**.

### Was geschrieben wird

| Datei | Inhalt |
| --- | --- |
| `src/<Name>` | Der Quellcode (`app` in Python, `src` in TypeScript, Java und Rust) |
| `tests` | Die automatischen Tests, falls gewählt |
| `README.md` | Die Befehle zum Starten und Testen des Programms |
| `.gitignore`, `.gitattributes`, `.editorconfig` | Die Einstellungen von Git und den Editoren |
| `.github/workflows` | Das Kompilieren auf GitHub, falls gewählt |
| `Dockerfile` | Für einen Server, falls gewählt |
| `.softmaker/DESIGN.md` | Der Entwurf als Text |

Die erste Version wird sofort in Git festgehalten.

### C#-Teile, die einem Projekt hinzugefügt werden

| Projekt | Inhalt |
| --- | --- |
| `<Name>.Models` | Die trainierten Modelle und die Ollama-Clients, ohne jedes Paket |
| `<Name>.Agents`, `<Name>.AgentApp` | Die KI-Agenten und ein Programm, um sie in einem Terminal auszuführen |
| `<Name>.Api` | Der REST-Server für die beiden anderen |
| `<Name>.Security` | Die hauseigene Sicherheitsbibliothek: Chiffren, TCP und das postquantensichere ML-KEM, ohne Paket |

Ein C#-Programm nutzt sie direkt. Ein Python-, TypeScript-, Java- oder Rust-Programm nutzt sie über den REST-Server. Die Sicherheitsbibliothek ist auch für Rust geschrieben, als Modul `security` im Projekt.

## 4. DESIGN

![Ein mobiler Bildschirm](../images/mobile.png)

*DESIGN: eine mobile Anwendung mit den Plugs eines Telefons.*

Ein **Plug** ist ein Steuerelement eines Bildschirms oder eine Anfrage einer Web-API.

In der Palette trägt jeder Plug, jeder Schritt und jede Art ein kleines Symbol, das an seine Aufgabe erinnert; das Symbol entfällt dort, wo es die Beschriftung verdrängen würde.

| Aktion | Wie |
| --- | --- |
| Hinzufügen | Aus der Palette ziehen, doppelklicken oder die Eingabetaste darauf drücken |
| Verschieben | Maus oder Pfeiltasten. Die Positionen folgen einem Raster |
| Größe ändern | Das Quadrat unten rechts ziehen |
| Löschen | Entf-Taste oder DELETE |
| Zwei Plugs verbinden | Den orangefarbenen Punkt des ersten auf den zweiten ziehen. Eine Funktion mit beiden wird angelegt |
| Ein ganzes Fachgebiet hinzufügen | ADD READY-MADE SCREENS: die Bildschirme, ihre Verbindungen und ihre Funktionen. Jedes der zwölf Gebiete hat mindestens zehn Sätze. |

| Projektart | Bildschirmarten |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| Web-API | Resource |
| Mobile application | Screen, Tab, Modal |

Der Name (**name**) eines Plugs wird zu einem Namen im Code: Buchstaben, Ziffern und "_", beginnend mit einem Buchstaben, einmalig auf jedem Bildschirm. **Text** ist, was der Benutzer sieht: bei einer Tabelle die Spalten, getrennt durch "|"; bei einer Anfrage ihre Route. **What it does** ist die Anweisung für Claude Code.

Die Namen der Plugs jedes Fachgebiets stehen in Anhang B.

### Eigenschaften und Aktionen

Die Eigenschaften bereiten die Arbeit vor, bevor Claude Code den Code schreibt, und er hält sie ein. Die Schaltfläche **ACTIONS** über den Eigenschaften erledigt übliche Arbeiten sofort, ohne Claude Code. Einige Beispiele:

| Objekt | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Bildschirm | **Title** (Titel), **Color theme** (Farbschema), **First screen** (Erster Bildschirm), **Sign-in required** (Anmeldung nötig) | **DUPLICATE** (DUPLIZIEREN), **ADD A SCREEN OPENED BY THIS ONE** (VON HIER GEÖFFNETEN BILDSCHIRM HINZUFÜGEN), **WRITE THIS SCREEN WITH AI** (DIESEN BILDSCHIRM MIT KI SCHREIBEN) |
| Plug | **Data shown** (Gezeigte Daten), **Required** (Pflicht), **Format to check** (Zu prüfendes Format), **Text color** (Textfarbe), **Keyboard shortcut** (Tastenkürzel) | **DUPLICATE** (DUPLIZIEREN), **CENTER** (ZENTRIEREN), **FULL WIDTH** (VOLLE BREITE), **ADD ITS FUNCTION** (SEINE FUNKTION HINZUFÜGEN) |
| Verbindung | **How it opens** (Art des Öffnens), **Transition** (Übergang), **Only when** (Nur wenn) | **REVERSE** (UMKEHREN), **ADD THE LINK BACK** (RÜCKVERBINDUNG HINZUFÜGEN), **ADD THE BUTTON THAT OPENS IT** (ÖFFNENDE SCHALTFLÄCHE HINZUFÜGEN) |
| Funktion und Schritt | **When it runs** (Wann sie läuft), **Keep the result as** (Ergebnis behalten als), **If it fails** (Bei Fehlschlag), **Number of tries** (Anzahl der Versuche) | **DUPLICATE** (DUPLIZIEREN), **ADD THE NEXT STEP** (NÄCHSTEN SCHRITT HINZUFÜGEN), **INSERT A STEP** (SCHRITT EINFÜGEN), **ARRANGE THE STEPS** (SCHRITTE ORDNEN) |
| Daten | **First rows to add** (Erste Zeilen zum Hinzufügen), **Back up** (Sichern), **Encrypted connection** (Verschlüsselte Verbindung) | **DUPLICATE** (DUPLIZIEREN) |

### Ausprobieren und definieren

- **VIEW SCREEN**, **VIEW PAGE** oder **VIEW PROCESS** unten rechts öffnet die Live-Vorschau: Schaltflächen, Listen und Funktionen arbeiten mit Beispielzeilen im Speicher. Nichts wird auf die Platte geschrieben, und die Vorschau folgt Ihren Änderungen.
- **Start with** unten wählt den ersten Bildschirm des Programms. **RUN** öffnet ihn zuerst.
- **VIEW** über dem Baum zeigt die Hierarchie des Programms ab seinem ersten Bildschirm: was was öffnet, und die Funktionen jedes Teils.
- **DEFINITION** unten rechts oder ein Doppelklick oder Rechtsklick auf ein Objekt öffnet das Fenster mit allen Eigenschaften, Verbindungen und Aktionen.
- In **LINKS** listet das Feld die Aktionen des Programms auf: den Bildschirm, was die Aktion startet, die Aktion und den Bildschirm, der sich öffnet. Ein kleines Schild an jeder Verbindung sagt dasselbe.
- Lassen Sie den Zeiger zwei Sekunden auf einer Aktion, um zu lesen, was sie tut, und auf einem Satz fertiger Bildschirme, um sein Bild zu sehen.
- Die Zeile unten schlägt den nächsten Schritt vor, mit einer Schaltfläche, die ihn ausführt.

![VIEW SCREEN](../images/preview.png)

*Die Live-Vorschau: Das Programm arbeitet, bevor sein Code geschrieben ist.*

### Farben

Die Schaltfläche **COLORS** (FARBEN) in DESIGN ändert die Farben der Bildschirme und der Webseiten, in SIMPLE und in EXPERT:

- Wählen Sie ein Farbschema: Hell, Nacht, Ozean, Wald, Sonnenuntergang, Rosa, Violett, Sand, Schiefer oder hoher Kontrast.
- Oder wählen Sie die Farbe des Hintergrunds, der Texte und der Schaltflächen selbst. **On every screen** (auf jedem Bildschirm) ändert das ganze Programm auf einmal.
- Ein Plug hat in seinen Eigenschaften eine eigene Textfarbe (**Text color**) und Hintergrundfarbe (**Background color**). **USE THESE COLORS EVERYWHERE** gibt sie den anderen derselben Art.

![DESIGN](../images/colors.png)

*DESIGN mit den Farben Ozean.*

Ein Text ohne eigene Farbe bleibt lesbar: MCPSoftMaker wählt je nach Hintergrund eine dunkle oder helle. Die Vorschau und das Programm, das MCPSoftMaker schreibt, verwenden dieselben Farben.

## 5. LINKS

![LINKS](../images/links.png)

*LINKS: die Karte der Bildschirme.*

Jeder Kasten ist ein Bildschirm mit der Anzahl seiner Plugs. Eine Verbindung bedeutet „öffnet“. Sie hat eine Beschriftung und, in **Opened by**, den Plug, der das tut. Eine Karte mit einer Spalte für jede Anzahl von Klicks ist leicht zu lesen.

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS: die Schritte von Checkout.*

Eine Funktion beginnt mit einem **Event** und geht entlang ihrer Verbindungen weiter. Jeder Schritt hat eine Art (**kind**), ein Objekt (**object**) des Projekts und ein **detail**. Das Gebiet **Objects of the project** der Palette enthält Ihre Bildschirme, Plugs, Daten, Modelle und Agenten.

Eine **Condition** hat zwei Verbindungen namens „yes“ und „no“. Eine Schleife (**Loop**) wiederholt die folgenden Schritte. **Instruction** nimmt jeden Satz an. **WRITE WITH AI** bereitet die Anfrage für die angezeigte Funktion vor. Alle Schritte stehen in Anhang C.

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| Art | Wo | CREATE THE FILE |
| --- | --- | --- |
| SQLite | Datei des Projekts | Legt die Datenbank und ihre Tabellen an |
| JSON, CSV, XML | Datei des Projekts | Legt eine leere Datei mit den Feldern an |
| PostgreSQL, SQL Server, MySQL | Server | Nein: Claude Code schreibt die Verbindung |

Eine Tabelle ist eine Zeile: `Name: Field type, Field type`. Die Typen sind integer, real, text, boolean und date.

Im Text einer Tabelle können diese Wörter auf den Typ eines Feldes folgen: `key` (Schlüssel), `required` (Pflicht), `unique` (eindeutig), `default` mit einem Wert und `references` mit einer anderen Tabelle und ihrem Feld:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

Der Editor der Tabellen ist in der Mitte der Seite:

| Schaltfläche | Was sie tut |
| --- | --- |
| STRUCTURE | Die Tabellen und ihre Felder. |
| CONTENT | Die Zeilen der Datei: lesen, hinzufügen, ändern, löschen. |
| SQL | Die Befehle, die die Tabellen erstellen, und Ihre eigenen Befehle. |
| READ THE FILE | Übernimmt die Tabellen der Datei in den Entwurf. |
| UPDATE THE FILE | Passt die Datenbank an den Entwurf an. Ihre Zeilen bleiben, und vorher wird eine Kopie erstellt. |
| WIDE VIEW | Verbirgt oder zeigt die Bereiche neben dem Editor. |

Ein Projekt kann mehrere Datenbanken haben: Klicken Sie auf **NEW DATABASE**. Ein Feld kann auf eine Tabelle einer anderen Datenbank zeigen, und eine Zeile, die mit `index` beginnt, beschleunigt die Suche nach diesen Feldern:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

Innerhalb einer Datei sichert die Datenbank eine Verbindung selbst. Bei einer Verbindung zwischen zwei Datenbanken prüft das Programm. **VIEWER** zeichnet alle Datenbanken, ihre Tabellen, Indizes und Verbindungen. **CREATE ITS SCREENS** erstellt die Liste, das Formular und die Funktionen der Tabellen, die noch keine haben.

![VIEWER](../images/viewer.png)

*VIEWER: die Tabellen der Datenbanken und die Verbindungen zwischen ihnen.*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS: die fünf Schritte des Assistenten.*

| Szenario | Ergebnis | Braucht |
| --- | --- | --- |
| Text generation<br>Texterzeugung | Ein kleines Modell, das im Stil Ihrer Texte schreibt | Textdateien |
| Text classification<br>Textklassifikation | Ein Modell, das Texte in Kategorien einordnet | Eine CSV-Datei mit einem Text und einer Kategorie |
| Ollama model<br>Ollama-Modell | Der Client eines großen Modells, das auch Bilder lesen kann | Ollama, dort, wo das Programm läuft |
| Questions and answers (Fragen und Antworten) | Ein Modell, das die passendste Antwort in Ihrer Datei findet | Eine CSV-Datei mit einer Frage und einer Antwort |
| Number prediction (Vorhersage einer Zahl) | Ein Modell, das eine Zahl schätzt, etwa einen Preis | Eine CSV-Datei mit Wertespalten |
| Text groups (Textgruppen) | Ein Modell, das ähnliche Texte zusammenstellt | Texte ohne Etikett |
| Combined model (verbundenes Modell) | Ein Modell aus mehreren anderen | Mindestens ein Modell des Projekts |

| Größe eines Generators | Werte | Zeit |
| --- | --- | --- |
| Small (klein) | Etwa 100.000 | Schnell auszuprobieren |
| Medium (mittel) | Etwa 360.000 | 10 Minuten oder mehr |
| Large (groß) | Etwa 1,3 Millionen | Eine Stunde oder mehr |

Das Training läuft auf Ihrem Computer. Es zeigt den Fehler bei zurückgelegten Texten, und STOP behält das beste Ergebnis. Das Modell wird zu einer C#-Klasse ohne jedes Paket.

Ein Textgenerator ahmt nach: Er kennt keine Fakten und beantwortet keine Fragen. Wählen Sie dafür **Questions and answers**, ein Mikromodell oder ein großes Modell. MCPSoftMaker erstellt keine multimodalen Modelle: Es verwendet die von Ollama.

- **Micro models**: Eine Liste nennt 24 kleine Modelle von Microsoft, Google, Meta, IBM und anderen, die ein gewöhnlicher Computer mit Ollama ausführt. **OPEN ITS PAGE** und **OPEN IT IN OLLAMA** öffnen ihre Links. Eine Rolle und einige Beispiele machen daraus einen Spezialisten.
- **TRAIN AGAIN OR CHANGE**: Ein Modell lernt neue Daten und behält, was es weiß. Das Ergebnis vergleicht die beiden Versionen mit denselben Daten.
- **CARD**: Jedes Modell hat seine Etiketten, seine Versionen, seine gemessene Qualität und seine Anleitung.
- **PLUG IT IN A SCREEN** und **TOOL OF THE AGENTS**: Das Modell wird zu einem Plug mit eigenem Bildschirm oder zu einem Werkzeug, das die Agenten des Programms aufrufen.
- **Combined model**: Legen Sie die Modelle in eine Zeichenfläche und verbinden Sie ihre Kästen. Die Antwort des einen geht an das nächste, ein Wort an einer Verbindung wählt den Weg, und **VOTE** behält die häufigste Antwort. Das Ergebnis ist ein einziges Modell.

![MODELS](../images/combine.png)

*MODELS: mehrere Modelle, zu einem verbunden.*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS: ein rekursiver Agent und seine Grenzen.*

Ein Agent erhält eine Aufgabe, wählt seine Werkzeuge und arbeitet in mehreren Runden. Ein **rekursiver** Agent gibt außerdem Teile seiner Arbeit an andere Agenten. MCPSoftMaker schreibt seinen C#-Code und, wenn Sie möchten, seinen Bildschirm.

| Parameter | Zweck | Werte |
| --- | --- | --- |
| Model runs with, Model, Effort<br>Dienst des Modells, Modell, Aufwand | Claude, pro Verwendung abgerechnet, oder Ollama, auf Ihrem Computer |  |
| Instructions<br>Anweisungen | Was er tut, und wie | Text |
| Read, Write files<br>Dateien lesen, schreiben | Zugriff auf einen einzigen Arbeitsordner. Ein Mensch genehmigt jede geschriebene Datei |  |
| Its own tools<br>Seine eigenen Werkzeuge | Eines pro Zeile: `name(parameter:type): description`. "!" vor dem Doppelpunkt verlangt eine Freigabe. Claude Code schreibt ihren Code | string, int, number, bool |
| Levels<br>Ebenen | Tiefe der Rekursion | 1 bis 5 |
| Agents in all<br>Agenten insgesamt | Für einen rekursiven Agenten | 2 bis 100 |
| Turns<br>Runden | Für jeden Agenten | 1 bis 200 |
| Tokens for the whole task<br>Tokens für die ganze Aufgabe | Begrenzt die Kosten | 1.000 bis 100.000.000 |
| Tokens for one answer<br>Tokens für eine Antwort |  | 256 bis 32.000 |
| Minutes<br>Minuten |  | 1 bis 240 |
| Questions at the same time<br>Fragen zur gleichen Zeit |  | 1 bis 16 |

Der Agent hält bei der ersten erreichten Grenze an. Er läuft in einem Terminal, aus C# oder über den REST-Server, wo Werkzeuge mit Freigabe abgelehnt werden, weil niemand antworten kann.

Ein Claude-Agent braucht `ANTHROPIC_API_KEY`. Das Claude-Code-Abonnement wird nicht verwendet.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

Diese Werkzeuge helfen Claude Code, während es das Programm schreibt. Die Agenten des vorigen Kapitels arbeiten im Programm.

| Werkzeug | Zweck | Datei |
| --- | --- | --- |
| Skill | Eine Methode, der Claude folgt, wenn sie nützlich ist, oder mit /name | `.claude/skills` |
| Sub-Agent | Ein eigener Assistent mit eigenen Anweisungen und Werkzeugen | `.claude/agents` |
| Hook | Ein Befehl, der zu einem gewählten Zeitpunkt von selbst läuft | `.claude/settings.json` |
| MCP-Server | Neue Werkzeuge für Claude: ein neuer Server in C#, ein Programm oder ein entfernter Server | `.mcp.json` |

Ein Hook läuft ohne Rückfrage: Fügen Sie nur Befehle hinzu, die Sie verstehen. Schreiben Sie ein Geheimnis als `${NAME}`, damit es aus einer Umgebungsvariablen gelesen wird.

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| Schaltfläche | Was sie tut |
| --- | --- |
| GENERATE | Führt Claude Code im Ordner des Projekts aus, mit dem Entwurf und Ihrer Anfrage |
| STOP | Beendet es. Die schon geschriebenen Dateien bleiben erhalten |
| WHOLE DESIGN | Bereitet eine Anfrage für das ganze Programm vor |
| LEAVE FOR THE AGENT | Bewahrt die Anfrage für eine Sitzung auf, die sie mit `/softmaker work` übernimmt |
| Frühere Anfragen | Der Verlauf mit jedem Ergebnis |

Das Gespräch geht von einer Anfrage zur nächsten weiter. Claude Code darf die Dateien bearbeiten und nur diese Befehle ausführen:

| Sprache | Befehle |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`, `pip install`, `py_compile`; für Django `makemigrations`, `migrate` und `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker findet Claude Code im PATH, in seinem üblichen Ordner oder in der Erweiterung von Visual Studio Code oder Cursor. Setzen Sie `MCPSOFTMAKER_CLAUDE`, um ein anderes zu verwenden.

### Den Agenten wählen

Die Liste **Agent that writes the code** (Agent, der den Code schreibt) links auf jeder Seite wählt den Agenten. Sie können ihn jederzeit wechseln: Design und Code bleiben, und der nächste Agent arbeitet damit weiter.

Jeder Agent ist ein Programm seines Herstellers, mit eigenem Konto, Preis und eigenen Grenzen. Ist er nicht installiert, zeigt die Seite CODE AGENT, wie man ihn installiert:

| Agent | Hersteller | Installation |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: Siehe seine Website |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: Siehe seine Website |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | Siehe seine Website |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: Siehe seine Website |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: Siehe seine Website |

**Another agent** (Anderer Agent) startet Ihren eigenen Befehl: `{file}` wird durch die Datei der Anfrage ersetzt, `{prompt}` durch einen Satz, der auf sie verweist.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen und Kimi lassen sich auch als Webseiten nutzen. Sie können Ihren Ordner nicht lesen: MCPSoftMaker kopiert die Anfrage und das Design, Sie fügen beides in die Seite ein und legen dann die Dateien der Antwort in den Quellordner.

Manche Agenten können nur arbeiten, wenn sie jeden Befehl ohne Rückfrage ausführen dürfen. MCPSoftMaker startet sie erst, wenn Sie das Kästchen ankreuzen, das dies erlaubt. Tun Sie das nur in einem Projekt, das Sie mit Git wiederherstellen können.

Nur Claude Code wurde mit MCPSoftMaker ausprobiert. Die anderen Agenten werden so gestartet, wie es die Dokumentation ihrer Hersteller im Dezember 2026 angab, und können sich ändern.

Ein Agent, der MCP-Server akzeptiert, kann auch die Werkzeuge von MCPSoftMaker nutzen: Geben Sie ihm den Befehl `MCPSoftMaker --mcp` mit dem vollständigen Pfad des Programms.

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

## 12. RUN

![RUN](../images/run.png)

*RUN: die Ausgabe der Tests und FINALIZE.*

### Was geschieht, wenn Sie auf RUN klicken

1. Python: Die Umgebung `.venv` wird im Projekt angelegt und `requirements.txt` installiert. Node.js: `npm install` läuft. Beides wird nur wiederholt, wenn sich die Paketliste ändert.
2. Django: `migrate` wird angewendet.
3. Der Befehl des README startet. Seine Ausgabe erscheint Zeile für Zeile; die letzten 200.000 Zeichen werden behalten.
4. Wenn ein Webprogramm seine Adresse schreibt, erscheint **OPEN IN BROWSER**. Nur eine Adresse dieses Computers wird akzeptiert.
5. **STOP** beendet das Programm und alles, was es gestartet hat.

Die Befehle stehen in Anhang A. `<Name>.Api` kann genauso gestartet werden, wenn das Projekt einen REST-Server hat.

### Was FINALIZE tut

1. Es führt die Tests aus. Ein Fehler hält alles an.
2. Ein C#- oder Rust-Programm wird als Release in den Ordner `apps` der Daten (Kapitel 19) kompiliert, getrennt vom Projekt: Sie können den Code weiter ändern, während Sie die fertige Version benutzen. Die Dateien, die die vorherige Version in ihren Ordner geschrieben hat, werden in den neuen kopiert.
3. Ein Python-, Node.js-, Java- oder .NET-MAUI-Programm behält seine Befehle und startet aus seinem Projekt.
4. Die Version, die Notizen und das Datum werden festgehalten.

Wenn das Kompilieren fehlschlägt, bleibt die vorherige Version, wie sie war. .NET MAUI für Telefone, Expo und Android views können nicht finalisiert werden.

### Dasselbe Programm in einer anderen Sprache

Die erste Liste von **RUN** enthält alle Frameworks für dieselbe Art von Programm, das des Projekts zuerst. Wählen Sie für ein C#-Fenster zum Beispiel **Python - Tkinter** und klicken Sie auf **RUN**: Das Programm wird in `versions/<framework>` geschrieben, gebaut und gestartet. Entwurf und Daten sind dieselben, und das erste Programm wird nicht geändert.

![RUN](../images/run-language.png)

*RUN: derselbe Entwurf, bereit zum Start in Python.*

MCPSoftMaker schreibt das ganze Programm in C# und in Python, mit den Frameworks aus Kapitel 11. Für die anderen schreibt es die ersten Dateien, und **WRITE WITH AI** bereitet die Anfrage vor. **FINALIZE** gilt nur für die Sprache des Projekts.

### Das Programm weitergeben: PACKAGE

**PACKAGE**, rechts von **STOP**, erstellt Installationsprogramme. Sie haben dieselben Seiten wie das von MCPSoftMaker, in elf Sprachen: installieren, reparieren und deinstallieren.

![PACKAGE](../images/package.png)

*PACKAGE: die Systeme, die Texte des Installationsprogramms und die Signatur.*

1. Wählen Sie **WINDOWS**, **LINUX**, **MACOS** oder alle zugleich.
2. Prüfen Sie Name, Version, Herausgeber, den Hinweis zum Akzeptieren und das Symbol.
3. Wählen Sie eine Signatur, wenn Sie ein Zertifikat haben, und klicken Sie auf **CREATE**. Die Tests laufen nur, wenn Sie **Run the tests of the program first** ankreuzen. Weder bei der Installation noch beim Start des Programms erscheint ein Konsolenfenster.

| Programm | Systeme | Was der Benutzer braucht |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF und Windows Forms: nur Windows) | Nichts |
| Python | Windows, Linux, macOS | Python 3.10 oder neuer und Internet beim ersten Start für die Pakete |
| Rust | Das System Ihres Computers | Nichts |
| Andere Sprachen, Telefone | Keine | Wählen Sie C# oder Python in RUN: Der Entwurf ist derselbe |

Die Installationsprogramme und ihre `SHA256SUMS` liegen in `dist/installers` des Projekts oder im gewählten Ordner. Ihre Daten, Ihre `.env`-Dateien und die Tests kommen nicht hinein. Ein installiertes Programm behält seine Daten im Ordner seines Benutzers, und das Deinstallieren löscht sie nicht. Zum Erstellen ist das .NET SDK nötig, auch für ein Python-Programm.

**Signatur.** Unter Windows signiert ein Zertifikat des Computers (auch von einer Karte oder einem Onlinedienst wie SimplySign) oder eine PFX-Datei das Programm und sein Installationsprogramm, mit Zeitstempel. Das Passwort wird nie gespeichert. Für Linux schreibt GnuPG eine Signatur neben das Installationsprogramm. Für macOS entsteht die Signatur nur auf einem Mac.

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### Duplizieren und umbenennen

Eine Kopie hat ihren eigenen Ordner, ihren eigenen Git-Verlauf und keine GitHub-Adresse. Die Namen in ihrem Quellcode ändern sich nicht: MCPSoftMaker merkt sie sich, und seine Befehle verwenden sie weiter. Das Umbenennen funktioniert genauso und verschiebt den Ordner nicht.

### Exportieren

Eine `.softmaker`-Datei ist ein ZIP-Archiv:

| Inhalt | Zweck |
| --- | --- |
| `project.json` | Der Entwurf: Bildschirme, Plugs, Verbindungen, Funktionen, Daten, Modelle und Agenten. Die Objekte verweisen über ihren Namen aufeinander |
| `files/` | Die Quelldateien, außer Sie haben nur den Entwurf exportiert |

Diese Dateien werden ausgelassen:

- die von Git ignorierten: Kompilate, Pakete, lokale Datenbanken;
- `.env`-Dateien, außer `.env.example`; `secrets.json`; Schlüssel und Zertifikate (`.pfx`, `.p12`, `.key`, `.pem`, `.jks`, `.keystore`). MCPSoftMaker listet sie auf;
- symbolische Links, die eine Datei von anderswo hereinbringen könnten.

Ein Geheimnis in einer Quelldatei kann nicht erkannt werden: Prüfen Sie Ihren Code, bevor Sie ihn weitergeben.

### Importieren

Ein Paket kann von jedem kommen, deshalb wird alles geprüft, bevor etwas geschrieben wird:

- das Format, das Framework und jede Art von Bildschirm, Plug, Schritt und Daten;
- die Verbindungen zwischen den Objekten;
- der Pfad jeder Datei, der im Projekt und außerhalb von `.git` bleiben muss;
- die Anzahl der Dateien (50.000) und die Gesamtgröße (2 GB), beim Lesen gemessen.

Der Ordner muss neu oder leer sein. Ein gescheiterter Import hinterlässt nichts, weder in der Datenbank noch auf der Festplatte. Ein allein exportierter Entwurf erhält neuen Startcode. Ein trainiertes Modell gehört nicht zu einem allein exportierten Entwurf: Erstellen Sie es neu.

MCPSoftMaker startet ein importiertes Programm nicht von selbst. Es warnt Sie, wenn das Projekt Hooks oder MCP-Server enthält, die Claude Code starten würde.

### Ein außerhalb von MCPSoftMaker geschriebenes Programm importieren

1. Klicken Sie in **PROJECTS** auf **IMPORT A PROGRAM** und wählen Sie seinen Ordner.
2. MCPSoftMaker erkennt die Sprache und das Framework und sagt, ob das Programm kompatibel ist. Prüfen Sie das Framework und bestätigen Sie.
3. Das Programm wird in ein neues Projekt kopiert. Sein Code wird gelesen, nie ausgeführt, und der Entwurf wird gefüllt: die Bildschirme in **DESIGN**, die Verbindungen in **LINKS**, die Funktionen in **FUNCTIONS**, die Tabellen in **DATA** und die Modelle in **MODELS**.
4. Prüfen und ändern Sie den Entwurf. **WHOLE DESIGN** in **CODE AGENT** schickt ihn danach an den Agenten.

Ein nicht erkannter Teil bleibt im Code: Zeichnen Sie ihn in **DESIGN**, oder fragen Sie den Agenten.

### Entfernen

REMOVE löscht das Projekt aus der Datenbank, mit seinen Anfragen und seinem finalisierten Programm. Der Ordner des Projekts und GitHub werden nicht angetastet.

### DELETE

Löscht den Entwurf, den Ordner des Projekts und sein Repository auf GitHub endgültig, nach einer Bestätigung. Nichts kann sie zurückbringen. Um das Repository zu löschen, braucht Ihre GitHub-Anmeldung das Recht `delete_repo`; sonst öffnet sich die Seite des Repositorys.

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 Beispiele decken jedes Framework und diese Gebiete ab: erste Schritte, künstliche Intelligenz, Unternehmen, Finanzen, Spiele, Medien, mobile Anwendungen, Wissenschaft und Bildung, Sicherheit, Web-APIs und Websites. 30 sind vollständige Programme mit ihren Tests; 47 sind Entwürfe. Die vollständige Liste steht in `MCPSoftMaker/Examples/README.md`.

Ein Beispiel ist ein Ordner mit demselben Inhalt wie ein exportiertes Projekt. So fügen Sie Ihres hinzu:

1. Verwenden Sie **EXPORT DESIGN ONLY**, oder **EXPORT**, um den Code einzuschließen.
2. Entpacken Sie das Archiv in einen neuen Ordner von `MCPSoftMaker/Examples`.
3. Fügen Sie `category`, `description` und `guide` in `project.json` hinzu.
4. Installieren Sie MCPSoftMaker erneut.

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| Art des Programms | Wie es läuft |
| --- | --- |
| Mit einem Fenster | In seinem eigenen Fenster. Es bleibt offen, wenn MCPSoftMaker schließt |
| Website oder Web-API | In MCPSoftMaker, das seine Ausgabe zeigt und es beim Schließen beendet |

Ein C#-Webprogramm erhält einen freien Port, wenn sein üblicher belegt ist. Jeder Start wird gezählt. **NEW VERSION** öffnet RUN, wo FINALIZE die Version ersetzt. **REMOVE** löscht das kompilierte Programm und die Daten, die es in seinen eigenen Ordner geschrieben hat; das Projekt bleibt.

## 16. Der REST-API-Server

Ein kleines C#-Programm neben Ihrem, für jede Sprache und für Telefone.

| Anfrage | Antwort |
| --- | --- |
| `GET /api/status` | Der Server funktioniert |
| `GET /api/models` | Die Liste der Modelle |
| `POST /api/models/{name}/classify`, `/generate` oder `/chat` | Die Antwort eines Modells |
| `POST /api/agents/{name}/run` | Das Ergebnis eines Agenten |

Er hört auf `http://127.0.0.1:5080`, nur für diesen Computer. Mit der Variablen `API_KEY` muss jede Anfrage sie im Header `X-Api-Key` senden. Fügen Sie eine echte Anmeldung und HTTPS hinzu, bevor Sie ihn veröffentlichen.

## 17. Der MCP-Server

| Installation | Befehl |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| Werkzeug | Was sie tut |
| --- | --- |
| `open_interface` | Öffnet die grafische Oberfläche von MCPSoftMaker auf dem Computer des Benutzers. |
| `list_projects` | Listet die Projekte mit Ordner, Art und Anzahl wartender Anfragen auf. |
| `list_applications` | Listet die finalisierten Programme auf, die der Benutzer von der Seite APPLICATIONS startet. |
| `list_examples` | Listet die fertigen Beispiele auf, die import_project holen kann, mit Framework und Inhalt. |
| `import_project` | Legt ein Projekt aus einem Beispiel von list_examples oder aus einer von MCPSoftMaker exportierten .softmaker-Datei an. Überschreibt nie einen vorhandenen Ordner. Der Code einer Datei kann von jedem kommen: Lesen Sie ihn, bevor Sie ihn ausführen. |
| `inspect_external_project` | Untersucht einen Ordner mit Code, der außerhalb von MCPSoftMaker geschrieben wurde, und sagt, ob er importiert werden kann. Dieser Code wird nie ausgeführt. |
| `import_external_project` | Importiert dieses Programm in ein neues Projekt und füllt seinen Entwurf aus dem Code. |
| `export_project` | Schreibt ein Projekt in eine .softmaker-Datei, zum Aufbewahren oder Weitergeben. Von Git ignorierte Dateien und Dateien mit Geheimnissen werden ausgelassen. |
| `duplicate_project` | Kopiert ein Projekt mit Entwurf und Quellcode in einen neuen Ordner neben dem Original. |
| `list_options` | Listet die Sprachen, die Frameworks mit ihren Lizenzen, die Speicherarten, Steuerelemente und Funktionsschritte auf. |
| `get_design` | Gibt den vollständigen Entwurf eines Projekts zurück: Bildschirme, Steuerelemente, Verbindungen, Daten und Funktionen. |
| `create_project` | Legt ein Projekt auf der lokalen Festplatte an, mit seinen ersten Dateien und einem Git-Repository. Überschreibt nie einen vorhandenen Ordner. |
| `add_screen` | Fügt einem Entwurf ein Fenster, eine Webseite oder eine API-Ressource hinzu. |
| `add_control` | Platziert ein Steuerelement auf einem Bildschirm oder einen Endpunkt in einer API-Ressource (kind ist die HTTP-Methode und text die Route). Positionen sind in Pixeln ab der oberen linken Ecke. |
| `link_screens` | Verbindet zwei Bildschirme, wahlweise über das Steuerelement, das den zweiten öffnet. |
| `add_data_source` | Fügt einem Entwurf eine Datenbank oder eine Datei hinzu. Die Datei wird nicht angelegt. |
| `add_function` | Fügt eine Funktion aus Schritten hinzu, die nacheinander laufen. |
| `set_properties` | Setzt die Eigenschaften eines Bildschirms, eines Plugs, einer Verbindung, einer Funktion, eines Schritts oder einer Datenquelle. Ohne Werte listet es die möglichen Eigenschaften dieses Objekts auf. |
| `set_colors` | Gibt allen Bildschirmen oder einem davon ein Farbschema, auch ihren Schaltflächen. |
| `create_text_generator` | Trainiert ein kleines Sprachmodell mit den eigenen Texten des Benutzers auf diesem Computer und fügt es dem Projekt als portablen C#-Code hinzu. Dauert die angegebene Anzahl Minuten. Es ahmt einen Stil nach: Es kennt keine Fakten und beantwortet keine Fragen. |
| `create_text_classifier` | Trainiert aus einer CSV-Datei ein Modell, das Texte in Kategorien einordnet, und fügt es dem Projekt als portablen C#-Code hinzu. |
| `add_ollama_model` | Fügt den C#-Client eines vorhandenen großen Modells (LLM oder multimodal) hinzu, das von Ollama ausgeführt wird. Das Modell wird nicht heruntergeladen. |
| `train_model` | Trainiert aus einer CSV-Datei ein Modell für Fragen und Antworten, für die Vorhersage einer Zahl oder für Textgruppen. |
| `retrain_model` | Trainiert ein Modell des Projekts erneut mit neuen Daten und vergleicht die beiden Versionen. |
| `list_micro_models` | Nennt die Mikromodelle von Microsoft, Google, Meta, IBM und anderen mit Größe, Lizenz und Links. |
| `combine_models` | Macht aus mehreren Modellen des Projekts ein einziges. |
| `use_model` | Setzt ein Modell in einen fertigen Bildschirm oder unter die Werkzeuge der Agenten. |
| `ask_model` | Fragt ein Modell des Projekts, um es auszuprobieren. |
| `describe_model` | Liest oder ändert die Karte eines Modells: Etiketten, Versionen, Qualität und Verwendung. |
| `create_api_server` | Fügt dem Projekt einen REST-API-Server in C# hinzu, mit einer Route für jedes seiner KI-Modelle, oder aktualisiert diese Routen. |
| `quick_create` | Erstellt auf einmal die Tabellen, die Bildschirme oder Routen, die Verbindungen und die Funktionen eines Programms aus dem, was es verwaltet. |
| `write_program` | Schreibt den Quellcode eines C#- oder Python-Programms aus seinem Entwurf, ohne jedes Modell, und gibt zurück, was noch zu ergänzen ist. |
| `add_ready_screens` | Zeichnet fertige Bildschirme mit ihren Funktionen, die danach geändert werden können: Wissenschaft, Verwaltung, Finanzen, Video- und Audiobearbeitung, Videospiel. |
| `create_agent` | Fügt dem Programm des Benutzers einen KI-Agenten als C#-Code hinzu: einen einfachen oder einen rekursiven, der anderen Agenten Arbeit gibt. Derselbe Name ändert seine Parameter. |
| `add_skill` | Fügt einem Projekt einen Claude-Code-Skill in .claude/skills hinzu. Ersetzt nie einen vorhandenen. |
| `add_subagent` | Fügt einem Projekt einen Claude-Code-Sub-Agenten in .claude/agents hinzu. Ersetzt nie einen vorhandenen. |
| `add_hook` | Fügt .claude/settings.json einen Hook hinzu: eine Aktion, die Claude Code bei einem Ereignis von selbst ausführt. Nur verwenden, wenn der Benutzer darum gebeten hat. |
| `add_mcp_server` | Deklariert einen MCP-Server in .mcp.json: einen neuen, für das Projekt geschriebenen C#-Server (serverTools angeben), ein vorhandenes Programm (command angeben) oder einen entfernten Server (url angeben). |
| `get_next_request` | Nimmt die älteste Anfrage, die der Benutzer in der Oberfläche für Claude Code hinterlassen hat. Erledigen Sie die Arbeit im Projektordner und rufen Sie dann complete_request auf. |
| `complete_request` | Hält das Ergebnis einer mit get_next_request übernommenen Anfrage fest. |

Im Repository GBNEWS öffnet `/softmaker` das Fenster, und `/softmaker work` erledigt die wartenden Anfragen.

## 18. Git und GitHub

SYNCHRONIZE hält die Änderungen fest, holt die von GitHub und sendet dann Ihre. Ein Konflikt wird nie erzwungen: Der Abgleich wird abgebrochen, und der Konflikt muss in einem Editor gelöst werden. MCPSoftMaker verwendet die Git-Anmeldung Ihres Computers und sieht Ihr Passwort nie.

## 19. Daten und Sicherheit

| Element | Ort |
| --- | --- |
| Datenordner unter Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Datenordner unter Linux und anderen Unix | `~/.local/share/MCPSoftMaker` |
| Datenordner unter macOS | `~/Library/Application Support/MCPSoftMaker` |
| Datenbank | `softmaker.db` im Datenordner oder die in `MCPSOFTMAKER_DB` genannte Datei |
| Finalisierte C#- und Rust-Programme | `apps`, neben der Datenbank |
| Sprache der Oberfläche | `language.txt`, neben der Datenbank |
| Ansicht der Oberfläche | `view.txt`, neben der Datenbank |
| Installiertes Programm und Beispiele | `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo` unter Windows, `~/.local/opt/mcpsoftmaker-demo` unter Linux, `~/Applications/MCPSoftMaker Demo.app` unter macOS |
| Entwurf, den Claude Code liest | `.softmaker/DESIGN.md`, in jedem Projekt |
| Parameter der Agenten | `.softmaker/agents`, im Projekt |
| Werkzeuge von Claude Code | `.claude` und `.mcp.json`, im Projekt |

| Tabelle | Inhalt |
| --- | --- |
| SoftProject | Die Projekte mit Ordner, Framework und Optionen |
| SoftApp | Die finalisierten Versionen, ihre Notizen und ihre Starts |
| Screen, ScreenControl, ScreenLink | Die Bildschirme, ihre Plugs und die Verbindungen |
| SoftFunction, FunctionNode, NodeLink | Die Funktionen, ihre Schritte und die Verbindungen |
| DataSource, AiModel | Die Daten, die Modelle und die Agenten |
| ClaudeRequest | Die Anfragen und ihre Ergebnisse |

- In der Datenbank ist nichts verschlüsselt: Schreiben Sie nie ein Passwort in einen Entwurf oder eine Anfrage. Um die Daten eines fertigen Programms zu schützen, geben Sie dem Projekt die Sicherheitsbibliothek und verschlüsseln Sie die Daten selbst.
- Programme werden ohne Shell gestartet, daher wird ein Name nie als Befehl gelesen.
- Die Datenbank einer früheren Version wird beim ersten Start aktualisiert.
- MCPSoftMaker sendet nichts von selbst. Claude Code, GitHub und die Paketverwaltungen nutzen das Internet, wenn Sie sie anfordern.

### Sicherheit, Verschlüsselung und Kommunikation

Ein Projekt kann eine hauseigene Sicherheitsbibliothek erhalten, **ohne externes Paket**, geschrieben für C# und für Rust. Sie wird als `<Name>.Security` in das Projekt kopiert (ein Rust-Modul `security`), und die Paletten DESIGN und FUNCTIONS erhalten Sicherheitsschritte (verschlüsseln, entschlüsseln, hashen, signieren, eine Signatur prüfen, einen Schlüssel austauschen, einen Schlüssel aus einem Passwort ableiten sowie der TCP-Server, verbinden, senden und empfangen).

| Teil | Inhalt |
| --- | --- |
| Chiffren | AES-256-GCM und ChaCha20-Poly1305 (authentifiziert), PBKDF2-Passwörter, SHA-2, HMAC; in C# außerdem RSA-OAEP, ECDH und ECDSA |
| Post-Quanten | ML-KEM-768 (FIPS 203), von Grund auf auf einem hauseigenen Keccak geschrieben, mit einer Hülle, die es mit einer schnellen Chiffre verbindet. Die C#- und die Rust-Fassung stimmen Byte für Byte überein |
| Kommunikation | Ein TCP-Client und -Server über IPv4 und IPv6 zugleich, mit einem optionalen sicheren Modus: TLS in C#, ein mit ML-KEM verschlüsselter Kanal in Rust |

Die gängigen Chiffren in C# nutzen die in die Plattform eingebaute Kryptografie, die geprüft ist; das postquantensichere ML-KEM und die Hashes sind hauseigen, damit ein Programm von nichts Äußerem abhängt. Die hauseigene Kryptografie wird für dieses Produkt bereitgestellt; prüfen Sie sie vor einem sicherheitskritischen Einsatz.

Ein C#-Projekt kann beim Finalisieren auch **verschleiert und geschützt** werden. Die Verschleierung verbirgt die Klartext-Zeichenketten des Programms, auf einer Kopie, damit Ihre eigene Quelle nie verändert wird. Der Manipulationsschutz erstellt eine gehärtete Release-Fassung ohne Symbole, lässt das Programm die Ausführung unter einem Debugger verweigern und versiegelt es mit seinem eigenen Hash. Ein verwaltetes Programm kann kein echtes Geheimnis bewahren; das stoppt also gelegentliche Manipulation und gewöhnliches Debugging, nicht einen geduldigen Reverse-Engineer.

### E-Mail

Die FUNCTIONS-Palette hat eine Gruppe **Email**, damit ein Programm E-Mail als Client, als Server oder als beides nutzen kann. Ein Client öffnet ein Postfach und sendet mit SMTP, liest mit IMAP oder POP3, verfasst eine Nachricht mit ihren Anhängen und stellt sie zu. Ein Server lauscht auf Nachrichten über SMTP auf IPv4 und IPv6 und nimmt sie einzeln entgegen. Für die Verarbeitung wird eine empfangene Nachricht in ihre Teile zerlegt und die eingehende Post nach Regeln für Absender, Betreff oder Inhalt gefiltert. Claude Code schreibt dies mit der Mail-Bibliothek des Projekts, etwa MailKit für C#; es wird nichts gesendet, solange das Programm nicht läuft, und der Entwurf speichert nur die Absicht und die Namen, niemals ein Konto oder ein Passwort.

### Geräte: USB, serielle Schnittstelle und MQTT

Die **IoT**-Plugs verbinden ein Programm mit einer Platine oder einem Instrument: Arduino, ESP32, GPS-Empfänger, Waage. **SerialConnection** wählt den Anschluss und seine Geschwindigkeit, **SerialMonitor** zeigt die eintreffenden Zeilen: Jede kann eine Funktion starten. **SensorGauge** zeigt einen Wert, **DeviceSwitch** sendet einen Befehl und **DeviceTable** listet die Objekte auf.

- **Read sensor value** nimmt eine Zahl nach ihrem Namen: `temp` in der Zeile `temp=21.5;hum=48`.
- Der Anschluss **Simulator** ist ein Gerät, das es nicht gibt. Er sendet Temperatur, Feuchtigkeit, Licht und eine GPS-Position, damit Sie das Programm ohne Hardware ausprobieren.
- **Send over MQTT** und **Read from MQTT** sprechen über einen Server mit vernetzten Objekten: `mqtt://` oder, verschlüsselt, `mqtts://`. Das Passwort bleibt in einer Umgebungsvariablen.
- Ein Telefon gibt seinen Apps keine serielle Schnittstelle: Verwenden Sie dort MQTT. MCPSoftMaker schreibt diese Teile in C# und Python; in einer anderen Sprache schreibt sie der Agent.

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### Karten und GPS-Positionen

**MapView** zeigt die Punkte einer Tabelle auf einer Karte, die der Benutzer verschiebt und vergrößert. Geben Sie ihr die Felder für Breite, Länge und Name. **GpsInput** prüft eine eingegebene Position, **Read GPS position** liest einen Empfänger, **Distance between points** gibt die Kilometer an und **Show on map** markiert einen Ort.

- Der Hintergrund kommt von OpenStreetMap und braucht das Internet. **Address of another background** nimmt die Adresse eines anderen Kartenservers, mit `{z}`, `{x}` und `{y}`. Mit **None** werden nur die Punkte gezeichnet.
- Lassen Sie „© OpenStreetMap contributors“ auf der Karte stehen und lesen Sie die Nutzungsbedingungen des Servers, bevor Sie Ihr Programm vielen Menschen geben.

## 20. Aufbau des Quellcodes

| Ordner | Inhalt |
| --- | --- |
| `src/MCPSoftMaker.Core` | Die Datenbank, der Entwurf, das Schreiben der Projekte, die Pakete, RUN, die Anwendungen, Modelle, Agenten, Git und Claude Code |
| `src/MCPSoftMaker` | Das Fenster (Avalonia) und der MCP-Server |
| `src/MCPSoftMaker/Languages` | Die Übersetzungen der Oberfläche: eine Datei je Sprache, in der der englische Text der Schlüssel ist |
| `Examples` | Die Beispiele |
| `tests/MCPSoftMaker.Tests` | Die Tests |
| `Documents` | Die Dokumente in elf Sprachen, ihre Bilder und `build.py`, das die PDF-Dateien schreibt |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Nur für die schnellen Tests fügen Sie `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"` hinzu.

## 21. Grenzen

- Der Entwurf wird beim Import eines Programms aus dem Code gelesen. Spätere Änderungen im Code erscheinen nicht in der Oberfläche.
- Ein GitHub-Repository muss zuerst auf GitHub angelegt werden.
- Die Programme, die MCPSoftMaker selbst schreibt, wurden mit den in Kapitel 11 genannten C#-Frameworks gebaut und ausprobiert. Die mobile Version wurde nur auf einem Computer ausprobiert.
- MCPSoftMaker wird unter Windows, Linux (Ubuntu) und macOS von GitHub Actions kompiliert, installiert und getestet. Unter macOS laufen alle Tests außer dem, der prüft, ob das Layout in allen Sprachen gleich ist, da dieser von der Textmessung des Systems abhängt. Unter Linux und macOS hat noch niemand sein Fenster von Hand benutzt. Ein anderes Unix-System wie FreeBSD braucht eine eigene Version von .NET 11 und wurde nicht ausprobiert.
- Unter Linux und macOS beendet **STOP** ein finalisiertes Programm mit Fenster sofort, ohne nach dem Speichern zu fragen.
- Die 30 vollständigen Beispiele wurden kompiliert, und ihre Tests bestehen. Die 47 Entwürfe wurden importiert; die Programme, die Claude Code daraus schreibt, wurden nicht getestet.
- RUN und FINALIZE wurden mit C#-, Python- und Rust-Projekten getestet. Die Befehle für Node.js und Java sind die ihres README, wurden aber aus RUN nicht ausprobiert.
- Das Kivy-Fenster und das Android-Java-Projekt wurden nicht ausgeführt. Auf einem Telefon wurde keine Anwendung installiert. .NET MAUI für Computer wurde unter Windows gestartet, nicht auf einem Mac.
- Die Dockerfiles und die GitHub-Actions-Workflows wurden nicht ausgeführt.
- Die Agenten wurden mit simulierten Claude- und Ollama-Servern getestet.
- Maßgeblich sind die englische Oberfläche und die englischen Dokumente: Die Übersetzungen wurden von Claude geschrieben und nicht von Muttersprachlern geprüft.
- Die Python-Programme, die MCPSoftMaker schreibt, wurden unter Windows mit Python 3.13 ausprobiert.
- Die serielle Schnittstelle wurde mit einem simulierten Gerät erprobt, MQTT mit einem Testserver: Es wurde keine echte Platine und kein GPS-Empfänger angeschlossen.
- Die Installationsprogramme von PACKAGE wurden unter Windows für die drei Systeme erstellt. Die für Windows wurden ausprobiert: installieren und deinstallieren. Die für Linux und macOS wurden nicht gestartet, die für Rust-Programme wurden nicht erstellt, und die Signatur von Apple wurde nicht ausprobiert.
- Nur Claude Code wurde mit MCPSoftMaker ausprobiert. Die anderen Agenten werden so gestartet, wie es die Dokumentation ihrer Hersteller im Dezember 2026 angab, und können sich ändern.
- Prüfen und testen Sie den erzeugten Code immer, bevor Sie ihn veröffentlichen.

## Anhang A. Die Frameworks und ihre Befehle

| Id | Framework | Sprache | Art | Lizenz | Befehl |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C# | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | .NET MAUI: Windows and Mac | C# | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C# | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C# | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C# | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C# | Web-API | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C# | Web-API | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | Web-API | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | Web-API | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | Web-API | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum mit Askama-Seiten | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | Web-API | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus: Android, iPhone und Computer | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` ist der Name des Projekts. Die Pakete eines Python- oder Node.js-Projekts werden zuerst installiert: RUN macht das von selbst.

## Anhang B. Plugs

### Eines Bildschirms oder einer Seite

| Feld | Plugs |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (Titel einer Seite oder eines Teils davon), **Badge** (Kurzes Wort, das einen Zustand zeigt), **Avatar** (Kleines Bild einer Person oder Firma), **Note** (Rat oder Erklärung, nur zum Lesen) |
| Action | **Button**, **FileDialog**, **AddButton** (Startet die Funktion, die etwas hinzufügt), **SaveButton** (Startet die Funktion, die das Formular speichert), **DeleteButton** (Startet die Funktion, die die gewählte Zeile entfernt), **SearchButton** (Startet die Funktion, die Zeilen findet), **RefreshButton** (Liest die Daten erneut), **PrintButton** (Startet die Funktion, die druckt), **ExportButton** (Startet die Funktion, die eine Datei schreibt) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (Kurze Tabelle mit den Summen), **RecentList** (Die letzten Zeilen einer Tabelle), **FavoriteList** (Die Zeilen, die der Benutzer behalten will) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (Rahmen um Zusammengehöriges), **GroupBox** (Felder zum selben Thema, mit Titel), **Sidebar** (Bereich an der Seite des Bildschirms), **Header** (Bereich oben auf dem Bildschirm), **Toolbar** (Bereich für die meistgenutzten Schaltflächen), **DetailPane** (Bereich, der die gewählte Zeile zeigt) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (Schaltet einen Dienst des Programms ein oder aus), **ConnectionState** (Sagt, ob der Dienst antwortet), **ServerAddress** (Adresse des Dienstes, vom Benutzer eingegeben), **SyncButton** (Fragt den Dienst nach den neuesten Daten), **ServiceLog** (Was der Dienst geantwortet hat), **ServiceTable** (Dienste des Programms, aus einer Tabelle) |
| AI | **AiModel**, **AiChat**, **PromptBox** (Frage oder Auftrag an die KI), **AnswerBox** (Antwort der KI), **AskButton** (Sendet die Frage an die KI), **ModelPicker** (Modell, das antwortet), **AnswerHistory** (Frühere Fragen und Antworten), **CreativitySlider** (Wie frei die Antworten sein dürfen) |
| Finance | **PortfolioTable** (Positionen mit Kosten, Wert und Gewinn), **BudgetTable** (Budget für jeden Monat mit der Abweichung), **LedgerTable** (Buchungen: Soll ist immer gleich Haben), **LoanCalculator** (Raten eines Kredits und sein Tilgungsplan), **CurrencyConverter** (Betrag, umgerechnet zum Kurs eines gegebenen Datums), **AmountInput** (Geldbetrag, beim Tippen geprüft), **TransactionTable** (Eingegangene und ausgegangene Zahlungen), **ExpenseTable** (Ausgaben mit Datum und Art) |
| Science | **FunctionPlot** (Kurven einer oder mehrerer Funktionen, mit Zoom und dem Wert unter dem Zeiger), **ScatterPlot** (Messpunkte mit Fehlerbalken und angepasster Kurve), **Histogram** (Verteilung einer Reihe mit der Anzahl der Klassen), **Heatmap** (Wertetabelle als Farben, mit einer Skala), **SurfacePlot** (Dreidimensionale Fläche, die sich mit dem Zeiger dreht), **SpectrumPlot** (Amplitude für jede Frequenz eines Signals), **FormulaEditor** (Vom Benutzer geschriebene Formel, beim Tippen geprüft. Sie wird analysiert, nie als Code ausgeführt), **MatrixGrid** (Matrix, die der Benutzer ausfüllt), **UnitConverter** (Wert mit seiner Einheit, genau umgerechnet), **StatisticsPanel** (Zusammenfassung einer Reihe: Anzahl, Mittelwert, Median, Abweichung, Quartile), **SimulationView** (Zeichnung eines Modells, das sich mit der Zeit ändert: Start, Pause, Schritt und Geschwindigkeit), **SensorInput** (Von einem Instrument gelesene Messwerte mit Zeit und Einheit), **MoleculeViewer** (Dreidimensionales Molekül, aus einer MOL- oder PDB-Datei gelesen) |
| Administration | **LoginForm** (Name und Passwort, mit den Fehlern und der laufenden Anmeldung), **UserTable** (Benutzer des Programms: suchen, hinzufügen, deaktivieren), **RoleMatrix** (Berechtigungen jeder Rolle), **AuditLog** (Wer was wann getan hat. Es wird nur gelesen, nie geändert), **CalendarView** (Kalender mit Ereignissen: Tag, Woche oder Monat), **ApprovalList** (Anfragen zum Genehmigen oder Ablehnen, mit einem Kommentar), **DocumentList** (Dokumente mit ihren Versionen und Suche), **InvoiceEditor** (Rechnung oder Angebot: Zeilen, Steuern und Summe), **EmployeeTable** (Mitarbeitende und ihre Akten), **StockTable** (Lagerbestand mit einer Warnung unter dem Minimum), **SignatureBox** (Mit dem Zeiger oder dem Finger gezeichnete Unterschrift), **KpiTile** (Eine wichtige Zahl mit ihrer Veränderung), **PrintPreview** (Seiten, wie sie gedruckt oder als PDF gespeichert werden), **SettingsForm** (Einstellungen des Programms, vor dem Speichern geprüft) |
| Video and audio | **VideoPlayer** (Video mit Wiedergabe, Pause, Einzelbild und Zeit), **Timeline** (Video- und Audiospuren: Clips verschieben, schneiden und kürzen, mit dem Abspielkopf), **MediaBin** (Importierte Dateien mit Vorschaubild und Dauer, zum Ziehen auf die Timeline), **WaveformView** (Form eines Tons, um einen Teil davon zu wählen), **AudioMixer** (Pegel, Balance, Stumm und Solo für jede Spur), **Equalizer** (Pegel jedes Frequenzbands), **LevelMeter** (Pegel des Tons, mit einem Zeichen, wenn er zu laut ist), **EffectsPanel** (Effekte für den gewählten Clip und ihre Einstellungen), **TransitionsPanel** (Übergänge zwischen zwei Clips), **ColorPanel** (Farben des Bildes, mit einer Vorher-Nachher-Ansicht), **SubtitleEditor** (Untertitel, als SRT oder VTT gelesen und gespeichert), **RecorderPanel** (Nimmt eine Quelle auf, die der Benutzer gewählt hat und sieht), **ExportPanel** (Schreibt das Ergebnis, mit Fortschritt und einer Möglichkeit zum Anhalten) |
| Games | **GameCanvas** (Bereich, in dem das Spiel gezeichnet wird, mit festem Zeitschritt), **SpriteView** (Bild, das sich bewegt, mit seinen Animationen und Grenzen), **TileMap** (Karte aus Kacheln, mit denen, die den Spieler aufhalten), **Hud** (Über das Spiel gezeichnete Informationen), **HealthBar** (Gesundheit oder Energie einer Figur), **Inventory** (Gegenstände des Spielers: benutzen, verschieben, ablegen), **Minimap** (Kleine Karte mit dem Ort des Spielers), **DialogueBox** (Rede einer Figur und die Antworten des Spielers), **VirtualJoystick** (Joystick auf einem Touchscreen), **GameMenu** (Erstes Menü und Pausenmenü), **LevelSelector** (Level, mit denen, die noch gesperrt sind), **ScoreBoard** (Beste Punktzahlen) |
| Mathematics | **NumberInput** (Zahl, die beim Tippen geprüft wird), **ResultBox** (Ergebnis einer Rechnung, nur zum Lesen), **EquationEditor** (Gleichung, die wie in einem Buch gezeigt wird), **GeometryCanvas** (Punkte, Geraden, Kreise und Winkel zum Verschieben), **VectorGrid** (Vektoren zum Ausfüllen), **GraphCanvas** (Graph aus Punkten und Linien, mit dem kürzesten Weg), **PercentInput** (Prozentwert, beim Tippen geprüft), **NumberSeries** (Zahlen einer Reihe, eine pro Zeile) |
| Physics | **QuantityInput** (Physikalische Größe: eine Zahl mit ihrer Einheit im Hinweis), **CircuitEditor** (Stromkreis: Bauteile, Leitungen, Spannung und Strom), **OscilloscopeView** (Signal über der Zeit, mit Periode und Amplitude), **TrajectoryView** (Weg eines bewegten Körpers, mit Geschwindigkeit und Kräften), **OpticsBench** (Lichtstrahlen durch Linsen und Spiegel), **InstrumentDial** (Anzeige eines Messgeräts, mit Grenzen und Warnung), **MeasurementTable** (Messwerte mit ihrer Zeit), **QuantitySlider** (Größe, mit der Maus zwischen zwei Grenzen änderbar) |
| Biology | **SequenceEditor** (DNA-, RNA- oder Proteinsequenz, getippt oder eingefügt), **SequenceAlignment** (Ausgerichtete Sequenzen, Unterschiede in Farbe), **SpeciesTree** (Stammbaum von Arten oder Sequenzen), **MicroscopeView** (Mikroskopbild mit Maßstab, um Zellen zu messen und zu zählen), **PlateGrid** (Platte mit Vertiefungen, mit Probe und Wert von jeder), **PopulationPlot** (Wachstum einer oder mehrerer Populationen über der Zeit), **SampleTable** (Proben mit Datum und Herkunft), **SpeciesPicker** (Art, aus einer Tabelle gewählt) |
| Communication | **ConversationList** (Unterhaltungen, die letzte zuerst), **MessageList** (Nachrichten einer Unterhaltung in zeitlicher Folge), **MessageBox** (Nachricht über mehrere Zeilen), **ContactPicker** (Person, die aus den Kontakten gewählt wird), **CallPanel** (Sprach- oder Videoanruf mit seiner Dauer), **PresenceLight** (Zeigt, wer online, beschäftigt oder abwesend ist), **SubjectBox** (Betreff der Nachricht), **AttachmentList** (Dateien, die zur Nachricht gehören) |
| IoT | **SensorGauge** (Wert eines Sensors zwischen Minimum und Maximum), **DeviceSwitch** (Schaltet eine Lampe, einen Motor oder ein Relais des Geräts ein oder aus), **DeviceTable** (Verbundene Objekte aus einer Tabelle), **SerialConnection** (Wählt den seriellen oder USB-Anschluss eines Geräts und verbindet es: Arduino, ESP32, GPS-Empfänger, Messgerät), **SerialMonitor** (Zeilen, die das Gerät sendet. Jede kann eine Funktion starten), **DevicePicker** (Gerät, aus den bekannten gewählt), **CommandBox** (Befehl für das Gerät), **ThresholdSlider** (Grenze, ab der ein Alarm beginnt), **BatteryLevel** (Restladung des Geräts), **AlarmLight** (Sagt, ob eine Grenze überschritten ist) |
| Maps | **MapView** (Karte mit den GPS-Punkten einer Tabelle. Der Benutzer verschiebt und vergrößert sie, wählt einen Punkt oder markiert einen Ort), **GpsInput** (Vom Benutzer eingegebene GPS-Position: Breite und Länge, geprüft), **PlacePicker** (Ort, aus den gespeicherten gewählt), **PlaceList** (Gespeicherte Orte, aus einer Tabelle), **RouteTable** (Etappen einer Reise mit Entfernung), **AddressInput** (Postadresse, vom Benutzer eingegeben), **DistanceBox** (Entfernung in Kilometern), **RadiusSlider** (Wie weit um einen Ort gesucht wird) |

### Einer mobilen Anwendung, zusätzlich

| Feld | Plugs |
| --- | --- |
| Mobile | **AppBar** (Leiste oben: zurück, Titel und Aktionen), **BottomTabs** (Hauptbildschirme, unten), **Drawer** (Menü, das von der Seite hereingleitet), **FloatingButton** (Hauptaktion des Bildschirms), **SwipeList** (Liste, die man zum Aktualisieren herunterzieht, mit Aktionen beim Wischen eines Eintrags), **CameraView** (Kamera. Die Berechtigung wird bei der ersten Verwendung erfragt), **BarcodeScanner** (Liest einen QR-Code oder einen Strichcode), **MotionSensor** (Bewegung und Richtung des Telefons), **Notification** (Benachrichtigung, auch wenn die Anwendung geschlossen ist), **BiometricLogin** (Anmeldung mit dem Finger oder dem Gesicht, über das System), **ShareButton** (Sendet einen Text oder eine Datei an eine andere Anwendung) |

### Einer Web-API

| Feld | Plugs |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## Anhang C. Schritte einer Funktion

| Feld | Schritt | Was sie tut |
| --- | --- | --- |
| General | Event | Startet die Funktion: ein Ereignis eines Steuerelements, eine Anfrage, der Start des Programms |
| General | Read value | Liest ein Steuerelement oder einen Anfrageparameter |
| General | Set value | Ändert ein Steuerelement oder die Antwort |
| General | Open screen | Zeigt einen Bildschirm oder eine Seite |
| General | Close screen | Schließt einen Bildschirm |
| General | Read data | Liest eine Datenbank oder eine Datei |
| General | Write data | Fügt Daten hinzu oder ändert sie |
| General | Delete data | Entfernt Daten |
| General | Condition | Wählt einen Weg: Nennen Sie die Verbindungen yes und no |
| General | Loop | Wiederholt die nächsten Schritte |
| General | Calculate | Berechnet ein Ergebnis |
| General | Call API | Ruft einen Webdienst auf |
| General | Ask model | Sendet einen Text an ein KI-Modell des Projekts |
| General | Run agent | Gibt einem KI-Agenten des Projekts eine Aufgabe |
| Science | Statistics | Mittelwert, Abweichung, Korrelation, Test |
| Science | Solve equation | Findet die Werte, die eine Gleichung oder ein System lösen |
| Science | Fit curve | Findet die Kurve, die den Messpunkten am nächsten liegt |
| Science | Transform signal | Filter, Spektrum, Glättung |
| Science | Simulate | Berechnet den nächsten Zustand eines Modells |
| Science | Convert units | Ändert die Einheit eines Werts |
| Science | Read measurements | Liest ein Instrument oder eine Datei mit Messwerten |
| Science | Compute average | Mittelwert von Werten: (First + Second) / 2 |
| Administration | Check permission | Hält an, wenn der Benutzer nicht das Recht hat |
| Administration | Approve or refuse | Hält die Entscheidung fest und wer sie getroffen hat |
| Administration | Write audit log | Hält fest, wer was wann getan hat |
| Administration | Create PDF | Schreibt ein Dokument zum Drucken oder Senden |
| Administration | Send email | Sendet eine Nachricht, nachdem der Benutzer sie bestätigt hat |
| Administration | Schedule task | Führt die nächsten Schritte später oder regelmäßig aus |
| Administration | Back up data | Kopiert die Daten und prüft die Kopie |
| Administration | Create task | Fügt einer Tabelle eine Aufgabe mit Datum hinzu |
| Finance | Calculate loan | Raten und Tilgungsplan eines Kredits |
| Finance | Convert currency | Verwendet den Kurs eines gegebenen Datums |
| Finance | Value portfolio | Wert, Gewinn und Risiko der Positionen |
| Finance | Post entry | Hält eine Buchung fest: Soll gleich Haben |
| Finance | Compute tax | Steuer auf einen Betrag: Amount * Rate / 100 |
| Finance | Compute discount | Preis nach einem Rabatt: Price * (1 - Discount / 100) |
| Finance | Record payment | Fügt einer Tabelle eine Zahlung hinzu |
| Finance | Find invoices | Findet Rechnungen, die eine Bedingung erfüllen |
| Video and audio | Import media | Liest ein Video, einen Ton oder ein Bild und seine Eigenschaften |
| Video and audio | Cut clip | Behält einen Teil eines Clips, ohne die Originaldatei zu ändern |
| Video and audio | Join clips | Setzt Clips hintereinander, mit einem Übergang |
| Video and audio | Apply effect | Ändert das Bild oder den Ton eines Clips |
| Video and audio | Mix audio | Mischt Töne mit ihren Pegeln |
| Video and audio | Add subtitles | Fügt Texte mit ihren Zeiten hinzu |
| Video and audio | Export media | Schreibt die fertige Datei, mit Fortschritt |
| Video and audio | Add to playlist | Fügt der Tabelle der Wiedergabeliste eine Datei hinzu |
| Games | Game loop | Wiederholt die nächsten Schritte bei jedem Zeitschritt |
| Games | Read player input | Tastatur, Maus, Gamepad oder Berührung |
| Games | Move object | Ändert einen Ort anhand einer Geschwindigkeit |
| Games | Detect collision | Sagt, welche Objekte sich berühren |
| Games | Create object | Fügt einen Gegner, einen Schuss oder einen Gegenstand hinzu |
| Games | Change score | Punkte, Leben, Level |
| Games | Play sound | Musik oder Effekt |
| Games | Save game | Speichert den Fortschritt des Spielers |
| Mobile | Take picture | Kamera oder Galerie des Telefons |
| Mobile | Read position | Ort des Telefons, wenn der Benutzer es erlaubt |
| Mobile | Send notification | Nachricht auf dem Telefon, jetzt oder später |
| Mobile | Vibrate | Kurzes Signal in der Hand |
| Mobile | Share | Gibt einen Text oder eine Datei an eine andere Anwendung |
| Mobile | Load from server | Liest die neuesten Daten eines Webdienstes |
| Mobile | Save on the phone | Behält die Werte, auch ohne Netz |
| Mobile | Show alert | Informiert den Benutzer über dem Bildschirm |
| Security | Encrypt data | Verschlüsselt einen Text oder Bytes, mit einer klassischen oder einer postquantensicheren Chiffre |
| Security | Decrypt data | Liest Daten zurück, die verschlüsselt wurden |
| Security | Hash data | Berechnet einen Fingerabdruck der Daten mit SHA-2 |
| Security | Sign data | Signiert die Daten mit einem privaten Schlüssel |
| Security | Check signature | Prüft eine Signatur gegen einen öffentlichen Schlüssel |
| Security | Exchange key | Einigt sich mit der Gegenseite auf einen gemeinsamen Schlüssel |
| Security | Key from password | Leitet einen Schlüssel aus einem Passwort mit PBKDF2 ab |
| Security | Start TCP server | Lauscht auf Verbindungen über IPv4 und IPv6, mit einem optionalen sicheren Modus |
| Security | Connect over TCP | Öffnet eine Verbindung zu einem Server, mit einem optionalen sicheren Modus |
| Security | Send over TCP | Sendet eine Nachricht über eine Verbindung |
| Security | Receive over TCP | Liest die nächste Nachricht aus einer Verbindung |
| Email | Open mailbox | Verbindet sich als Client mit einem Postfach über SMTP, IMAP oder POP3 |
| Email | Fetch email | Liest Nachrichten aus dem Postfach, mit einem Filter |
| Email | Compose email | Erstellt eine Nachricht mit ihrem Text und ihren Anhängen |
| Email | Deliver email | Sendet eine verfasste Nachricht über die Verbindung |
| Email | Parse email | Zerlegt eine empfangene Nachricht in ihre Teile |
| Email | Filter email | Sortiert eingehende Nachrichten nach Regeln |
| Email | Start email server | Empfängt Nachrichten über SMTP auf IPv4 und IPv6 |
| Email | Receive email | Nimmt die nächste vom Server empfangene Nachricht |
| Mathematics | Evaluate formula | Berechnet die Formel, die im Schritt davor eingegeben wurde |
| Mathematics | Derive or integrate | Steigung einer Funktion oder Fläche unter ihrer Kurve |
| Mathematics | Compute matrices | Produkt, Inverse und Determinante, nach Prüfung der Größen |
| Mathematics | Find shortest way | Kürzester Weg zwischen zwei Punkten eines Graphen |
| Mathematics | Draw random numbers | Zahlen zwischen zwei Grenzen, für einen Versuch oder ein Spiel |
| Mathematics | Compute percentage | Teil eines Ganzen: Part / Total * 100 |
| Mathematics | Round number | Weniger Stellen: round(Price, 2) |
| Mathematics | Compare numbers | Die größte oder kleinste Zahl: max(First, Second) |
| Physics | Compute motion | Nächster Ort und nächste Geschwindigkeit eines Körpers aus seinen Kräften |
| Physics | Compute circuit | Spannung und Strom in jedem Teil eines Stromkreises |
| Physics | Trace light | Weg des Lichts durch Linsen und Spiegel |
| Physics | Compute wave | Höhe einer Welle an jedem Ort und zu jeder Zeit |
| Physics | Compute force | Masse mal Beschleunigung: Mass * 9.81 |
| Physics | Compute energy | Energie eines bewegten Körpers: 0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | Kraft auf eine Fläche: Force / Area |
| Physics | Convert temperature | Celsius in Fahrenheit: Celsius * 9 / 5 + 32 |
| Biology | Read sequence | Liest eine DNA-, RNA- oder Proteinsequenz, etwa eine FASTA-Datei |
| Biology | Align sequences | Findet, was zwei Sequenzen gemeinsam haben |
| Biology | Translate sequence | Macht aus DNA eine RNA und daraus ein Protein |
| Biology | Count cells | Zählt und misst die Zellen eines Bildes |
| Biology | Compute growth | Nächste Größe einer Population aus Wachstum und Grenze |
| Biology | Record observation | Hält das Gesehene mit Datum in einer Tabelle fest |
| Biology | Find sample | Findet Proben, die eine Bedingung erfüllen |
| Biology | Compute concentration | Menge in einem Volumen: Mass / Volume |
| Communication | Send message | Sendet eine Nachricht an eine Person oder Gruppe, über eine verschlüsselte Verbindung |
| Communication | Receive messages | Liest die neuen Nachrichten einer Unterhaltung |
| Communication | Start call | Ruft eine Person an, nachdem Mikrofon und Kamera erlaubt wurden |
| Communication | Send file | Sendet eine gewählte Datei und zeigt den Fortschritt |
| Communication | Add contact | Fügt der Kontakttabelle eine Person hinzu |
| Communication | Find contact | Findet eine Person in der Kontakttabelle |
| Communication | Delete message | Entfernt die gewählte Nachricht |
| Communication | Invite by email | Öffnet das Mailprogramm mit einer Einladung |
| IoT | List serial ports | Namen der seriellen und USB-Anschlüsse des Computers, einer pro Zeile |
| IoT | Open serial port | Verbindet ein Gerät: Arduino, ESP32, GPS-Empfänger, Waage, Messgerät |
| IoT | Close serial port | Trennt das Gerät |
| IoT | Send over serial | Sendet eine Zeile an das Gerät, zum Beispiel LED ON |
| IoT | Read serial line | Die angekommene Zeile oder die nächste |
| IoT | Read sensor value | Nimmt eine Zahl aus dem, was das Gerät gesendet hat, zum Beispiel temp=21.5 |
| IoT | Send over MQTT | Sendet eine Nachricht über einen MQTT-Server an verbundene Objekte |
| IoT | Read from MQTT | Wartet auf die nächste Nachricht eines verbundenen Objekts |
| IoT | Record measurement | Hält den Wert eines Sensors in einer Tabelle fest |
| IoT | Read last measurements | Liest die gespeicherten Werte |
| IoT | Convert measurement | Rohwert in eine Einheit: Raw * 3.3 / 4095 |
| IoT | Call device | Fragt ein Gerät mit Webadresse ab |
| IoT | Switch device | Schaltet ein Gerät über einen MQTT-Server ein oder aus |
| Maps | Read GPS position | Breite und Länge aus einem GPS-Empfänger, einer Zeile oder einer eingegebenen Position |
| Maps | Distance between points | Kilometer zwischen zwei GPS-Positionen auf der Erdoberfläche |
| Maps | Show on map | Markiert eine Position auf einer Karte und zeigt sie |
| Maps | Save place | Hält eine Position mit Namen in einer Tabelle fest |
| Maps | Find places | Liest gespeicherte Orte, die eine Bedingung erfüllen |
| Maps | Delete place | Entfernt den gewählten Ort |
| Maps | Compute travel time | Stunden einer Reise: Distance / Speed |
| Maps | Convert distance | Kilometer in Meilen: Kilometers * 0.621371 |
| General | Show message | Informiert den Benutzer |
| General | Instruction | Jeder andere Schritt, in Ihren eigenen Worten beschrieben |

## Anhang D. Optionale Komponenten

| Sprache | Komponente | Lizenz |
| --- | --- | --- |
| C# | CommunityToolkit.Mvvm | MIT |
| C# | LiveCharts2 | MIT |
| C# | ML.NET | MIT |
| C# | ONNX Runtime | MIT |
| C# | LLamaSharp | MIT |
| C# | Entity Framework Core | MIT |
| C# | Serilog | Apache-2.0 |
| C# | Bootstrap | MIT |
| C# | MudBlazor | MIT |
| C# | Math.NET Numerics | MIT |
| C# | ScottPlot | MIT |
| C# | ClosedXML (Excel files) | MIT |
| C# | MailKit | MIT |
| C# | Quartz.NET | Apache-2.0 |
| C# | NAudio | MIT |
| C# | FFMpegCore (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| C# | LibVLCSharp | LGPL-2.1 |
| C# | MonoGame | MS-PL |
| C# | Raylib-cs | Zlib |
| C# | SkiaSharp | MIT |
| C# | ZXing.Net (bar codes) | Apache-2.0 |
| C# | System.IO.Ports (serial and USB) | MIT |
| C# | System.Device.Gpio (.NET IoT) | MIT |
| C# | MQTTnet | MIT |
| C# | Mapsui | MIT |
| C# | Leaflet | BSD-2-Clause |
| C# | QuestPDF | **Kostenpflichtig**: kommerziell, kostenlose Community-Edition unter Bedingungen |
| C# | Telerik UI | **Kostenpflichtig**: kommerziell |
| C# | DevExpress | **Kostenpflichtig**: kommerziell |
| C# | Syncfusion | **Kostenpflichtig**: kommerziell, kostenlose Community-Edition unter Bedingungen |
| Python | SQLAlchemy | MIT |
| Python | Hugging Face Transformers | Apache-2.0 |
| Python | Matplotlib | PSF-based |
| Python | NumPy | BSD-3-Clause |
| Python | SciPy | BSD-3-Clause |
| Python | pandas | BSD-3-Clause |
| Python | SymPy | BSD-3-Clause |
| Python | openpyxl (Excel files) | MIT |
| Python | ReportLab (PDF) | BSD-3-Clause |
| Python | MoviePy (needs FFmpeg) | MIT, FFmpeg: LGPL or GPL |
| Python | pygame | LGPL-2.1 |
| Python | Arcade | MIT |
| Python | Bootstrap | MIT |
| Python | pySerial (serial and USB) | BSD-3-Clause |
| Python | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Python | gpiozero (Raspberry Pi) | BSD-3-Clause |
| Python | Folium | MIT |
| Python | GeoPy | MIT |
| Python | Leaflet | BSD-2-Clause |
| TypeScript | Prisma ORM | Apache-2.0 |
| TypeScript | Bootstrap | MIT |
| TypeScript | Plotly.js | MIT |
| TypeScript | Three.js | MIT |
| TypeScript | Phaser | MIT |
| TypeScript | PDFKit | MIT |
| TypeScript | SerialPort (serial and USB) | MIT |
| TypeScript | MQTT.js | MIT |
| TypeScript | Johnny-Five (robots) | MIT |
| TypeScript | Leaflet | BSD-2-Clause |
| TypeScript | MapLibre GL JS | BSD-3-Clause |
| TypeScript | AG Grid Enterprise | **Kostenpflichtig**: kommerziell |
| Java | Hibernate ORM | Apache-2.0 |
| Java | LangChain4j | Apache-2.0 |
| Java | Apache Commons Math | Apache-2.0 |
| Java | Apache POI (Excel files) | Apache-2.0 |
| Java | Apache PDFBox | Apache-2.0 |
| Java | JFreeChart | LGPL-2.1 |
| Java | libGDX | Apache-2.0 |
| Java | FlatLaf | Apache-2.0 |
| Java | Bootstrap | MIT |
| Java | jSerialComm (serial and USB) | Apache-2.0 / LGPL-3.0 |
| Java | Eclipse Paho MQTT | EPL-2.0 / BSD-3-Clause |
| Java | JXMapViewer2 | LGPL-2.1 |
| Java | Leaflet | BSD-2-Clause |
| Rust | Serde | MIT / Apache-2.0 |
| Rust | Tokio | MIT |
| Rust | SQLx | MIT / Apache-2.0 |
| Rust | rusqlite | MIT |
| Rust | reqwest | MIT / Apache-2.0 |
| Rust | tracing | MIT |
| Rust | Polars | MIT |
| Rust | ndarray | MIT / Apache-2.0 |
| Rust | nalgebra | Apache-2.0 |
| Rust | Candle | MIT / Apache-2.0 |
| Rust | Rayon | MIT / Apache-2.0 |
| Rust | Plotters | MIT |
| Rust | egui_plot | MIT / Apache-2.0 |
| Rust | Bevy | MIT / Apache-2.0 |
| Rust | rodio | MIT / Apache-2.0 |
| Rust | rust_xlsxwriter (Excel files) | MIT / Apache-2.0 |
| Rust | printpdf | MIT |
| Rust | Bootstrap | MIT |
| Rust | serialport (serial and USB) | MPL-2.0 |
| Rust | rumqttc (MQTT) | Apache-2.0 |
| Rust | Walkers | MIT |
| Rust | Leaflet | BSD-2-Clause |

## Anhang E. Wörter der Oberfläche

Die Wörter der Oberfläche auf Englisch, wie in den Bildern, und auf Deutsch, wenn diese Sprache oben rechts gewählt ist.

| English | Deutsch |
| --- | --- |
| ACTIONS | AKTIONEN |
| ADD OR CHANGE | NEU / ÄNDERN |
| ADD READY-MADE SCREENS | FERTIGE BILDSCHIRME |
| ADD TO PROJECT | ZUM PROJEKT |
| ADD TO THE NEW PROJECT | ZUM NEUEN PROJEKT |
| ADD TO THE PROJECT | ZUM PROJEKT |
| AGENTS | AGENTEN |
| AI | KI |
| ALL GROUPS | ALLE GRUPPEN |
| ANOTHER QUESTION | ANDERE FRAGE |
| APPLICATIONS | ANWENDUNGEN |
| ASK AI TO FIX | KI KORRIGIERT |
| Ask an AI for help | Eine KI um Hilfe bitten |
| BACK | ZURÜCK |
| Biology | Biologie |
| BROWSE | WÄHLEN |
| CallPanel | Anruffeld |
| CANCEL | ABBRECHEN |
| CHECK | PRÜFEN |
| CircuitEditor | Schaltungseditor |
| CODE AGENT | CODE-AGENT |
| COLORS | FARBEN |
| CLAUDE TOOLS | CLAUDE-TOOLS |
| CLOSE | SCHLIESSEN |
| Communication | Kommunikation |
| ContactPicker | Kontaktwahl |
| CONTENT | INHALT |
| ConversationList | Unterhaltungen |
| CREATE ITS SCREENS | BILDSCHIRME ERSTELLEN |
| CREATE PROJECT | PROJEKT ERSTELLEN |
| CREATE REST API SERVER | REST-SERVER ERSTELLEN |
| CREATE THE FILE | DATEI ERSTELLEN |
| CREATE | ERSTELLEN |
| Dark blue | Dunkelblau |
| Dark mode | Dunkler Modus |
| DATA | DATEN |
| DECLINE AND QUIT | ABLEHNEN UND BEENDEN |
| DEFINITION | DEFINITION |
| DELETE FUNCTION | FUNKTION LÖSCHEN |
| DELETE LINK | LINK LÖSCHEN |
| DELETE SCREEN | BILD LÖSCHEN |
| DELETE THE TABLE | TABELLE LÖSCHEN |
| DELETE | LÖSCHEN |
| DESIGN | ENTWURF |
| DeviceSwitch | Geräteschalter |
| DeviceTable | Gerätetabelle |
| DUPLICATE | DUPLIZIEREN |
| EASY | LEICHT |
| EASY ASSISTANCE | LEICHTE HILFE |
| EquationEditor | Gleichungseditor |
| EXAMPLES | BEISPIELE |
| EXECUTE | AUSFÜHREN |
| EXPERT | EXPERTE |
| EXPORT DESIGN ONLY | NUR ENTWURF |
| EXPORT | EXPORT |
| FILE | DATEI |
| FINALIZE | ABSCHLUSS |
| FOLDER MISSING | ORDNER FEHLT |
| FUNCTIONS | FUNKTIONEN |
| GENERATE | GENERIEREN |
| GeometryCanvas | Geometrische Figur |
| GO TO THE NEXT PAGE | ZUR NÄCHSTEN SEITE |
| GpsInput | GPS-Eingabe |
| GraphCanvas | Graph |
| I ACCEPT | ICH AKZEPTIERE |
| IMPORT A PROGRAM | PROGRAMM IMPORTIEREN |
| Light blue | Hellblau |
| Light mode | Heller Modus |
| MAKE SOMETHING ELSE HERE | HIER NOCH ETWAS ERSTELLEN |
| Maps | Karten |
| NEW MODEL | NEUES MODELL |
| CARD | KARTE |
| PUT IT IN THE FIELD | INS FELD SETZEN |
| SensorGauge | Sensoranzeige |
| SerialConnection | Serielle Verbindung |
| SerialMonitor | Serieller Monitor |
| Show the links | Links zeigen |
| TRAIN AGAIN OR CHANGE | TRAINIEREN ODER ÄNDERN |
| PLUG IT IN A SCREEN | IN EINEN BILDSCHIRM |
| TOOL OF THE AGENTS | WERKZEUG DER AGENTEN |
| OPEN ITS PAGE | SEITE ÖFFNEN |
| OPEN IT IN OLLAMA | BEI OLLAMA ÖFFNEN |
| VOTE | WAHL |
| Run the tests of the program first | Zuerst die Tests des Programms ausführen |
| IMPORT A PROJECT | PROJEKT IMPORTIEREN |
| IMPORT THIS EXAMPLE | BEISPIEL IMPORTIEREN |
| IMPORT | IMPORTIEREN |
| IN PROGRESS | IN ARBEIT |
| INSTALL | LADEN |
| InstrumentDial | Messuhr |
| LAUNCH | STARTEN |
| LEAVE FOR THE AGENT | DEM AGENTEN LASSEN |
| LINKS | LINKS |
| LIST INSTALLED | INSTALLIERTE |
| LIVE PREVIEW | LIVE-VORSCHAU |
| LOCK | SPERREN |
| LOCKED | GESPERRT |
| Mathematics | Mathematik |
| MessageBox | Nachrichtenfeld |
| MessageList | Nachrichtenliste |
| MicroscopeView | Mikroskopbild |
| MODELS | MODELLE |
| NEW DATABASE | NEUE DATENBANK |
| NEW FIELD | NEUES FELD |
| NEW FUNCTION | NEUE FUNKTION |
| NEW INDEX | NEUER INDEX |
| NEW PROJECT | NEUES PROJEKT |
| NEW TABLE | NEUE TABELLE |
| NEW VERSION | NEUE VERSION |
| NEXT | WEITER |
| NO | NEIN |
| NumberInput | Zahlenfeld |
| OPEN EDITOR | EDITOR ÖFFNEN |
| OPEN IN BROWSER | IM BROWSER ÖFFNEN |
| OPEN WORKSPACE | PROJEKT ÖFFNEN |
| OPEN | ÖFFNEN |
| OpticsBench | Optische Bank |
| OscilloscopeView | Oszilloskop |
| PACKAGE | PAKET |
| PALETTE | PALETTE |
| Physics | Physik |
| PlateGrid | Lochplatte |
| PopulationPlot | Populationskurve |
| PresenceLight | Anwesenheitsanzeige |
| PROJECT | PROJEKT |
| PROJECTS | PROJEKTE |
| PROPERTIES | EIGENSCHAFTEN |
| QuantityInput | Größenfeld |
| QUICK CREATION | SCHNELL ERSTELLEN |
| READ THE FILE | DATEI LESEN |
| REFRESH | NEU LADEN |
| REMOVE | ENTFERNEN |
| RENAME | UMBENENNEN |
| ResultBox | Ergebnis |
| RUN | STARTEN |
| RUNNING | LÄUFT |
| SAVE | SPEICHERN |
| SequenceAlignment | Ausrichtung |
| SequenceEditor | Sequenzeditor |
| SIMPLE | EINFACH |
| SOURCE FOLDER | QUELLORDNER |
| SpeciesTree | Artenbaum |
| SQL OF THE DESIGN | SQL DES ENTWURFS |
| SQL | SQL |
| START AGAIN | VON VORN BEGINNEN |
| START TRAINING | TRAINING STARTEN |
| START WITH THIS SCREEN | MIT DIESEM BILDSCHIRM BEGINNEN |
| STOP | STOPP |
| STRUCTURE | STRUKTUR |
| SYNCHRONIZE | SYNCHRONISIEREN |
| TEST | TESTEN |
| TrajectoryView | Flugbahn |
| TRY THIS FUNCTION | DIESE FUNKTION AUSPROBIEREN |
| TRY THIS SCREEN | DIESEN BILDSCHIRM AUSPROBIEREN |
| TRY | TESTEN |
| UNLOCK | FREIGEBEN |
| UPDATE THE FILE | DATEI ANPASSEN |
| VectorGrid | Vektorgitter |
| VIEW PAGE | SEITE ANSEHEN |
| VIEW PROCESS | PROZESS ANSEHEN |
| VIEW SCREEN | BILDSCHIRM ZEIGEN |
| VIEW | BAUM |
| VIEWER | ANSICHT |
| WHOLE DESIGN | GANZER ENTWURF |
| WIDE VIEW | BREIT |
| WORKING PROGRAM | FERTIGES PROGRAMM |
| WRITE THE PROGRAM | PROGRAMM SCHREIBEN |
| WRITE WITH AI | MIT KI SCHREIBEN |
| YES | JA |
| AiChat | KI-Chat |
| AiModel | KI-Modell |
| AppBar | App-Leiste |
| ApprovalList | Genehmigungen |
| AudioMixer | Audiomixer |
| AuditLog | Prüfprotokoll |
| BarcodeScanner | Barcodescanner |
| BiometricLogin | Biometrische Anmeldung |
| BottomTabs | Untere Tabs |
| BudgetTable | Budgettabelle |
| Button | Schaltfläche |
| CalendarView | Kalender |
| CameraView | Kameraansicht |
| Chart | Diagramm |
| CheckBox | Kontrollkästchen |
| ColorPanel | Farben |
| ComboBox | Auswahlliste |
| Condition | Bedingung |
| CurrencyConverter | Währungsrechner |
| DataGrid | Tabelle |
| DatePicker | Datumsauswahl |
| DialogueBox | Dialogfeld |
| DocumentList | Dokumentliste |
| Drawer | Seitenmenü |
| EffectsPanel | Effekte |
| EmployeeTable | Mitarbeitertabelle |
| Equalizer | Equalizer |
| Event | Ereignis |
| ExportPanel | Exportbereich |
| FileDialog | Dateidialog |
| FileViewer | Dateianzeige |
| Finalize | Fertigstellen |
| FloatingButton | Schwebende Taste |
| FormulaEditor | Formeleditor |
| FunctionPlot | Funktionskurve |
| GameCanvas | Spielfläche |
| GameMenu | Spielmenü |
| GitHub repository | GitHub-Repository |
| HealthBar | Lebensbalken |
| Heatmap | Heatmap |
| Histogram | Histogramm |
| Hud | Spielinfos |
| Image | Bild |
| Instruction | Anweisung |
| Inventory | Inventar |
| InvoiceEditor | Rechnungseditor |
| KpiTile | Kennzahl |
| Label | Beschriftung |
| LedgerTable | Buchungstabelle |
| LevelMeter | Pegelanzeige |
| LevelSelector | Levelauswahl |
| ListBox | Liste |
| LoanCalculator | Kreditrechner |
| LoginForm | Anmeldeformular |
| Loop | Schleife |
| MCP server | MCP-Server |
| MapView | Kartenansicht |
| MatrixGrid | Matrix |
| MediaBin | Importierte Dateien |
| Menu | Menü |
| Minimap | Minikarte |
| MoleculeViewer | Molekülanzeige |
| MotionSensor | Bewegungssensor |
| Notification | Benachrichtigung |
| Objects of the project | Objekte des Projekts |
| Opened by | Geöffnet durch |
| Panel | Bereich |
| PasswordBox | Passwortfeld |
| PortfolioTable | Portfoliotabelle |
| PrintPreview | Druckvorschau |
| ProgressBar | Fortschrittsbalken |
| RadioButton | Optionsfeld |
| RecorderPanel | Aufnahme |
| RoleMatrix | Rollenmatrix |
| ScatterPlot | Streudiagramm |
| Scheduler | Zeitplaner |
| ScoreBoard | Bestenliste |
| SensorInput | Sensoreingabe |
| SettingsForm | Einstellungen |
| ShareButton | Teilen-Taste |
| SignatureBox | Unterschriftsfeld |
| SimulationView | Simulationsansicht |
| Slider | Schieberegler |
| SpectrumPlot | Spektrum |
| SpriteView | Sprite |
| Start from | Ausgehen von |
| StatisticsPanel | Statistik |
| StatusBar | Statusleiste |
| StockTable | Lagertabelle |
| SubtitleEditor | Untertiteleditor |
| SurfacePlot | 3D-Fläche |
| SwipeList | Wischliste |
| Tabs | Registerkarten |
| Text | Text |
| TextArea | Textbereich |
| TextBox | Textfeld |
| TextViewer | Textanzeige |
| TileMap | Kachelkarte |
| Timeline | Zeitleiste |
| TransitionsPanel | Übergänge |
| TreeView | Baumansicht |
| UnitConverter | Einheitenrechner |
| UserTable | Benutzertabelle |
| VideoPlayer | Videoplayer |
| VirtualJoystick | Virtueller Joystick |
| WaveformView | Wellenform |
| WebRequest | Webanfrage |
| What it does | Was es tut |
| Working programs | Fertige Programme |

## Anhang F. Die Eigenschaften

Die Eigenschaften jedes Objekts neben Name, Text und Größe. Eine leere Eigenschaft überlässt Claude Code die Wahl.

| Objekt | PROPERTIES |
| --- | --- |
| Bildschirm einer Desktop-Anwendung | **Title** (Titel), **Background color** (Hintergrundfarbe), **Color theme** (Farbschema), **First screen** (Erster Bildschirm), **Sign-in required** (Anmeldung nötig), **Role allowed** (Erlaubte Rolle), **When it opens** (Beim Öffnen), **The user can resize it** (Der Benutzer kann die Größe ändern), **Place at the opening** (Platz beim Öffnen), **Maximized at the opening** (Beim Öffnen maximiert), **Close button** (Schließen-Schaltfläche), **Icon** (Symbol), **Background image** (Hintergrundbild), **Smallest width** (Kleinste Breite), **Smallest height** (Kleinste Höhe), **Scroll bars when needed** (Bildlaufleisten bei Bedarf), **When it closes** (Beim Schließen), **Ask before losing changes** (Fragen, bevor Änderungen verloren gehen), **Refresh every, in seconds** (Aktualisieren alle, in Sekunden), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Verbindung zwischen Bildschirmen | **How it opens** (Art des Öffnens), **Close the first screen** (Ersten Bildschirm schließen), **The user can go back** (Der Benutzer kann zurückgehen), **Transition** (Übergang), **Values to pass, one per line** (Zu übergebende Werte, einer pro Zeile), **Only when** (Nur wenn), **Question before the action** (Frage vor der Aktion), **Keyboard shortcut** (Tastenkürzel), **Role allowed** (Erlaubte Rolle), **Duration of the transition in milliseconds** (Dauer des Übergangs in Millisekunden), **Values to bring back, one per line** (Zurückzugebende Werte, einer pro Zeile), **Load the second screen in advance** (Zweiten Bildschirm im Voraus laden), **Message when it is refused** (Meldung bei Ablehnung), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Jeder Plug | **Font size** (Schriftgröße), **Bold** (Fett), **Alignment** (Ausrichtung), **Text color** (Textfarbe), **Background color** (Hintergrundfarbe), **When the window grows** (Wenn das Fenster wächst), **Visible** (Sichtbar), **Enabled** (Aktiviert), **Tooltip** (Kurzinfo), **Tab order** (Tabulatorfolge), **Font** (Schriftart), **Italic** (Kursiv), **Border color** (Rahmenfarbe), **Border thickness** (Rahmenstärke), **Rounded corners** (Abgerundete Ecken), **Opacity in percent** (Deckkraft in Prozent), **Inner margin** (Innenabstand), **Pointer** (Zeiger), **Visible only when** (Nur sichtbar wenn), **Enabled only when** (Nur aktiv wenn), **Message when the value is refused** (Meldung, wenn der Wert abgelehnt wird), **Keep the value for the next start** (Wert für den nächsten Start behalten), **Name for screen readers** (Name für Bildschirmleser), **Identifier for the tests** (Kennung für die Tests), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Label<br>Beschriftung | **Data shown** (Gezeigte Daten), **On several lines** (Auf mehreren Zeilen) |
| Button<br>Schaltfläche | **Question before the action** (Frage vor der Aktion), **Keyboard shortcut** (Tastenkürzel), **Started by Enter** (Mit Enter gestartet), **Role allowed** (Erlaubte Rolle) |
| TextBox<br>Textfeld | **Data shown** (Gezeigte Daten), **Value at the start** (Wert am Anfang), **Hint in the empty field** (Hinweis im leeren Feld), **Required** (Pflicht), **Read only** (Nur lesen), **Maximum length** (Höchstlänge), **Format to check** (Zu prüfendes Format) |
| PasswordBox<br>Passwortfeld | **Hint in the empty field** (Hinweis im leeren Feld), **Required** (Pflicht), **Minimum length** (Mindestlänge) |
| TextArea<br>Textbereich | **Data shown** (Gezeigte Daten), **Value at the start** (Wert am Anfang), **Hint in the empty field** (Hinweis im leeren Feld), **Required** (Pflicht), **Read only** (Nur lesen), **Maximum length** (Höchstlänge) |
| CheckBox<br>Kontrollkästchen | **Data shown** (Gezeigte Daten), **Checked at the start** (Am Anfang angehakt) |
| RadioButton<br>Optionsfeld | **Data shown** (Gezeigte Daten), **Checked at the start** (Am Anfang angehakt), **Group** (Gruppe) |
| ComboBox<br>Auswahlliste | **Data shown** (Gezeigte Daten), **Table** (Tabelle), **Items, one per line** (Einträge, einer pro Zeile), **Value at the start** (Wert am Anfang), **Required** (Pflicht), **Other values allowed** (Andere Werte erlaubt) |
| ListBox<br>Liste | **Table** (Tabelle), **Items, one per line** (Einträge, einer pro Zeile), **Several choices** (Mehrere Auswahlen) |
| DataGrid<br>Tabelle | **Table** (Tabelle), **Columns, one per line** (Spalten, eine pro Zeile), **Sort by column** (Nach Spalte sortieren), **Filter**, **Read only** (Nur lesen), **Several choices** (Mehrere Auswahlen), **Rows per page** (Zeilen pro Seite) |
| TreeView<br>Baumansicht | **Table** (Tabelle), **Items, one per line** (Einträge, einer pro Zeile), **Several choices** (Mehrere Auswahlen) |
| DatePicker<br>Datumsauswahl | **Data shown** (Gezeigte Daten), **Required** (Pflicht), **First date** (Erstes Datum), **Last date** (Letztes Datum) |
| Slider<br>Schieberegler | **Data shown** (Gezeigte Daten), **Minimum**, **Maximum**, **Value at the start** (Wert am Anfang), **Step size** (Schrittweite) |
| ProgressBar<br>Fortschrittsbalken | **Data shown** (Gezeigte Daten), **Minimum**, **Maximum**, **Value at the start** (Wert am Anfang) |
| Image<br>Bild | **File** (Datei), **Size of the image** (Größe des Bildes), **Description for screen readers** (Beschreibung für Bildschirmleser) |
| Chart<br>Diagramm | **Table** (Tabelle), **Kind of chart** (Art des Diagramms), **Horizontal axis** (Waagerechte Achse), **Vertical axis** (Senkrechte Achse), **Legend** (Legende), **Refresh every, in seconds** (Aktualisieren alle, in Sekunden) |
| TextViewer<br>Textanzeige | **Data shown** (Gezeigte Daten), **Copy button** (Kopierschaltfläche) |
| Tabs<br>Registerkarten | **Items, one per line** (Einträge, einer pro Zeile) |
| FileViewer<br>Dateianzeige | **File extensions allowed** (Erlaubte Dateiendungen) |
| Scheduler<br>Zeitplaner | **Repeat every, in seconds** (Wiederholen alle, in Sekunden), **Start with the program** (Mit dem Programm starten) |
| WebRequest<br>Webanfrage | **Method** (Methode), **Address** (Adresse), **Headers, one per line** (Kopfzeilen, eine pro Zeile), **Time limit in seconds** (Zeitlimit in Sekunden) |
| AiModel<br>KI-Modell | **Model** (Modell), **Instructions** (Anweisungen), **Time limit in seconds** (Zeitlimit in Sekunden) |
| AiChat<br>KI-Chat | **Model** (Modell), **Instructions** (Anweisungen), **Keep the conversation** (Gespräch behalten) |
| Finance<br>Finanzen | **Table** (Tabelle), **Read only** (Nur lesen), **Currency** (Währung), **Decimals** (Dezimalstellen) |
| Science<br>Wissenschaft | **Table** (Tabelle), **Unit** (Einheit), **Decimals** (Dezimalstellen), **Horizontal axis** (Waagerechte Achse), **Vertical axis** (Senkrechte Achse), **Refresh every, in seconds** (Aktualisieren alle, in Sekunden) |
| Administration<br>Verwaltung | **Table** (Tabelle), **Read only** (Nur lesen), **Role allowed** (Erlaubte Rolle), **Refresh every, in seconds** (Aktualisieren alle, in Sekunden) |
| Video and audio<br>Video und Audio | **File** (Datei), **Start with the program** (Mit dem Programm starten), **Repeat** (Wiederholen), **Volume in percent** (Lautstärke in Prozent) |
| Games<br>Spiele | **File** (Datei), **Frames per second** (Bilder pro Sekunde) |
| SensorGauge<br>Sensoranzeige | **Data shown** (Gezeigte Daten), **Minimum**, **Maximum**, **Value at the start** (Wert am Anfang) |
| DeviceSwitch<br>Geräteschalter | **Data shown** (Gezeigte Daten), **Checked at the start** (Am Anfang angehakt) |
| DeviceTable<br>Gerätetabelle | **Table** (Tabelle), **Columns, one per line** (Spalten, eine pro Zeile), **Sort by column** (Nach Spalte sortieren), **Filter**, **Read only** (Nur lesen), **Several choices** (Mehrere Auswahlen), **Rows per page** (Zeilen pro Seite) |
| SerialConnection<br>Serielle Verbindung | **Speed in bauds** (Geschwindigkeit in Baud), **Role allowed** (Erlaubte Rolle) |
| MapView<br>Kartenansicht | **Table** (Tabelle), **Latitude field** (Feld der Breite), **Longitude field** (Feld der Länge), **Name field** (Feld des Namens), **Position at the start** (Position beim Start), **Line between the points** (Linie zwischen den Punkten), **Map background** (Kartenhintergrund), **Address of another background** (Adresse eines anderen Hintergrunds) |
| GpsInput<br>GPS-Eingabe | **Data shown** (Gezeigte Daten), **Value at the start** (Wert am Anfang), **Hint in the empty field** (Hinweis im leeren Feld), **Required** (Pflicht), **Read only** (Nur lesen) |
| Menu<br>Menü | **Items, one per line** (Einträge, einer pro Zeile) |
| FileDialog<br>Dateidialog | **File extensions allowed** (Erlaubte Dateiendungen), **Several files** (Mehrere Dateien) |
| Link | **Address** (Adresse), **Open in a new tab** (In neuem Tab öffnen) |
| NavBar<br>Navigationsleiste | **Items, one per line** (Einträge, einer pro Zeile) |
| Form<br>Formular | **Table** (Tabelle), **Question before the action** (Frage vor der Aktion) |
| FileUpload<br>Datei-Upload | **File extensions allowed** (Erlaubte Dateiendungen), **Several files** (Mehrere Dateien), **Maximum size in MB** (Höchstgröße in MB), **Required** (Pflicht) |
| Mobile<br>Mobil | **Message when the permission is asked** (Text bei der Frage nach der Erlaubnis) |
| Anfrage einer Web-API | **Sign-in required** (Anmeldung nötig), **Role allowed** (Erlaubte Rolle), **Request body** (Inhalt der Anfrage), **Response** (Antwort), **Success code** (Erfolgscode), **Requests per minute** (Anfragen pro Minute), **Keep the answer, in seconds** (Antwort behalten, in Sekunden), **Time limit in seconds** (Zeitlimit in Sekunden), **Format of the answer** (Format der Antwort), **Error answers** (Fehlerantworten), **Query parameters, one per line** (Abfrageparameter, einer pro Zeile), **Maximum size in MB** (Höchstgröße in MB), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Funktion | **When it runs** (Wann sie läuft), **Repeat every, in seconds** (Wiederholen alle, in Sekunden), **In the background** (Im Hintergrund), **Parameters, one per line** (Parameter, einer pro Zeile), **Result** (Ergebnis), **Message when it fails** (Meldung bei Fehlschlag), **Time limit in seconds** (Zeitlimit in Sekunden), **Role allowed** (Erlaubte Rolle), **Only one at a time** (Nur eine gleichzeitig), **The user can stop it** (Der Benutzer kann sie anhalten), **Undo everything when it fails** (Bei Fehler alles rückgängig machen), **Example of a call and its result** (Beispiel eines Aufrufs und sein Ergebnis), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Jeder Schritt | **Keep the result as** (Ergebnis behalten als), **If it fails** (Bei Fehlschlag), **Number of tries** (Anzahl der Versuche), **Active** (Aktiv), **Only when** (Nur wenn), **Wait before, in milliseconds** (Vorher warten, in Millisekunden), **Message when it fails** (Meldung bei Fehlschlag), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Read value<br>Wert lesen | **Required** (Pflicht) |
| Set value<br>Wert setzen | **Value** (Wert) |
| Open screen<br>Bildschirm öffnen | **Values to pass, one per line** (Zu übergebende Werte, einer pro Zeile) |
| Read data<br>Daten lesen | **Table** (Tabelle), **Condition** (Bedingung), **Sort by** (Sortieren nach), **Maximum number of rows** (Höchstzahl der Zeilen) |
| Write data<br>Daten schreiben | **Table** (Tabelle), **What to write** (Was geschrieben wird), **Values to pass, one per line** (Zu übergebende Werte, einer pro Zeile) |
| Delete data<br>Daten löschen | **Table** (Tabelle), **Condition** (Bedingung), **Question before the action** (Frage vor der Aktion) |
| Condition<br>Bedingung | **Condition** (Bedingung) |
| Loop<br>Schleife | **For each** (Für jedes), **Number of times** (Anzahl der Male), **Stop when** (Anhalten wenn) |
| Calculate<br>Berechnen | **Formula** (Formel), **Decimals** (Dezimalstellen) |
| Call API<br>API aufrufen | **Method** (Methode), **Address** (Adresse), **Headers, one per line** (Kopfzeilen, eine pro Zeile), **Request body** (Inhalt der Anfrage), **Time limit in seconds** (Zeitlimit in Sekunden) |
| Ask model<br>Modell fragen | **Question** (Frage), **Time limit in seconds** (Zeitlimit in Sekunden) |
| Run agent<br>Agent ausführen | **Question** (Frage), **Time limit in seconds** (Zeitlimit in Sekunden) |
| Check permission<br>Recht prüfen | **Role allowed** (Erlaubte Rolle) |
| Send email<br>E-Mail senden | **To** (An), **Subject** (Betreff), **Question before the action** (Frage vor der Aktion) |
| Schedule task<br>Aufgabe planen | **Repeat every, in seconds** (Wiederholen alle, in Sekunden) |
| Compose email | **To** (An), **Subject** (Betreff) |
| Open serial port<br>Seriellen Anschluss öffnen | **Port name** (Name des Anschlusses), **Speed in bauds** (Geschwindigkeit in Baud) |
| Send over serial<br>Seriell senden | **Text to send** (Zu sendender Text) |
| Read serial line<br>Serielle Zeile lesen | **Time limit in seconds** (Zeitlimit in Sekunden) |
| Read sensor value<br>Sensorwert lesen | **Name of the value** (Name des Werts), **Time limit in seconds** (Zeitlimit in Sekunden) |
| Send over MQTT<br>Über MQTT senden | **Address** (Adresse), **Topic**, **Text to send** (Zu sendender Text), **User name** (Benutzername), **Environment variable of the password** (Umgebungsvariable des Passworts), **Time limit in seconds** (Zeitlimit in Sekunden) |
| Read from MQTT<br>Von MQTT lesen | **Address** (Adresse), **Topic**, **User name** (Benutzername), **Environment variable of the password** (Umgebungsvariable des Passworts), **Time limit in seconds** (Zeitlimit in Sekunden) |
| Read GPS position<br>GPS-Position lesen | **Time limit in seconds** (Zeitlimit in Sekunden) |
| Distance between points<br>Abstand zwischen Punkten | **From** (Von), **To** (An) |
| Show on map<br>Auf der Karte zeigen | **Position** |
| Show message<br>Meldung zeigen | **Message** (Meldung), **Kind of message** (Art der Meldung) |
| Verbindung zwischen Schritten | **Followed when** (Gefolgt wenn), **Condition** (Bedingung), **Priority** (Priorität), **Wait in milliseconds** (Wartezeit in Millisekunden), **Values to pass, one per line** (Zu übergebende Werte, einer pro Zeile), **Active** (Aktiv), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Datei | **Back up** (Sichern), **Copies to keep** (Zu behaltende Kopien), **Separator** (Trennzeichen), **Read only** (Nur lesen), **Create the tables** (Tabellen erstellen), **First rows to add** (Erste Zeilen zum Hinzufügen), **Text encoding** (Textkodierung), **Encrypted file** (Verschlüsselte Datei), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
| Datenbankserver | **Port**, **Schema**, **User name** (Benutzername), **Environment variable of the password** (Umgebungsvariable des Passworts), **Encrypted connection** (Verschlüsselte Verbindung), **Maximum number of connections** (Höchstzahl der Verbindungen), **Time limit in seconds** (Zeitlimit in Sekunden), **Read only** (Nur lesen), **Create the tables** (Tabellen erstellen), **First rows to add** (Erste Zeilen zum Hinzufügen), **Text encoding** (Textkodierung), **Encrypted file** (Verschlüsselte Datei), **Write in the log** (Ins Protokoll schreiben), **Remarks for the developer** (Bemerkungen für den Entwickler) |
