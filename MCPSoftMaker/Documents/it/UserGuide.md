# MCPSoftMaker: guida per l'utente

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | [Deutsch](../de/UserGuide.md) | **Italiano** | [Español](../es/UserGuide.md) | [Português](../pt/UserGuide.md) | [中文](../zh/UserGuide.md) | [日本語](../ja/UserGuide.md) | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> L'interfaccia e i documenti inglesi sono il riferimento: le traduzioni sono state scritte da Claude e non sono state verificate da persone madrelingua.

Come installare MCPSoftMaker, poi creare, avviare, condividere e usare i tuoi programmi, passo per passo. Per la descrizione di ogni pagina, opzione e formato, leggi la [guida di riferimento](Guide.md).

![La pagina DESIGN di un progetto](design.png)

*Uno spazio di lavoro: i progetti, l'albero del disegno, la tavolozza, la schermata disegnata e le proprietà.*

## 1. Che cosa puoi fare

MCPSoftMaker crea programmi senza che tu ne scriva il codice. Disegni le schermate, i collegamenti e le funzioni con uno schermo visivo. Claude Code scrive poi il codice sorgente in un vero progetto sul tuo disco, che puoi avviare, provare, modificare e pubblicare.

Scrivi ciò che il programma gestisce, guarda le sue schermate mentre scrivi, provale, poi fai clic su RUN. MCPSoftMaker scrive da solo il codice sorgente per i framework C#; Claude Code, o tu, potete scrivere il resto o andare oltre.

| Vuoi | Leggi |
| --- | --- |
| Installare il programma | Capitolo 2 |
| Vedere un programma funzionare in cinque minuti | Capitolo 3 |
| Creare il tuo programma | Capitoli da 4 a 7 |
| Conservare, copiare o condividere un progetto | Capitolo 8 |
| Usare ogni giorno i tuoi programmi finiti | Capitolo 9 |
| Lavorare da una conversazione con Claude | Capitolo 10 |
| Risolvere un problema | Capitolo 12 |

## 2. Installare

### 2.1 Che cosa serve

| Strumento | Serve per | Verifica in un terminale |
| --- | --- | --- |
| Windows 10 o 11, Linux con un desktop grafico, o macOS | MCPSoftMaker |  |
| .NET 11 SDK, https://dotnet.microsoft.com | I progetti C# | `dotnet --version` |
| Git, https://git-scm.com | La cronologia di ogni progetto | `git --version` |
| Claude Code, o la sua estensione per Visual Studio Code, con l'accesso effettuato | Scrivere i programmi. Gli esempi funzionanti non ne hanno bisogno | `claude --version` |

Ogni linguaggio ha bisogno dei propri strumenti. Installa solo quelli che usi:

| Linguaggio | Installa |
| --- | --- |
| C# | Nient'altro. Per .NET MAUI su un computer, esegui una volta come amministratore: `dotnet workload install maui-windows` |
| Python | Python 3 da https://www.python.org |
| TypeScript o JavaScript | Node.js da https://nodejs.org |
| Java | Un JDK Java e Maven, https://maven.apache.org |
| Rust | Rust da https://rustup.rs. Su Windows, il suo programma di installazione propone anche gli strumenti C++ di Visual Studio: accettali |
| Android application | Android Studio, che porta Java e l'Android SDK |
| Local language models | Ollama, https://ollama.com |

**Non devi installarli da solo.** Quando scegli un linguaggio assente, in **NEW PROJECT** o nell'elenco di **RUN**, una finestra mostra che cosa manca, chi lo pubblica, quanto si scarica all'incirca e il comando esatto. Fai clic su **INSTALL NOW** per installarlo, o su **NOT NOW** per continuare senza: **CREATE PROJECT** e **RUN** funzionano come prima, e **RUN** lo propone di nuovo.

![INSTALL NOW](../images/language-setup.png)

*La finestra mostra che cosa sarà installato prima che qualcosa cominci.*

MCPSoftMaker usa winget su Windows, Homebrew su Mac e il gestore di pacchetti del sistema su Linux; il sistema può chiedere il tuo consenso o la tua password. Se questo strumento manca, **WEBSITE** apre la pagina dell'editore. Gli strumenti C++ di Microsoft sono grandi: circa 2,5 GB. Questa finestra non installa Android Studio.

Di' a Git chi sei, una volta per ogni computer:

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 Scaricare il programma

Scarica il programma di installazione del tuo sistema dalla cartella [Installation](../../Installation), poi segui la [guida all'installazione](Installation.md). Il codice sorgente è in un repository privato.

**Demo e chiave di licenza.** Questi programmi di installazione contengono la versione normale di MCPSoftMaker. Senza chiave di licenza è una demo: tutte le funzioni, per 10 minuti. Poi si aspettano 10 minuti prima di riavviarla. I 10 minuti continuano quando la finestra è chiusa, e il server MCP li condivide. I progetti sono salvati, e i programmi che crei non hanno limiti di tempo. Con una chiave di licenza, inserita all’avvio, non ci sono limiti di tempo. Se hai il programma precedente «MCPSoftMaker Demo», disinstallalo: i progetti restano.

### 2.3 Installarlo con un'icona

Una volta installato MCPSoftMaker, avvialo dalla sua icona:

| Sistema | Icona | Cartella del programma |
| --- | --- | --- |
| Windows | Sul desktop | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux e altri Unix | Nel menu delle applicazioni. In un terminale: `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | Nella cartella Applicazioni della tua cartella personale | `~/Applications/MCPSoftMaker.app` |

### 2.4 Scegliere la tua lingua

Apri l'elenco in alto a destra della finestra: inglese, francese, tedesco, italiano, spagnolo, portoghese, cinese, giapponese, arabo, russo o hindi. Tutta l'interfaccia cambia subito, e la tua scelta è conservata per la prossima volta.

Ciò che scrivi, gli esempi e i disegni restano come sono. I documenti danno le parole dell'interfaccia in inglese, come nelle loro immagini; l'appendice E di ogni [guida di riferimento](Guide.md) tradotta le dà nella sua lingua.

Il pulsante con un piccolo disegno (sole, luna, nuvola o stella), accanto all'elenco delle lingue, apre i quattro temi della finestra: **Light mode** (chiaro), **Dark mode** (scuro), **Light blue** (azzurro) e **Dark blue** (blu scuro). Anche questa scelta viene conservata.

![DESIGN](../images/design-sky.png)

*Il tema Light blue.*

![DESIGN](../images/design-night.png)

*Il tema Dark blue.*

### 2.5 Collegarlo a Claude Code

È facoltativo: permette di creare e modificare disegni da una conversazione (capitolo 10).

Il programma di installazione lo fa quando **Claude Code** è selezionato. Per farlo da solo:

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Riavvia Claude Code, poi chiedi: "open MCPSoftMaker".

### 2.6 Aggiornare

Chiudi MCPSoftMaker e le sessioni di Claude Code che lo usano, poi installa la nuova versione.

I tuoi progetti sono conservati. Il database di una versione precedente si aggiorna da solo al primo avvio.

### 2.7 Rimuovere

1. Avvia il programma di installazione e fai clic su **Disinstalla**: rimuove il programma, la sua icona e il server MCP.
2. Per eliminare anche l'elenco dei tuoi progetti, i loro disegni e i programmi finalizzati, elimina la cartella dei dati: `%LOCALAPPDATA%\MCPSoftMaker` su Windows, `~/.local/share/MCPSoftMaker` su Linux, `~/Library/Application Support/MCPSoftMaker` su macOS. Le cartelle dei tuoi progetti sono altrove e restano.

## 3. Primi passi: avviare un esempio in cinque minuti

![La pagina EXAMPLES](../images/examples.png)

*Gli esempi, con che cosa fare di ognuno e che cosa contiene.*

1. Fai clic su **EXAMPLES** a sinistra.
2. Scegli **Working programs** nel primo elenco, poi **ContactsApi**. La parte destra spiega l'esempio.
3. Conserva il nome o inserisci il tuo, scegli la **cartella locale** e fai clic su **IMPORT THIS EXAMPLE**. Il progetto riceve la propria cartella al suo interno.
4. Si apre lo spazio di lavoro del progetto. Fai clic su **RUN** nella barra nera, poi sul pulsante **RUN**.
5. La prima compilazione richiede un po' più di tempo. Quando il server è pronto, appare **OPEN IN BROWSER**: fai clic.
6. Fai clic su **STOP** quando hai finito.

Ci sono 77 esempi:

- **WORKING PROGRAM** (30): il codice e i suoi test sono inclusi. Non serve un account Claude.
- **DESIGN** (47): le schermate, i collegamenti, le funzioni e i dati sono disegnati, e il progetto si avvia con una prima schermata vuota. Modifica il disegno come vuoi, poi fai scrivere il programma a Claude Code (capitolo 6).

Un esempio **DESIGN** è una struttura, non un programma finito. Dopo l'importazione apri **CODE AGENT**, fai clic su **WHOLE DESIGN**, poi su **GENERATE**, per ottenere il programma finito. MCPSoftMaker te lo ricorda.

![Due esempi nel browser](../images/example-sites.png)

*Due esempi funzionanti: PollSite (C#, Blazor) e QuizSite (Python, FastAPI).*

Buoni esempi per cominciare:

| Esempio | Impari |
| --- | --- |
| Calculator, TaskList, TextEditor | Come è organizzato un piccolo programma desktop |
| NotesSite, Guestbook | Un sito web che conserva dati |
| ContactsApi, WeatherStationApi | Un'API web e i suoi test |
| InventoryAdmin | Un sito con una pagina di amministrazione. Crea prima il tuo account: vedi la sua guida |
| PointOfSale | Un disegno completo, con una condizione che ha due percorsi |
| DocumentAssistant, ResearchTeam | Un agente IA in un programma |

L'[elenco degli esempi](../../Examples/README.md) li descrive tutti (in inglese).

## 4. Creare il tuo progetto

![La pagina NEW PROJECT](../images/new-project.png)

*NEW PROJECT: il nome, il luogo, la tecnologia e le opzioni.*

1. Fai clic su **NEW PROJECT**.
2. Inserisci un **nome**: da 2 a 50 lettere, cifre, "-" o "_", che comincia con una lettera.
3. Scrivi una **descrizione** in una o due frasi. Claude Code la legge: di' chi usa il programma e per che cosa.
4. Scegli la **cartella locale**. MCPSoftMaker rifiuta una cartella di progetto che contiene già qualcosa, quindi nulla di tuo è sovrascritto.
5. Un **repository GitHub** è facoltativo. Deve già esistere, preferibilmente vuoto.
6. Scegli il **linguaggio**, il **tipo di progetto** e il **framework**.
7. Seleziona le opzioni che ti servono e fai clic su **CREATE PROJECT**.

Il progetto è un piccolo programma che si avvia già. Puoi verificarlo subito: fai clic su **RUN**.

### EASY, SIMPLE o EXPERT

![La vista SIMPLE](../images/new-project-simple.png)

*NEW PROJECT nella vista SIMPLE.*

Tre pulsanti in alto a destra nella finestra scelgono la vista:

- **EASY** (FACILE): Per chi non ha mai creato un programma. NEW PROJECT chiede solo il nome, che cosa gestisce il programma e il suo tipo. Ogni pagina dice poi a cosa serve, con parole semplici, e offre il pulsante **EASY ASSISTANCE**.
- **SIMPLE**: La vista del primo avvio. Chiede solo nome, descrizione, cartella, linguaggio, tipo e archivio, e ha cinque pagine: DESIGN, LINKS, DATA, CODE AGENT e RUN. MCPSoftMaker sceglie il resto.
- **EXPERT**: Tutte le opzioni e tutte le pagine. Questa guida descrive questa vista.

Puoi cambiare in ogni momento: non si perde nulla, e la scelta resta per la volta successiva. Lascia il puntatore due secondi su un framework o un componente per leggere a cosa serve. Le opzioni per GitHub non sono spuntate all'inizio: spuntale quando il progetto è su GitHub.

### EASY ASSISTANCE

Il pulsante **EASY ASSISTANCE** (ASSISTENZA FACILE) apre un assistente che crea con te nella pagina aperta, una domanda alla volta. È nelle nove pagine: DESIGN, LINKS, FUNCTIONS, DATA, MODELS, AGENTS, CLAUDE TOOLS, CODE AGENT e RUN. Il pulsante appare solo nella vista EASY.

![EASY](../images/easy.png)

*La vista EASY: la pagina si spiega da sola.*

1. Fai clic su **EASY ASSISTANCE** e scegli che cosa vuoi fare. Una scelta non ancora possibile dice che cosa manca.
2. Rispondi alla domanda, o fai clic su un esempio e modificalo, poi fai clic su **NEXT** (AVANTI). **BACK** (INDIETRO) torna alla domanda precedente.
3. Leggi il riepilogo, poi fai clic sul pulsante in basso a destra. Nel progetto non cambia nulla prima di questo clic.
4. Fai clic su **GO TO THE NEXT PAGE** (VAI ALLA PAGINA SEGUENTE) per continuare, o su **MAKE SOMETHING ELSE HERE** (CREA ALTRO QUI) per restare.

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE: una domanda, i suoi esempi e l'aiuto di un'IA.*

A destra, **Ask an AI for help** (Chiedere aiuto a un'IA) risponde alle tue domande sulla pagina. L'assistente usa l'IA trovata su questo computer: il tuo agente di codice o un modello di Ollama. L'IA riceve la descrizione della pagina e del tuo programma, i nomi delle tue schermate e tabelle e le tue risposte, e non cambia nulla. **PUT IT IN THE FIELD** (METTI NEL CAMPO) copia la sua proposta nella tua risposta. Senza un'IA su questo computer, la domanda viene copiata per l'IA del tuo browser. L'assistente funziona anche senza alcuna IA.

### Creazione rapida

In **What does the program manage?** scrivi una cosa per riga, poi i suoi campi, o scegli un esempio nell'elenco. Le schermate appaiono subito a destra:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker indovina i tipi e i legami dai nomi: *Date* è una data, e *Customer* in *Orders* punta a *Customers*. Un tipo può seguire un nome, come `Grade real`. Crea le tabelle, un menu, un elenco e un modulo per ogni tabella, e le funzioni che cercano, salvano ed eliminano; per un'API web, le route. In un progetto già esistente, usa **QUICK CREATION** in **DESIGN**.

### Quale tipo e quale framework?

| Vuoi | Scegli |
| --- | --- |
| Un programma per Windows, Linux e Mac | GUI application, C#, Avalonia |
| Un programma Windows | GUI application, C#, WPF or Windows Forms |
| Un programma veloce in un solo piccolo file | Applicazione grafica, server web o API web, in Rust |
| Un programma semplice in Python | GUI application, Python, Tkinter |
| Un sito web con poco JavaScript | Web server, C# Razor Pages, or Python Django |
| Pagine che cambiano senza essere ricaricate | Web server, Blazor or React |
| Un servizio per altri programmi | Web API, ASP.NET Core Minimal API or FastAPI |
| Un'applicazione per qualsiasi telefono, senza store | Mobile application, C#, Blazor WebAssembly |
| Un'applicazione per Android e iPhone | Mobile application, Avalonia, .NET MAUI or Expo |

### Opzioni

| Opzione | Selezionala quando |
| --- | --- |
| Automated tests<br>Test automatici | Sempre, se puoi: RUN e FINALIZE li usano per controllare il programma |
| Build on GitHub at each push<br>Compilazione su GitHub a ogni invio | Il progetto è su GitHub |
| Dockerfile | Pubblicherai un server web in un container |
| REST API server in C#<br>Server API REST in C# | Un altro programma o un telefono deve usare i tuoi modelli o agenti |
| Ready-made screens<br>Schermate pronte | Un settore ti conviene: scienza, amministrazione, finanza, video e audio, giochi |
| AI agents, Claude Code tools<br>Agenti IA, strumenti di Claude Code | Sai già quali vuoi. Entrambi possono essere aggiunti dopo |
| Security library<br>Libreria di sicurezza | Il vostro programma deve cifrare dati, comunicare in TCP, o usare la crittografia post-quantistica |
| Obfuscate, Anti-tamper (C#)<br>Offusca, Anti-manomissione (C#) | Il programma C# finito deve nascondere le sue stringhe e rifiutare di essere eseguito sotto un debugger |

## 5. Disegnare il programma

Tutto è salvato mentre lavori: non c'è un pulsante per salvare.

### 5.1 Schermate e plug: DESIGN

1. Scegli una schermata nell'albero **PROJECT**.
2. Trascina un plug, come un pulsante o una tabella, dalla **PALETTE** alla schermata. Anche un doppio clic lo aggiunge. L'elenco sopra la tavolozza sceglie un settore.
3. Spostalo con il mouse o con i tasti freccia. Tira il quadrato nell'angolo in basso a destra per cambiarne le dimensioni. **Delete** (Canc) lo rimuove.
4. A destra, dagli un **nome** chiaro (`SaveButton`, non `Button7`) e scrivi **che cosa fa** in una frase. È questa frase che Claude Code segue.
5. **ADD READY-MADE SCREENS** disegna le schermate di un intero settore, che poi modifichi. Ognuno dei dodici settori ha almeno dieci serie.

### 5.2 Da una schermata a un'altra: LINKS

![La pagina LINKS](../images/links.png)

*LINKS: la prima schermata ne apre altre tre.*

1. Trascina un tipo di schermata dalla tavolozza per aggiungere una schermata.
2. Tira il punto arancione di una schermata su un'altra: si crea un collegamento.
3. Fai clic sul collegamento per dargli un nome e per scegliere il pulsante che lo apre.

### 5.3 Che cosa succede: FUNCTIONS

![La pagina FUNCTIONS](../images/functions.png)

*FUNCTIONS: un evento, poi i passi. La condizione ha due percorsi, "yes" e "no".*

1. Fai clic su **NEW FUNCTION** e dalle un nome, per esempio `SaveCustomer`.
2. Trascina i passi dalla tavolozza e collegali, dal punto arancione al passo successivo.
3. Per ogni passo, scegli a destra l'oggetto che usa e scrivi il dettaglio.
4. Dopo una **Condition**, chiama i collegamenti `yes` e `no`.
5. Quando nessun passo è adatto, usa **Instruction** e descrivilo con parole tue.

L'elenco sopra il disegno contiene tutte le funzioni del progetto, e **DELETE FUNCTION** elimina quella scelta. DESIGN e LINKS hanno lo stesso elenco per le schermate e i collegamenti.

### 5.4 I dati: DATA

![La pagina DATA](../images/data.png)

*DATA: un database SQLite e le sue tabelle.*

Trascina un tipo di archiviazione nell'area, poi descrivi una tabella su ogni riga:

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

I tipi sono integer (intero), real (decimale), text (testo), boolean (sì o no) e date (data). **CREATE THE FILE** scrive il database SQLite, o il file JSON, CSV o XML. Non sostituisce mai un file esistente.

L'editor delle tabelle è al centro della pagina:

| Pulsante | Che cosa fa |
| --- | --- |
| STRUCTURE | Le tabelle e i loro campi. |
| CONTENT | Le righe del file: leggere, aggiungere, modificare, eliminare. |
| SQL | I comandi che creano le tabelle, e i tuoi comandi. |
| READ THE FILE | Porta le tabelle del file nel disegno. |
| UPDATE THE FILE | Adegua il database al disegno. Le sue righe restano, e prima viene fatta una copia. |
| WIDE VIEW | Nasconde o mostra i pannelli accanto all'editor. |

![L'editor delle righe](../images/data-content.png)

*CONTENT: le righe di una tabella, modificate sul posto.*

Nel testo di una tabella, queste parole possono seguire il tipo di un campo: `key` (chiave), `required` (richiesto), `unique` (unico), `default` con un valore, e `references` con un'altra tabella e il suo campo:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

Non scrivere mai una password qui, né in una richiesta: questi testi non sono cifrati, e il disegno va su GitHub con il progetto.

Un progetto può avere più database: fai clic su **NEW DATABASE**. Un campo può puntare a una tabella di un altro database, e una riga che comincia con `index` accelera la ricerca con questi campi:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

Il database garantisce da solo un legame dentro un file. Per un legame tra due database, è il programma a controllare. **VIEWER** disegna tutti i database, le loro tabelle, i loro indici e i loro legami. **CREATE ITS SCREENS** crea l'elenco, il modulo e le funzioni delle tabelle che non ne hanno ancora.

![VIEWER](../images/viewer.png)

*VIEWER: le tabelle dei database e i legami tra di esse.*

### 5.5 Un modello o un agente

- **MODELS**: una procedura guidata (Scenario, Data, Train, Evaluate, Use) che addestra un piccolo modello sul tuo computer: generazione di testi, classificazione di testi, domande e risposte, previsione di un numero o gruppi di testi. Usa anche i modelli di Ollama e 24 micro modelli di Microsoft e di altre aziende, riaddestra un modello e combina più modelli in uno solo.
- **Micro models**: un elenco offre 24 piccoli modelli di Microsoft, Google, Meta, IBM e altri, che un computer comune esegue con Ollama. **OPEN ITS PAGE** e **OPEN IT IN OLLAMA** aprono i loro link. Un ruolo e qualche esempio ne fanno uno specialista.
- **TRAIN AGAIN OR CHANGE**: un modello impara nuovi dati e conserva ciò che sa. Il risultato confronta le due versioni sugli stessi dati.
- **CARD**: ogni modello ha le sue etichette, le sue versioni, la sua qualità misurata e le istruzioni d'uso.
- **PLUG IT IN A SCREEN** e **TOOL OF THE AGENTS**: il modello diventa un plug con la sua schermata, o uno strumento che gli agenti del programma chiamano.
- **Combined model**: metti i modelli in un'area di disegno e collega i loro riquadri. La risposta di uno va al successivo, una parola su un collegamento sceglie la strada, e **VOTE** conserva la risposta più frequente. Il risultato è un solo modello.
- **AGENTS** aggiunge un agente IA. Scegli **Assistant** o **Researcher** in **Start from**, cambia le sue istruzioni e i suoi limiti, poi aggiungilo.

![MODELS](../images/combine.png)

*MODELS: più modelli combinati in uno solo.*

Un agente Claude è fatturato a ogni uso, con una chiave nella variabile `ANTHROPIC_API_KEY`. Un agente Ollama funziona sul tuo computer senza alcun costo.

### 5.6 Proprietà e azioni

Le proprietà preparano il lavoro prima che Claude Code scriva il codice, e lui le rispetta. Il pulsante **ACTIONS**, sopra le proprietà, fa subito i lavori comuni, senza Claude Code. Alcuni esempi:

| Oggetto | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Schermata | **Title** (Titolo), **Color theme** (Tema dei colori), **First screen** (Prima schermata), **Sign-in required** (Accesso obbligatorio) | **DUPLICATE** (DUPLICA), **ADD A SCREEN OPENED BY THIS ONE** (AGGIUNGI UNA SCHERMATA APERTA DA QUESTA), **WRITE THIS SCREEN WITH AI** (SCRIVI QUESTA SCHERMATA CON L'IA) |
| Plug | **Data shown** (Dato mostrato), **Required** (Richiesto), **Format to check** (Formato da controllare), **Text color** (Colore del testo), **Keyboard shortcut** (Scorciatoia da tastiera) | **DUPLICATE** (DUPLICA), **CENTER** (CENTRA), **FULL WIDTH** (TUTTA LA LARGHEZZA), **ADD ITS FUNCTION** (AGGIUNGI LA SUA FUNZIONE) |
| Collegamento | **How it opens** (Come si apre), **Transition** (Transizione), **Only when** (Solo quando) | **REVERSE** (INVERTI), **ADD THE LINK BACK** (AGGIUNGI IL COLLEGAMENTO DI RITORNO), **ADD THE BUTTON THAT OPENS IT** (AGGIUNGI IL PULSANTE CHE LA APRE) |
| Funzione e passo | **When it runs** (Quando si esegue), **Keep the result as** (Conserva il risultato come), **If it fails** (Se fallisce), **Number of tries** (Numero di tentativi) | **DUPLICATE** (DUPLICA), **ADD THE NEXT STEP** (AGGIUNGI IL PASSO SUCCESSIVO), **INSERT A STEP** (INSERISCI UN PASSO), **ARRANGE THE STEPS** (ORDINA I PASSI) |
| Dati | **First rows to add** (Prime righe da aggiungere), **Back up** (Copia di sicurezza), **Encrypted connection** (Connessione cifrata) | **DUPLICATE** (DUPLICA) |

### 5.7 Provare e definire

- **VIEW SCREEN**, **VIEW PAGE** o **VIEW PROCESS**, in basso a destra, apre l'anteprima dal vivo: i pulsanti, gli elenchi e le funzioni lavorano con righe di esempio in memoria. Nulla viene scritto sul disco, e l'anteprima segue le tue modifiche.
- **Start with**, in basso, sceglie la prima schermata del programma. **RUN** la apre per prima.
- **VIEW**, sopra l'albero, mostra la gerarchia del programma dalla sua prima schermata: che cosa apre che cosa, e le funzioni di ogni parte.
- **DEFINITION**, in basso a destra, o un doppio clic o un clic destro su un oggetto, apre la finestra con tutte le sue proprietà, i legami e le azioni.
- In **LINKS**, il pannello elenca le azioni del programma: la schermata, che cosa avvia l'azione, l'azione e la schermata che si apre. Una piccola etichetta su ogni legame dice la stessa cosa.
- Lascia il puntatore due secondi su un'azione per leggere che cosa fa, e su un insieme di schermate pronte per vedere la sua immagine.
- La riga in basso propone il passo successivo, con un pulsante che lo esegue.

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*L'anteprima dal vivo: il programma funziona prima che il suo codice sia scritto.*

### 5.8 Colori

Il pulsante **COLORS** (COLORI) di DESIGN cambia i colori delle schermate e delle pagine web, in SIMPLE e in EXPERT:

- Scegli un tema: chiaro, notte, oceano, foresta, tramonto, rosa, viola, sabbia, ardesia o alto contrasto.
- Oppure scegli tu il colore dello sfondo, dei testi e dei pulsanti. **On every screen** (su ogni schermata) cambia tutto il programma in una volta.
- Un plug ha il proprio colore del testo (**Text color**) e dello sfondo (**Background color**) nelle sue proprietà. **USE THESE COLORS EVERYWHERE** li dà agli altri dello stesso tipo.

![DESIGN](../images/colors.png)

*DESIGN con i colori Oceano.*

Un testo senza un colore proprio resta leggibile: MCPSoftMaker ne sceglie uno scuro o chiaro secondo lo sfondo. L'anteprima e il programma scritto da MCPSoftMaker usano gli stessi colori.

### 5.9 Un dispositivo o una mappa

Per leggere una scheda come un Arduino via USB:

1. In DESIGN metti **SerialConnection**, **SensorGauge** e **SerialMonitor**. Oppure fai clic su **ADD READY-MADE SCREENS** e prendi **Sensor station** (Stazione di sensori) in Science.
2. In FUNCTIONS, il passo **Read sensor value** prende il numero dopo un nome: `temp` nella riga `temp=21.5`.
3. Fai clic su **VIEW SCREEN**: l'anteprima usa un dispositivo simulato. Nel programma finito, scegli la porta della tua scheda, o **Simulator**.

![VIEW SCREEN](../images/devices-preview.png)

*L'esempio SensorStation nell'anteprima, con un dispositivo simulato. Mappa: © OpenStreetMap contributors.*

Per mostrare dei luoghi su una mappa, dai a **MapView** una tabella con latitudine, longitudine e nome. L'insieme pronto **Places on a map** (Luoghi su una mappa), in Administration, lo fa per te.

![VIEW SCREEN](../images/map-preview.png)

*L'esempio PlacesMap. Mappa: © OpenStreetMap contributors.*

## 6. Far scrivere il programma a Claude Code

![La pagina CODE AGENT](../images/claude-code.png)

*CODE AGENT: la tua richiesta, poi la risposta.*

1. Apri **CODE AGENT**.
2. Fai clic su **WHOLE DESIGN** per chiedere tutto il programma, o scrivi una richiesta più piccola, come: "Write the function Checkout and its tests".
3. Fai clic su **GENERATE**. Claude Code legge il disegno, scrive i file, compila e prova.
4. Leggi la sua risposta: dice che cosa funziona e che cosa resta da fare.
5. Apri **RUN** e prova il programma (capitolo 7).

Consigli:

- Chiedi una funzione alla volta. Il risultato è più facile da controllare, e costa meno.
- Di' che cosa ti aspetti: "Un nome vuoto deve essere rifiutato con un messaggio".
- **STOP** termina il lavoro. I file già scritti sono conservati.
- Leggi il codice prima di pubblicarlo.

Claude Code può modificare i file del progetto ed eseguire i suoi comandi di compilazione, di test e di pacchetti. Ogni altro comando è rifiutato. Usa il tuo account Claude e i suoi limiti.

### Scegliere l'agente

L'elenco **Agent that writes the code** (Agente che scrive il codice), a sinistra di ogni pagina, sceglie l'agente. Puoi cambiarlo in ogni momento: il design e il codice restano, e l'agente successivo continua da lì.

Alcuni agenti possono lavorare solo se hanno il permesso di eseguire qualsiasi comando senza chiedere. MCPSoftMaker non li avvia finché non spunti la casella che lo permette. Fallo solo in un progetto che puoi recuperare con Git.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen e Kimi si usano anche come pagine web. Non possono leggere la tua cartella: MCPSoftMaker copia la richiesta e il design, tu li incolli nella pagina, poi metti i file della risposta nella cartella del codice sorgente.

Gli altri agenti sono avviati come indicava la documentazione dei loro produttori nel dicembre 2026, e possono cambiare.

La tabella degli agenti, con la loro installazione, è nel capitolo 11 della [guida di riferimento](Guide.md).

### Senza Claude Code

Per un progetto C#, **RUN** scrive il programma dal disegno prima di avviarlo, e **WRITE THE PROGRAM** lo fa in qualsiasi momento. Non servono né IA né account. Funziona con Avalonia (computer e mobile), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers e FastEndpoints, e con SQLite, JSON e CSV.

| Cartella | Contenuto |
| --- | --- |
| `src/<Name>/Designed` | Ciò che MCPSoftMaker scrive: tabelle, schermate, legami, funzioni, route. Viene riscritto dopo ogni modifica del disegno. Un file che modifichi qui resta come lo lasci |
| `src/<Name>/Custom` | Ciò che è tuo: chi può accedere, plug speciali, passi speciali. Viene scritto una volta, poi mai modificato |
| `tests/<Name>.Tests/DesignTests.cs` | I test del disegno |

L'elenco sotto i pulsanti dice che cosa resta da completare, con il file. Una condizione o un calcolo deve essere una formula, come `Stock > 0` o `Price * Quantity`: una frase diventa una domanda all'utente. Tutto ciò che richiede un accesso o un ruolo resta chiuso finché non hai scritto chi ha il diritto in `AppRights.cs`. Per gli altri linguaggi, per .NET MAUI e Blazor WebAssembly, e per i file XML e i server di database, usa Claude Code o il tuo editor.

**Anche Python.** Lo stesso funziona con Tkinter, Flask, Bottle e FastAPI (pagine o rotte), con il Python del computer (3.10 o successivo). Le cartelle sono allora `app/designed` e `app/custom`, e i test sono in `tests/test_designed.py`.

Il programma segue anche queste proprietà: **First rows to add**, **Value at the start**, **Started by Enter** e **Keyboard shortcut**.

## 7. Avviare, provare e finalizzare

![La pagina RUN](../images/run.png)

*RUN: i test di un'API web sono riusciti.*

Puoi aprire **RUN** in qualsiasi momento, dal primo minuto del progetto.

| Pulsante | Che cosa fa |
| --- | --- |
| RUN | Compila e avvia il programma. La prima volta installa anche i pacchetti di un progetto Python o Node.js, dentro la sua cartella |
| TEST | Esegue i test automatici |
| STOP | Termina il programma. Chiudere la sua finestra fa lo stesso |
| PACKAGE | Crea gli installatori del programma per Windows, Linux e macOS |
| OPEN IN BROWSER | Appare quando un programma web è pronto |
| ASK AI TO FIX | Appare dopo un errore. Prepara una richiesta con la fine dell'output: leggila, poi fai clic su GENERATE |

Se il progetto ha un server API REST, l'elenco a sinistra di **RUN** sceglie che cosa avviare.

Mentre un programma è in esecuzione, il suo spazio di lavoro resta aperto: fermalo prima di aprire un'altra pagina.

### Finalizza

Quando il programma è pronto:

1. Inserisci una **versione**, come `1.0`, e le sue novità.
2. Fai clic su **FINALIZE**. Prima si eseguono i test: se uno fallisce, nulla è finalizzato.
3. Il programma appare in **APPLICATIONS** (capitolo 9).

Se avete chiesto l'offuscamento o l'anti-manomissione, un programma C# è irrobustito qui: le sue stringhe sono nascoste su una copia, così il vostro sorgente non è mai modificato, e il programma finito rifiuta di essere eseguito sotto un debugger ed è sigillato con il proprio hash.

Un'applicazione per telefono non può essere finalizzata, perché funziona su un telefono. La PWA e la versione per computer di un'applicazione mobile Avalonia possono esserlo.

### Lo stesso programma in un altro linguaggio

Il primo elenco di **RUN** contiene tutti i framework che fanno lo stesso tipo di programma, quello del progetto per primo. Per una finestra C#, scegli per esempio **Python - Tkinter**, poi fai clic su **RUN**: il programma viene scritto, compilato e avviato in `versions/<framework>`. Il disegno e i dati sono gli stessi, e il primo programma non cambia.

![RUN](../images/run-language.png)

*RUN: lo stesso disegno, pronto a partire in Python.*

MCPSoftMaker scrive tutto il programma in C# e in Python, con i framework elencati nel capitolo 6. Per gli altri scrive i primi file, e **WRITE WITH AI** prepara la richiesta. **FINALIZE** agisce solo sul linguaggio del progetto.

### Dare il programma ad altre persone: PACKAGE

**PACKAGE**, a destra di **STOP**, crea gli installatori. Hanno le stesse pagine dell'installatore di MCPSoftMaker, in undici lingue: installare, riparare e disinstallare.

![PACKAGE](../images/package.png)

*PACKAGE: i sistemi, i testi dell'installatore e la firma.*

1. Scegli **WINDOWS**, **LINUX**, **MACOS** o tutti e tre.
2. Controlla il nome, la versione, l'editore, l'avviso da accettare e l'icona.
3. Scegli una firma se hai un certificato, poi fai clic su **CREATE**. I test non si eseguono, a meno che tu non spunti **Run the tests of the program first**. Nessuna finestra di console appare durante l'installazione né all'avvio del programma. Per un programma C#, spunta **Encrypt the strings in the source code** per cifrare i testi del programma (AES-256-GCM). Avviene su una copia: il tuo codice sorgente non cambia. Le costanti, gli attributi e i testi composti (`$"…"`) restano leggibili.

| Programma | Sistemi | Che cosa serve al suo utente |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF e Windows Forms: solo Windows) | Niente |
| Python | Windows, Linux, macOS | Python 3.10 o successivo, e Internet al primo avvio per i pacchetti |
| Rust | Il sistema del tuo computer | Niente |
| Altri linguaggi, telefoni | Nessuno | Scegli C# o Python in RUN: il disegno è lo stesso |

Gli installatori e il loro `SHA256SUMS` sono in `dist/installers` del progetto, o nella cartella che scegli. I tuoi dati, i tuoi file `.env` e i test non vi sono inclusi. Un programma installato tiene i dati nella cartella del suo utente, e la disinstallazione non li elimina. Per creare un installatore serve l'SDK .NET, anche per un programma Python.

**Firma.** Su Windows, un certificato del computer (anche di una carta o di un servizio online come SimplySign) o un file PFX firma il programma e il suo installatore, con una marca temporale. La password non viene mai salvata. Per Linux, GnuPG scrive una firma accanto all'installatore. Per macOS, la firma si fa solo su un Mac.

## 8. Gestire i tuoi progetti

![La pagina PROJECTS](../images/projects.png)

*PROJECTS: ogni progetto del database, con il suo stato.*

Fai clic su **PROJECTS**, poi scegli un progetto. La casella di ricerca trova un nome, un gruppo, un framework o uno stato.

| Pulsante | Che cosa fa | Che cosa non fa |
| --- | --- | --- |
| OPEN | Apre lo spazio di lavoro. Anche un doppio clic lo fa |  |
| DUPLICATE | Copia il disegno e i file in una nuova cartella, accanto all'originale | La copia non ha un repository GitHub |
| RENAME | Cambia il nome in MCPSoftMaker | La cartella e i nomi nel codice restano gli stessi |
| EXPORT | Scrive un solo file `.softmaker` con il disegno e il codice sorgente | I segreti e i file che Git ignora sono esclusi |
| EXPORT DESIGN ONLY | Scrive un piccolo file senza il codice sorgente |  |
| REMOVE | Elimina il progetto dal database, con il suo programma finalizzato | I file del progetto e GitHub non sono toccati |
| DELETE | Elimina per sempre il disegno, la cartella del progetto e il suo repository su GitHub, dopo una conferma | Nulla può riportarli indietro. Per eliminare il repository, il tuo accesso a GitHub deve avere il diritto `delete_repo`; altrimenti si apre la pagina del repository |

| Stato | Significato |
| --- | --- |
| IN PROGRESS | Ci stai lavorando |
| LOCKED | Il suo disegno non può essere cambiato. UNLOCK è nel suo spazio di lavoro |
| FINALIZED 1.0 | Questa versione è in APPLICATIONS |
| FOLDER MISSING | La sua cartella è stata spostata o eliminata. Puoi ancora esportarne il disegno, o rimuoverlo |

### Dare un progetto a qualcuno

1. Scegli il progetto e fai clic su **EXPORT**. La barra in basso elenca i file esclusi perché possono contenere segreti.
2. Invia il file `.softmaker`.
3. L'altra persona fa clic su **PROJECTS**, **IMPORT A PROJECT**, sceglie il file, poi un nome.

Un progetto contiene codice che funziona sul tuo computer. Importa ed esegui solo i progetti di persone di cui ti fidi, e leggi **CLAUDE TOOLS** quando la barra in basso ti dice che il progetto contiene hook o server MCP.

### Importare un programma fatto fuori da MCPSoftMaker

1. In **PROJECTS** fai clic su **IMPORT A PROGRAM** e scegli la sua cartella.
2. MCPSoftMaker riconosce il linguaggio e il framework, e dice se il programma è compatibile. Controlla il framework, poi conferma.
3. Il programma viene copiato in un nuovo progetto. Il suo codice è letto, mai eseguito, e il disegno viene compilato: le schermate in **DESIGN**, i collegamenti in **LINKS**, le funzioni in **FUNCTIONS**, le tabelle in **DATA** e i modelli in **MODELS**.
4. Controlla il disegno e modificalo. **WHOLE DESIGN**, in **CODE AGENT**, lo invia poi all'agente.

Una parte non riconosciuta resta nel codice: disegnala in **DESIGN**, o chiedi all'agente.

### Fare un backup

Usa **EXPORT** su un progetto prima di una grande modifica o prima di rimuoverlo. Per salvare tutto, copia anche la cartella dei dati (capitolo 2.7) mentre MCPSoftMaker è chiuso.

## 9. Usare le tue applicazioni

![La pagina APPLICATIONS](../images/applications.png)

*APPLICATIONS: un'API web è in esecuzione.*

Fai clic su **APPLICATIONS**. L'elenco mostra ogni programma finalizzato, la sua versione, le sue note e l'ultimo avvio.

| Pulsante | Che cosa fa |
| --- | --- |
| LAUNCH | Avvia il programma. Un programma con una finestra si apre da solo e resta aperto quando MCPSoftMaker si chiude |
| STOP | Lo chiude |
| OPEN IN BROWSER | Apre la pagina di un programma web |
| OPEN WORKSPACE | Va al suo disegno |
| NEW VERSION | Apre RUN, dove FINALIZE sostituisce questa versione |
| REMOVE | Lo toglie dall'elenco. Il progetto è conservato |

- Un programma web si ferma quando chiudi MCPSoftMaker.
- Due programmi web C# o Rust possono funzionare insieme: il secondo riceve da solo un'altra porta.
- I file che un programma C# o Rust ha scritto nella propria cartella sono conservati quando finalizzi una nuova versione. **REMOVE** li elimina.
- Un programma Python, Node.js o Java si avvia dalla cartella del suo progetto: non spostare questa cartella.

## 10. Lavorare da una conversazione con Claude

Quando MCPSoftMaker è collegato a Claude Code (capitolo 2.5), chiedi con parole tue. La finestra aperta mostra ogni modifica entro due secondi.

| Tu dici | Che cosa succede |
| --- | --- |
| "Apri MCPSoftMaker" | La finestra si apre |
| "Quali esempi di MCPSoftMaker riguardano la finanza?" | Claude legge l'elenco |
| "Importa l'esempio BankApi in C:\Projects come MyBank" | Il progetto è creato |
| "Crea un progetto WPF chiamato Shop con uno spazio di lavoro per le vendite" | Il progetto e le sue schermate sono creati |
| "Aggiungi un database SQLite con clienti e ordini" | I dati appaiono in DATA |
| "Duplica Shop come ShopTest", "Esporta Shop in D:\Backup\shop.softmaker" | Il progetto è copiato o esportato |
| "/softmaker work", nel repository GBNEWS | Claude esegue le richieste che hai lasciato con LEAVE FOR THE AGENT |

## 11. Inviare il tuo progetto a GitHub

1. Crea un repository vuoto su GitHub.
2. Inserisci il suo indirizzo in **NEW PROJECT**.
3. Fai clic su **SYNCHRONIZE**: le tue modifiche sono registrate, quelle di GitHub sono ricevute, poi le tue sono inviate. Senza repository, si registra solo una versione locale.

Se le stesse righe sono cambiate da entrambe le parti, lo scambio è annullato e nulla va perso. Risolvi il conflitto nel tuo editor, poi sincronizza di nuovo.

## 12. Risolvere un problema

| Messaggio o situazione | Soluzione |
| --- | --- |
| Close MCPSoftMaker... before installing<br>Chiudi MCPSoftMaker... prima di installare | Chiudi la finestra e le sessioni di Claude Code che lo usano |
| Claude Code was not found<br>Claude Code non è stato trovato | Installa Claude Code o la sua estensione per Visual Studio Code, poi effettua l'accesso |
| Python, npm, Maven or Rust was not found<br>Python, npm, Maven o Rust non è stato trovato | Installa lo strumento del linguaggio (capitolo 2.1), poi riavvia MCPSoftMaker |
| No example was found<br>Nessun esempio è stato trovato | Installa di nuovo: gli esempi sono copiati accanto al programma |
| The project folder is not empty<br>La cartella del progetto non è vuota | Scegli un altro nome o un'altra cartella |
| A project is already named...<br>Un progetto si chiama già... | Scegli un altro nome, o rinomina il primo in PROJECTS |
| The workspace is locked<br>Lo spazio di lavoro è bloccato | Fai clic su UNLOCK nella sua intestazione |
| RUN: a port or an address is already in use<br>RUN: una porta o un indirizzo è già in uso | Un altro programma lo usa. Fermalo, in APPLICATIONS o nella sua finestra |
| RUN: the build fails<br>RUN: la compilazione fallisce | Fai clic su ASK AI TO FIX, o apri l'editor |
| A test fails, the application was not finalized<br>Un test fallisce, l'applicazione non è stata finalizzata | Correggi il programma, poi finalizza di nuovo |
| The previous version is still running<br>La versione precedente è ancora in esecuzione | Chiudi il programma, poi finalizza di nuovo |
| The package is damaged, or was not exported by MCPSoftMaker<br>Il pacchetto è danneggiato, o non è stato esportato da MCPSoftMaker | Esporta di nuovo il progetto: il file può essere stato troncato durante il trasferimento |
| This package was made by a newer version<br>Questo pacchetto è stato creato da una versione più recente | Aggiorna MCPSoftMaker (capitolo 2.6) |
| Git asks for a name and an e-mail<br>Git chiede un nome e un'e-mail | Vedi il capitolo 2.1 |
| An Ollama model does not answer<br>Un modello Ollama non risponde | Avvia Ollama e scarica il modello, per esempio `ollama pull llama3.2` |
| A Claude agent does not start<br>Un agente Claude non si avvia | Imposta `ANTHROPIC_API_KEY`, poi avvia di nuovo il programma |
| The build runs out of memory<br>La compilazione esaurisce la memoria | Chiudi altri programmi |

## 13. Buone abitudini

- Prova il programma in **RUN** dopo ogni richiesta a Claude Code.
- Usa **DUPLICATE** su un progetto prima di tentare una grande modifica.
- Tieni i segreti in variabili d'ambiente, mai in un disegno, in una richiesta o nel codice.
- Aggiungi un accesso con password e HTTPS prima di pubblicare un programma web per altre persone.
- Un'IA può sbagliare: controlla i risultati che contano.
