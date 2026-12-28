# MCPSoftMaker: guida di riferimento

[English](../Guide.md) | [Français](../fr/Guide.md) | [Deutsch](../de/Guide.md) | **Italiano** | [Español](../es/Guide.md) | [Português](../pt/Guide.md) | [中文](../zh/Guide.md) | [日本語](../ja/Guide.md) | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> L'interfaccia e i documenti inglesi sono il riferimento: le traduzioni sono state scritte da Claude e non sono state verificate da persone madrelingua.

La descrizione di MCPSoftMaker: ogni pagina e opzione, come funziona dentro, i suoi file, i suoi formati e i suoi limiti. Per installarlo e imparare a usarlo passo per passo, leggi la [guida per l'utente](UserGuide.md).

![Uno spazio di lavoro](design.png)

*Uno spazio di lavoro: i progetti e le pagine a sinistra, poi l'albero, la tavolozza, l'area di disegno e le proprietà.*

## 1. Panoramica

MCPSoftMaker è due programmi in uno:

Scrivi ciò che il programma gestisce, guarda le sue schermate mentre scrivi, provale, poi fai clic su RUN. MCPSoftMaker scrive da solo il codice sorgente per i framework C#; Claude Code, o tu, potete scrivere il resto o andare oltre.

- un'**applicazione desktop**, in cui disegni un programma con uno schermo visivo;
- un **server MCP** per Claude Code, avviato con `--mcp`, con cui Claude legge e modifica gli stessi disegni.

Entrambi lavorano sullo stesso database SQLite. La finestra cerca le modifiche e mostra entro due secondi che cosa ha fatto Claude.

### Dal disegno al programma

1. **Creare** o **importare**: MCPSoftMaker scrive un vero progetto sul disco, con un piccolo programma che si avvia, e un repository Git.
2. **Disegnare**: schermate, collegamenti, funzioni e dati sono salvati nel database.
3. **Descrivere**: il disegno è scritto anche come testo in `.softmaker/DESIGN.md`, dentro il progetto.
4. **Generare**: Claude Code legge questo file e scrive il codice sorgente.
5. **Avviare e provare**: il programma si avvia dalla pagina RUN, in qualsiasi momento.
6. **Finalizzare**: il programma è provato, compilato e aggiunto ad APPLICATIONS.
7. **Esportare**: il progetto diventa un solo file, da conservare o da condividere.

Il progetto non dipende mai da MCPSoftMaker: è un progetto normale, con il proprio README e i propri comandi.

### Le pagine

| Luogo | Pagina | Scopo |
| --- | --- | --- |
| Sinistra | NEW PROJECT | Crea un progetto |
| Sinistra | PROJECTS | Apre, duplica, rinomina, esporta, importa e rimuove i progetti |
| Sinistra | EXAMPLES | Importa un progetto pronto |
| Sinistra | APPLICATIONS | Avvia e gestisce i programmi finalizzati |
| Spazio di lavoro | DESIGN | Colloca i plug su una schermata |
| Spazio di lavoro | LINKS | Collega le schermate, le pagine o le risorse |
| Spazio di lavoro | FUNCTIONS | Descrive che cosa succede, passo per passo |
| Spazio di lavoro | DATA | Descrive database e file |
| Spazio di lavoro | MODELS | Crea un piccolo modello linguistico o ne usa uno grande |
| Spazio di lavoro | AGENTS | Aggiunge agenti IA al programma |
| Spazio di lavoro | CLAUDE TOOLS | Dà strumenti a Claude Code per questo progetto |
| Spazio di lavoro | CODE AGENT | Fa scrivere il programma |
| Spazio di lavoro | RUN | Avvia, prova e finalizza il programma |

Una pagina che lavora resta al suo posto: MCPSoftMaker ti chiede di fermare il lavoro, o di aspettare, prima di aprire un'altra pagina.

## 2. Lo spazio di lavoro

| Area | Scopo |
| --- | --- |
| Elenco a sinistra | I progetti, filtrati per gruppo |
| Barra nera | Le schede |
| Intestazione | Numero, gruppo, nome, framework e cartella, poi OPEN EDITOR, SOURCE FOLDER, SYNCHRONIZE e LOCK |
| EASY, SIMPLE, EXPERT | La vista: guidata per un principiante, solo ciò che serve a un piccolo programma, o tutto. In alto a destra |
| EASY ASSISTANCE | Apre l'assistente della pagina: una domanda alla volta, con esempi e l'aiuto di un'IA (solo nella vista EASY) |
| Elenco delle lingue | La lingua dell'interfaccia, in alto a destra |
| PROJECT | L'albero di tutto il progetto. Un clic apre l'oggetto nella scheda giusta |
| PALETTE | Ciò che puoi trascinare nell'area di disegno. L'elenco in alto sceglie un settore. Trascina il suo bordo destro per allargarla e leggere i nomi lunghi. Ogni settore ha almeno otto plug o passi |
| Elenco sopra il disegno | Sceglie una schermata in DESIGN, un collegamento in LINKS o una funzione in FUNCTIONS. Accanto, DELETE SCREEN, DELETE LINK o DELETE FUNCTION elimina l'oggetto scelto |
| Show the links<br>Mostra i link | Mostra o nasconde le linee tra i plug in DESIGN |
| PROPERTIES | Le impostazioni dell'oggetto scelto. Un valore è salvato quando lasci il campo o premi Invio. L'elenco sopra sceglie un plug della schermata, e ACTIONS fa i lavori comuni |
| Elenco sopra le proprietà | Gli oggetti della pagina aperta: i plug della schermata, gli oggetti del collegamento, i passi della funzione, i dati o i modelli. Le proprietà e le azioni seguono la tua scelta. È in DESIGN, LINKS, FUNCTIONS, DATA e MODELS |
| Barra in basso | Il risultato dell'ultima azione, o il motivo di un rifiuto |

Scegli il nome del progetto, in cima all'albero, per cambiare il gruppo e la descrizione, mostrare la griglia, chiedere una conferma prima di ogni eliminazione, o sincronizzare dopo ogni generazione.

**LOCK** rifiuta ogni modifica del disegno, anche da parte di Claude.

### La lingua dell'interfaccia

L'interfaccia si avvia in inglese. L'elenco in alto a destra la cambia subito in francese, tedesco, italiano, spagnolo, portoghese, cinese, giapponese, arabo, russo o hindi. La scelta è conservata per la prossima volta.

Una traduzione prende il posto del suo testo inglese, ed è scritta un po' più piccola quando è più lunga: ogni pagina conserva la stessa disposizione in tutte le lingue.

Ciò che scrivi, il contenuto degli esempi, i disegni nel database, le risposte del server MCP e l'output dei programmi non sono tradotti.

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| Campo | Regola |
| --- | --- |
| Name<br>Nome | Da 2 a 50 lettere, cifre, "-" o "_", che comincia con una lettera. Alcuni nomi, come System, sono riservati. Diventa il nome della cartella e del codice |
| Description<br>Descrizione | Testo libero, letto da Claude Code |
| Workspace group<br>Gruppo di spazi di lavoro | Ordina l'elenco a sinistra |
| Author, Project license<br>Autore, licenza del progetto | MIT, Proprietary (proprietaria) o None (nessuna). Le prime due scrivono un file LICENSE |
| Local folder<br>Cartella locale | Il progetto riceve la propria cartella al suo interno. Una cartella che contiene qualcosa è rifiutata |
| GitHub repository<br>Repository GitHub | Facoltativo. Deve esistere. Se contiene già un programma, i suoi file sono conservati |
| Screen system<br>Sistema di schermate | Finestre indipendenti, MDI o spazi di lavoro per un'applicazione desktop; schermate una sull'altra, o schede in basso, per un telefono |
| Main data storage<br>Archiviazione principale dei dati | SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV or XML |
| Optional components<br>Componenti facoltativi | Librerie che Claude Code aggiunge quando scrive il programma. "Free only" nasconde quelle a pagamento. Lascia il puntatore su un componente per leggere a cosa serve |
| Security<br>Sicurezza | La libreria di sicurezza fatta in casa, e per C# l'offuscamento delle stringhe e la protezione anti-manomissione |
| Editor | Visual Studio Code, Cursor, Visual Studio o Rider, trovato sul computer. Le estensioni del linguaggio sono installate nei primi due |

### Creazione rapida

In **What does the program manage?** scrivi una cosa per riga, poi i suoi campi, o scegli un esempio nell'elenco. Le schermate appaiono subito a destra:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker indovina i tipi e i legami dai nomi: *Date* è una data, e *Customer* in *Orders* punta a *Customers*. Un tipo può seguire un nome, come `Grade real`. Crea le tabelle, un menu, un elenco e un modulo per ogni tabella, e le funzioni che cercano, salvano ed eliminano; per un'API web, le route. In un progetto già esistente, usa **QUICK CREATION** in **DESIGN**.

### Che cosa viene scritto

| File | Contenuto |
| --- | --- |
| `src/<Name>` | Il codice sorgente (`app` in Python, `src` in TypeScript, Java e Rust) |
| `tests` | I test automatici, se scelti |
| `README.md` | I comandi per avviare e provare il programma |
| `.gitignore`, `.gitattributes`, `.editorconfig` | Le impostazioni di Git e degli editor |
| `.github/workflows` | La compilazione su GitHub, se scelta |
| `Dockerfile` | Per un server, se scelto |
| `.softmaker/DESIGN.md` | Il disegno come testo |

La prima versione è registrata subito in Git.

### Parti in C# aggiunte a un progetto

| Progetto | Contenuto |
| --- | --- |
| `<Name>.Models` | I modelli addestrati e i client Ollama, senza alcun pacchetto |
| `<Name>.Agents`, `<Name>.AgentApp` | Gli agenti IA, e un programma per avviarli in un terminale |
| `<Name>.Api` | Il server REST per le altre due |
| `<Name>.Security` | La libreria di sicurezza fatta in casa: cifrari, TCP e l'ML-KEM post-quantistico, senza alcun pacchetto |

Un programma C# le usa direttamente. Un programma Python, TypeScript, Java o Rust le usa tramite il server REST. La libreria di sicurezza è scritta anche per Rust, come modulo `security` nel progetto.

## 4. DESIGN

![Una schermata mobile](../images/mobile.png)

*DESIGN: un'applicazione mobile, con i plug di un telefono.*

Un **plug** è un controllo di una schermata, o una richiesta di un'API web.

Nella tavolozza, ogni plug, passo e tipo porta una piccola icona che ricorda che cosa fa; l'icona è omessa dove renderebbe illeggibile l'etichetta.

| Azione | Come |
| --- | --- |
| Aggiungere | Trascinalo dalla tavolozza, fai doppio clic su di esso, o premi Invio |
| Spostare | Mouse, o tasti freccia. Le posizioni seguono una griglia |
| Cambiare le dimensioni | Tira il quadrato in basso a destra |
| Eliminare | Tasto Canc, o DELETE |
| Collegare due plug | Tira il punto arancione del primo sul secondo. Si crea una funzione con entrambi |
| Aggiungere un intero settore | ADD READY-MADE SCREENS: le schermate, i loro collegamenti e le loro funzioni. Ognuno dei dodici settori ha almeno dieci serie. |

| Tipo di progetto | Tipi di schermate |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| API web | Resource |
| Mobile application | Screen, Tab, Modal |

Il **nome** di un plug diventa un nome nel codice: lettere, cifre e "_", che comincia con una lettera, una sola volta per schermata. Il **testo** è ciò che l'utente vede: per una tabella, le colonne separate da "|"; per una richiesta, la sua route. **Che cosa fa** è l'istruzione per Claude Code.

I nomi dei plug di ogni settore sono nell'appendice B.

### Proprietà e azioni

Le proprietà preparano il lavoro prima che Claude Code scriva il codice, e lui le rispetta. Il pulsante **ACTIONS**, sopra le proprietà, fa subito i lavori comuni, senza Claude Code. Alcuni esempi:

| Oggetto | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Schermata | **Title** (Titolo), **Color theme** (Tema dei colori), **First screen** (Prima schermata), **Sign-in required** (Accesso obbligatorio) | **DUPLICATE** (DUPLICA), **ADD A SCREEN OPENED BY THIS ONE** (AGGIUNGI UNA SCHERMATA APERTA DA QUESTA), **WRITE THIS SCREEN WITH AI** (SCRIVI QUESTA SCHERMATA CON L'IA) |
| Plug | **Data shown** (Dato mostrato), **Required** (Richiesto), **Format to check** (Formato da controllare), **Text color** (Colore del testo), **Keyboard shortcut** (Scorciatoia da tastiera) | **DUPLICATE** (DUPLICA), **CENTER** (CENTRA), **FULL WIDTH** (TUTTA LA LARGHEZZA), **ADD ITS FUNCTION** (AGGIUNGI LA SUA FUNZIONE) |
| Collegamento | **How it opens** (Come si apre), **Transition** (Transizione), **Only when** (Solo quando) | **REVERSE** (INVERTI), **ADD THE LINK BACK** (AGGIUNGI IL COLLEGAMENTO DI RITORNO), **ADD THE BUTTON THAT OPENS IT** (AGGIUNGI IL PULSANTE CHE LA APRE) |
| Funzione e passo | **When it runs** (Quando si esegue), **Keep the result as** (Conserva il risultato come), **If it fails** (Se fallisce), **Number of tries** (Numero di tentativi) | **DUPLICATE** (DUPLICA), **ADD THE NEXT STEP** (AGGIUNGI IL PASSO SUCCESSIVO), **INSERT A STEP** (INSERISCI UN PASSO), **ARRANGE THE STEPS** (ORDINA I PASSI) |
| Dati | **First rows to add** (Prime righe da aggiungere), **Back up** (Copia di sicurezza), **Encrypted connection** (Connessione cifrata) | **DUPLICATE** (DUPLICA) |

### Provare e definire

- **VIEW SCREEN**, **VIEW PAGE** o **VIEW PROCESS**, in basso a destra, apre l'anteprima dal vivo: i pulsanti, gli elenchi e le funzioni lavorano con righe di esempio in memoria. Nulla viene scritto sul disco, e l'anteprima segue le tue modifiche.
- **Start with**, in basso, sceglie la prima schermata del programma. **RUN** la apre per prima.
- **VIEW**, sopra l'albero, mostra la gerarchia del programma dalla sua prima schermata: che cosa apre che cosa, e le funzioni di ogni parte.
- **DEFINITION**, in basso a destra, o un doppio clic o un clic destro su un oggetto, apre la finestra con tutte le sue proprietà, i legami e le azioni.
- In **LINKS**, il pannello elenca le azioni del programma: la schermata, che cosa avvia l'azione, l'azione e la schermata che si apre. Una piccola etichetta su ogni legame dice la stessa cosa.
- Lascia il puntatore due secondi su un'azione per leggere che cosa fa, e su un insieme di schermate pronte per vedere la sua immagine.
- La riga in basso propone il passo successivo, con un pulsante che lo esegue.

![VIEW SCREEN](../images/preview.png)

*L'anteprima dal vivo: il programma funziona prima che il suo codice sia scritto.*

### Colori

Il pulsante **COLORS** (COLORI) di DESIGN cambia i colori delle schermate e delle pagine web, in SIMPLE e in EXPERT:

- Scegli un tema: chiaro, notte, oceano, foresta, tramonto, rosa, viola, sabbia, ardesia o alto contrasto.
- Oppure scegli tu il colore dello sfondo, dei testi e dei pulsanti. **On every screen** (su ogni schermata) cambia tutto il programma in una volta.
- Un plug ha il proprio colore del testo (**Text color**) e dello sfondo (**Background color**) nelle sue proprietà. **USE THESE COLORS EVERYWHERE** li dà agli altri dello stesso tipo.

![DESIGN](../images/colors.png)

*DESIGN con i colori Oceano.*

Un testo senza un colore proprio resta leggibile: MCPSoftMaker ne sceglie uno scuro o chiaro secondo lo sfondo. L'anteprima e il programma scritto da MCPSoftMaker usano gli stessi colori.

## 5. LINKS

![LINKS](../images/links.png)

*LINKS: la mappa delle schermate.*

Ogni riquadro è una schermata, con il suo numero di plug. Un collegamento significa "apre". Ha un'etichetta e, in **Opened by**, il plug che lo fa. Una mappa con una colonna per ogni numero di clic è facile da leggere.

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS: i passi di Checkout.*

Una funzione comincia con un **Event** e prosegue lungo i suoi collegamenti. Ogni passo ha un **tipo**, un **oggetto** del progetto e un **dettaglio**. Il campo **Objects of the project** della tavolozza contiene le tue schermate, i plug, i dati, i modelli e gli agenti.

Una **Condition** ha due collegamenti, chiamati "yes" e "no". Un **Loop** ripete i passi che seguono. **Instruction** accetta qualsiasi frase. **WRITE WITH AI** prepara la richiesta per la funzione sullo schermo. Tutti i passi sono nell'appendice C.

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| Tipo | Dove | CREATE THE FILE |
| --- | --- | --- |
| SQLite | File del progetto | Crea il database e le sue tabelle |
| JSON, CSV, XML | File del progetto | Crea un file vuoto con i campi |
| PostgreSQL, SQL Server, MySQL | Server | No: Claude Code scrive la connessione |

Una tabella è una riga: `Name: Field type, Field type`. I tipi sono integer, real, text, boolean e date.

Nel testo di una tabella, queste parole possono seguire il tipo di un campo: `key` (chiave), `required` (richiesto), `unique` (unico), `default` con un valore, e `references` con un'altra tabella e il suo campo:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

L'editor delle tabelle è al centro della pagina:

| Pulsante | Che cosa fa |
| --- | --- |
| STRUCTURE | Le tabelle e i loro campi. |
| CONTENT | Le righe del file: leggere, aggiungere, modificare, eliminare. |
| SQL | I comandi che creano le tabelle, e i tuoi comandi. |
| READ THE FILE | Porta le tabelle del file nel disegno. |
| UPDATE THE FILE | Adegua il database al disegno. Le sue righe restano, e prima viene fatta una copia. |
| WIDE VIEW | Nasconde o mostra i pannelli accanto all'editor. |

Un progetto può avere più database: fai clic su **NEW DATABASE**. Un campo può puntare a una tabella di un altro database, e una riga che comincia con `index` accelera la ricerca con questi campi:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

Il database garantisce da solo un legame dentro un file. Per un legame tra due database, è il programma a controllare. **VIEWER** disegna tutti i database, le loro tabelle, i loro indici e i loro legami. **CREATE ITS SCREENS** crea l'elenco, il modulo e le funzioni delle tabelle che non ne hanno ancora.

![VIEWER](../images/viewer.png)

*VIEWER: le tabelle dei database e i legami tra di esse.*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS: i cinque passi della procedura guidata.*

| Scenario | Risultato | Richiede |
| --- | --- | --- |
| Text generation<br>Generazione di testo | Un piccolo modello che scrive nello stile dei tuoi testi | File di testo |
| Text classification<br>Classificazione di testo | Un modello che smista i testi in categorie | Un file CSV con un testo e un'etichetta |
| Ollama model<br>Modello Ollama | Il client di un grande modello, che può anche leggere immagini | Ollama, dove funziona il programma |
| Questions and answers (domande e risposte) | Un modello che trova la risposta più vicina nel tuo file | Un file CSV con una domanda e una risposta |
| Number prediction (previsione di un numero) | Un modello che stima un numero, come un prezzo | Un file CSV con colonne di valori |
| Text groups (gruppi di testi) | Un modello che riunisce i testi simili | Testi, senza etichetta |
| Combined model (modello combinato) | Un solo modello fatto di più altri | Almeno un modello del progetto |

| Dimensione di un generatore | Valori | Tempo |
| --- | --- | --- |
| Piccolo | Circa 100.000 | Rapido da provare |
| Medio | Circa 360.000 | 10 minuti o più |
| Grande | Circa 1,3 milioni | Un'ora o più |

L'addestramento avviene sul tuo computer. Mostra l'errore su testi tenuti da parte, e STOP conserva il risultato migliore. Il modello diventa una classe C# senza alcun pacchetto.

Un generatore di testi imita: non conosce fatti e non risponde a domande. Per questo scegli **Questions and answers**, un micro modello o un modello grande. MCPSoftMaker non crea modelli multimodali: usa quelli di Ollama.

- **Micro models**: un elenco offre 24 piccoli modelli di Microsoft, Google, Meta, IBM e altri, che un computer comune esegue con Ollama. **OPEN ITS PAGE** e **OPEN IT IN OLLAMA** aprono i loro link. Un ruolo e qualche esempio ne fanno uno specialista.
- **TRAIN AGAIN OR CHANGE**: un modello impara nuovi dati e conserva ciò che sa. Il risultato confronta le due versioni sugli stessi dati.
- **CARD**: ogni modello ha le sue etichette, le sue versioni, la sua qualità misurata e le istruzioni d'uso.
- **PLUG IT IN A SCREEN** e **TOOL OF THE AGENTS**: il modello diventa un plug con la sua schermata, o uno strumento che gli agenti del programma chiamano.
- **Combined model**: metti i modelli in un'area di disegno e collega i loro riquadri. La risposta di uno va al successivo, una parola su un collegamento sceglie la strada, e **VOTE** conserva la risposta più frequente. Il risultato è un solo modello.

![MODELS](../images/combine.png)

*MODELS: più modelli combinati in uno solo.*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS: un agente ricorsivo e i suoi limiti.*

Un agente riceve un compito, sceglie i suoi strumenti e lavora in più turni. Un agente **ricorsivo** affida anche parti del suo lavoro ad altri agenti. MCPSoftMaker scrive il suo codice C# e, se vuoi, la sua schermata.

| Parametro | Scopo | Valori |
| --- | --- | --- |
| Model runs with, Model, Effort<br>Il modello funziona con, Modello, Sforzo | Claude, fatturato a ogni uso, oppure Ollama, sul tuo computer |  |
| Instructions<br>Istruzioni | Che cosa fa, e come | Testo |
| Read, Write files<br>Leggere, scrivere file | Accesso a una sola cartella di lavoro. Una persona approva ogni file scritto |  |
| Its own tools<br>I suoi strumenti | Uno per riga: `name(parameter:type): description`. "!" prima dei due punti chiede un'approvazione. Claude Code scrive il loro codice | string, int, number, bool |
| Levels<br>Livelli | Profondità della ricorsione | Da 1 a 5 |
| Agents in all<br>Agenti in tutto | Per un agente ricorsivo | Da 2 a 100 |
| Turns<br>Turni | Per ogni agente | Da 1 a 200 |
| Tokens for the whole task<br>Token per tutto il compito | Limita il costo | Da 1.000 a 100.000.000 |
| Tokens for one answer<br>Token per risposta |  | Da 256 a 32.000 |
| Minutes<br>Minuti |  | Da 1 a 240 |
| Questions at the same time<br>Domande simultanee |  | Da 1 a 16 |

L'agente si ferma al primo limite che raggiunge. Funziona in un terminale, da C#, o attraverso il server REST, dove gli strumenti che richiedono un'approvazione sono rifiutati perché nessuno può rispondere.

Un agente Claude richiede `ANTHROPIC_API_KEY`. L'abbonamento a Claude Code non è usato.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

Questi strumenti aiutano Claude Code mentre scrive il programma. Gli agenti del capitolo precedente lavorano dentro il programma.

| Strumento | Scopo | File |
| --- | --- | --- |
| Skill | Un metodo che Claude segue quando è utile, o con /name | `.claude/skills` |
| Sotto-agente | Un assistente separato, con le proprie istruzioni e i propri strumenti | `.claude/agents` |
| Hook | Un comando che si esegue da solo in un momento scelto | `.claude/settings.json` |
| Server MCP | Nuovi strumenti per Claude: un nuovo server in C#, un programma o un server remoto | `.mcp.json` |

Un hook si esegue senza chiedere: aggiungi solo comandi che capisci. Scrivi un segreto come `${NAME}`, in modo che sia letto da una variabile d'ambiente.

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| Pulsante | Che cosa fa |
| --- | --- |
| GENERATE | Avvia Claude Code nella cartella del progetto, con il disegno e la tua richiesta |
| STOP | Lo termina. I file già scritti sono conservati |
| WHOLE DESIGN | Prepara una richiesta per tutto il programma |
| LEAVE FOR THE AGENT | Conserva la richiesta per una sessione, che la prende con `/softmaker work` |
| Richieste precedenti | La cronologia, con ogni risultato |

La conversazione continua da una richiesta alla successiva. Claude Code può modificare i file ed eseguire solo questi comandi:

| Linguaggio | Comandi |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`, `pip install`, `py_compile`; per Django, `makemigrations`, `migrate` e `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker trova Claude Code nel PATH, nella sua cartella abituale, o nell'estensione di Visual Studio Code o Cursor. Imposta `MCPSOFTMAKER_CLAUDE` per usarne un altro.

### Scegliere l'agente

L'elenco **Agent that writes the code** (Agente che scrive il codice), a sinistra di ogni pagina, sceglie l'agente. Puoi cambiarlo in ogni momento: il design e il codice restano, e l'agente successivo continua da lì.

Ogni agente è un programma del suo produttore, con il proprio account, prezzo e limiti. Se non è installato, la pagina CODE AGENT mostra come installarlo:

| Agente | Produttore | Installazione |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: Vedi il suo sito web |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: Vedi il suo sito web |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | Vedi il suo sito web |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: Vedi il suo sito web |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: Vedi il suo sito web |

**Another agent** (Altro agente) avvia un tuo comando: `{file}` è sostituito dal file della richiesta, e `{prompt}` da una frase che rimanda ad esso.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen e Kimi si usano anche come pagine web. Non possono leggere la tua cartella: MCPSoftMaker copia la richiesta e il design, tu li incolli nella pagina, poi metti i file della risposta nella cartella del codice sorgente.

Alcuni agenti possono lavorare solo se hanno il permesso di eseguire qualsiasi comando senza chiedere. MCPSoftMaker non li avvia finché non spunti la casella che lo permette. Fallo solo in un progetto che puoi recuperare con Git.

Solo Claude Code è stato provato con MCPSoftMaker. Gli altri agenti sono avviati come indicava la documentazione dei loro produttori nel dicembre 2026, e possono cambiare.

Un agente che accetta i server MCP può usare anche gli strumenti di MCPSoftMaker: dagli il comando `MCPSoftMaker --mcp`, con il percorso completo del programma.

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

## 12. RUN

![RUN](../images/run.png)

*RUN: l'output dei test, e FINALIZE.*

### Che cosa succede quando fai clic su RUN

1. Python: l'ambiente `.venv` è creato nel progetto e `requirements.txt` è installato. Node.js: si esegue `npm install`. Entrambi si rifanno solo quando l'elenco dei pacchetti cambia.
2. Django: si applica `migrate`.
3. Si avvia il comando del README. Il suo output appare riga per riga; gli ultimi 200.000 caratteri sono conservati.
4. Quando un programma web scrive il suo indirizzo, appare **OPEN IN BROWSER**. È accettato solo un indirizzo di questo computer.
5. **STOP** termina il programma e tutto ciò che ha avviato.

I comandi sono nell'appendice A. `<Name>.Api` può essere avviato allo stesso modo quando il progetto ha un server REST.

### Che cosa fa FINALIZE

1. Esegue i test. Un errore ferma tutto.
2. Un programma C# o Rust è compilato in Release nella cartella `apps` dei dati (capitolo 19), separato dal progetto: puoi continuare a cambiare il codice mentre usi la versione finita. I file che la versione precedente ha scritto nella sua cartella sono copiati nella nuova.
3. Un programma Python, Node.js, Java o .NET MAUI conserva i suoi comandi e si avvia dal suo progetto.
4. La versione, le note e la data sono registrate.

Se la compilazione fallisce, la versione precedente resta com'era. .NET MAUI per telefoni, Expo e le viste Android non possono essere finalizzati.

### Lo stesso programma in un altro linguaggio

Il primo elenco di **RUN** contiene tutti i framework che fanno lo stesso tipo di programma, quello del progetto per primo. Per una finestra C#, scegli per esempio **Python - Tkinter**, poi fai clic su **RUN**: il programma viene scritto, compilato e avviato in `versions/<framework>`. Il disegno e i dati sono gli stessi, e il primo programma non cambia.

![RUN](../images/run-language.png)

*RUN: lo stesso disegno, pronto a partire in Python.*

MCPSoftMaker scrive tutto il programma in C# e in Python, con i framework elencati nel capitolo 11. Per gli altri scrive i primi file, e **WRITE WITH AI** prepara la richiesta. **FINALIZE** agisce solo sul linguaggio del progetto.

### Dare il programma ad altre persone: PACKAGE

**PACKAGE**, a destra di **STOP**, crea gli installatori. Hanno le stesse pagine dell'installatore di MCPSoftMaker, in undici lingue: installare, riparare e disinstallare.

![PACKAGE](../images/package.png)

*PACKAGE: i sistemi, i testi dell'installatore e la firma.*

1. Scegli **WINDOWS**, **LINUX**, **MACOS** o tutti e tre.
2. Controlla il nome, la versione, l'editore, l'avviso da accettare e l'icona.
3. Scegli una firma se hai un certificato, poi fai clic su **CREATE**. I test non si eseguono, a meno che tu non spunti **Run the tests of the program first**. Nessuna finestra di console appare durante l'installazione né all'avvio del programma.

| Programma | Sistemi | Che cosa serve al suo utente |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF e Windows Forms: solo Windows) | Niente |
| Python | Windows, Linux, macOS | Python 3.10 o successivo, e Internet al primo avvio per i pacchetti |
| Rust | Il sistema del tuo computer | Niente |
| Altri linguaggi, telefoni | Nessuno | Scegli C# o Python in RUN: il disegno è lo stesso |

Gli installatori e il loro `SHA256SUMS` sono in `dist/installers` del progetto, o nella cartella che scegli. I tuoi dati, i tuoi file `.env` e i test non vi sono inclusi. Un programma installato tiene i dati nella cartella del suo utente, e la disinstallazione non li elimina. Per creare un installatore serve l'SDK .NET, anche per un programma Python.

**Firma.** Su Windows, un certificato del computer (anche di una carta o di un servizio online come SimplySign) o un file PFX firma il programma e il suo installatore, con una marca temporale. La password non viene mai salvata. Per Linux, GnuPG scrive una firma accanto all'installatore. Per macOS, la firma si fa solo su un Mac.

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### Duplicare e rinominare

Una copia ha la propria cartella, la propria cronologia Git e nessun indirizzo GitHub. I nomi nel suo codice sorgente non cambiano: MCPSoftMaker li ricorda, e i suoi comandi li usano ancora. Rinominare funziona allo stesso modo, e non sposta la cartella.

### Esportare

Un file `.softmaker` è un archivio ZIP:

| Contenuto | Scopo |
| --- | --- |
| `project.json` | Il disegno: schermate, plug, collegamenti, funzioni, dati, modelli e agenti. Gli oggetti si riferiscono l'uno all'altro per nome |
| `files/` | I file sorgente, a meno che tu abbia esportato solo il disegno |

Questi file sono esclusi:

- quelli che Git ignora: compilazioni, pacchetti, database locali;
- i file `.env`, tranne `.env.example`; `secrets.json`; chiavi e certificati (`.pfx`, `.p12`, `.key`, `.pem`, `.jks`, `.keystore`). MCPSoftMaker li elenca;
- i collegamenti simbolici, che potrebbero portare dentro un file esterno.

Un segreto scritto dentro un file sorgente non può essere riconosciuto: controlla il tuo codice prima di condividerlo.

### Importare

Un pacchetto può venire da chiunque, quindi tutto è controllato prima di scrivere qualsiasi cosa:

- il formato, il framework, e ogni tipo di schermata, plug, passo e dati;
- i collegamenti tra gli oggetti;
- il percorso di ogni file, che deve restare dentro il progetto e fuori da `.git`;
- il numero di file (50.000) e la dimensione totale (2 GB), misurata durante la lettura.

La cartella deve essere nuova o vuota. Un'importazione fallita non lascia nulla, né nel database né sul disco. Un disegno esportato da solo riceve un nuovo codice iniziale. Un modello addestrato non fa parte di un disegno esportato da solo: crealo di nuovo.

MCPSoftMaker non avvia da solo un programma importato. Ti avvisa quando il progetto contiene hook o server MCP, che Claude Code avvierebbe.

### Importare un programma fatto fuori da MCPSoftMaker

1. In **PROJECTS** fai clic su **IMPORT A PROGRAM** e scegli la sua cartella.
2. MCPSoftMaker riconosce il linguaggio e il framework, e dice se il programma è compatibile. Controlla il framework, poi conferma.
3. Il programma viene copiato in un nuovo progetto. Il suo codice è letto, mai eseguito, e il disegno viene compilato: le schermate in **DESIGN**, i collegamenti in **LINKS**, le funzioni in **FUNCTIONS**, le tabelle in **DATA** e i modelli in **MODELS**.
4. Controlla il disegno e modificalo. **WHOLE DESIGN**, in **CODE AGENT**, lo invia poi all'agente.

Una parte non riconosciuta resta nel codice: disegnala in **DESIGN**, o chiedi all'agente.

### Rimuovere

REMOVE elimina il progetto dal database, con le sue richieste e il suo programma finalizzato. La cartella del progetto e GitHub non sono toccati.

### DELETE

Elimina per sempre il disegno, la cartella del progetto e il suo repository su GitHub, dopo una conferma. Nulla può riportarli indietro. Per eliminare il repository, il tuo accesso a GitHub deve avere il diritto `delete_repo`; altrimenti si apre la pagina del repository.

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 esempi coprono ogni framework e questi settori: primi passi, intelligenza artificiale, aziende, finanza, giochi, media, applicazioni mobili, scienza e istruzione, sicurezza, API web e siti web. 30 sono programmi funzionanti con i loro test; 47 sono disegni. L'elenco completo è in `MCPSoftMaker/Examples/README.md`.

Un esempio è una cartella con lo stesso contenuto di un progetto esportato. Per aggiungere il tuo:

1. Usa **EXPORT DESIGN ONLY**, oppure **EXPORT** per includere il codice.
2. Estrai l'archivio in una nuova cartella di `MCPSoftMaker/Examples`.
3. Aggiungi `category`, `description` e `guide` in `project.json`.
4. Installa di nuovo MCPSoftMaker.

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| Tipo di programma | Come funziona |
| --- | --- |
| Con una finestra | Nella propria finestra. Resta aperto quando MCPSoftMaker si chiude |
| Sito web o API web | Dentro MCPSoftMaker, che mostra il suo output e lo ferma quando si chiude |

Un programma web C# riceve una porta libera quando la sua porta abituale è occupata. Ogni avvio è contato. **NEW VERSION** apre RUN, dove FINALIZE sostituisce la versione. **REMOVE** elimina il programma compilato e i dati che ha scritto nella propria cartella; il progetto resta.

## 16. Il server API REST

Un piccolo programma C# accanto al tuo, per qualsiasi linguaggio e per i telefoni.

| Richiesta | Risposta |
| --- | --- |
| `GET /api/status` | Il server funziona |
| `GET /api/models` | L'elenco dei modelli |
| `POST /api/models/{name}/classify`, `/generate` o `/chat` | La risposta di un modello |
| `POST /api/agents/{name}/run` | Il risultato di un agente |

Ascolta su `http://127.0.0.1:5080`, solo per questo computer. Con la variabile `API_KEY`, ogni richiesta deve inviarla nell'intestazione `X-Api-Key`. Aggiungi un vero accesso e HTTPS prima di pubblicarlo.

## 17. Il server MCP

| Installazione | Comando |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| Strumento | Che cosa fa |
| --- | --- |
| `open_interface` | Apre l'interfaccia grafica di MCPSoftMaker sul computer dell'utente. |
| `list_projects` | Elenca i progetti con la loro cartella, il tipo e il numero di richieste in attesa. |
| `list_applications` | Elenca i programmi finalizzati che l'utente avvia dalla pagina APPLICATIONS. |
| `list_examples` | Elenca gli esempi pronti che import_project può importare, con il loro framework e ciò che contengono. |
| `import_project` | Crea un progetto da un esempio di list_examples, o da un file .softmaker esportato da MCPSoftMaker. Non sovrascrive mai una cartella esistente. Il codice di un file può venire da chiunque: leggilo prima di eseguirlo. |
| `inspect_external_project` | Esamina una cartella di codice scritto fuori da MCPSoftMaker e dice se può essere importata. Non esegue mai questo codice. |
| `import_external_project` | Importa questo programma in un nuovo progetto e ne compila il disegno a partire dal codice. |
| `export_project` | Scrive un progetto in un solo file .softmaker, per conservarlo o per darlo a qualcuno. I file ignorati da Git e i file che contengono segreti sono esclusi. |
| `duplicate_project` | Copia un progetto, con il suo disegno e il suo codice sorgente, in una nuova cartella accanto all'originale. |
| `list_options` | Elenca i linguaggi, i framework con le loro licenze, i tipi di archiviazione, i controlli e i passi delle funzioni. |
| `get_design` | Restituisce il disegno completo di un progetto: schermate, controlli, collegamenti, dati e funzioni. |
| `create_project` | Crea un progetto sul disco locale, con i suoi primi file e un repository Git. Non sovrascrive mai una cartella esistente. |
| `add_screen` | Aggiunge una finestra, una pagina web o una risorsa API a un disegno. |
| `add_control` | Colloca un controllo su una schermata, o un endpoint in una risorsa API (kind è il metodo HTTP e text la route). Le posizioni sono in pixel dall'angolo in alto a sinistra. |
| `link_screens` | Collega due schermate, eventualmente attraverso il controllo che apre la seconda. |
| `add_data_source` | Aggiunge un database o un file a un disegno. Non crea il file. |
| `add_function` | Aggiunge una funzione fatta di passi che si eseguono uno dopo l'altro. |
| `set_properties` | Imposta le proprietà di una schermata, di un plug, di un collegamento, di una funzione, di un passo o di una fonte di dati. Senza valori, elenca quelle che questo oggetto può avere. |
| `set_colors` | Dà un tema di colori a tutte le schermate o a una di esse, e ai loro pulsanti. |
| `create_text_generator` | Addestra un piccolo modello linguistico sui testi dell'utente, su questo computer, e lo aggiunge al progetto come codice C# portabile. Richiede il numero di minuti dato. Imita uno stile: non conosce fatti e non risponde a domande. |
| `create_text_classifier` | Addestra un modello che smista i testi in categorie, da un file CSV, e lo aggiunge al progetto come codice C# portabile. |
| `add_ollama_model` | Aggiunge il client C# di un grande modello esistente (LLM, o multimodale) eseguito da Ollama. Non scarica il modello. |
| `train_model` | Addestra da un file CSV un modello di domande e risposte, di previsione di un numero o di gruppi di testi. |
| `retrain_model` | Riaddestra un modello del progetto con nuovi dati e confronta le due versioni. |
| `list_micro_models` | Elenca i micro modelli di Microsoft, Google, Meta, IBM e altri, con dimensione, licenza e link. |
| `combine_models` | Fa un solo modello da più modelli del progetto. |
| `use_model` | Mette un modello in una schermata pronta, o tra gli strumenti degli agenti. |
| `ask_model` | Interroga un modello del progetto, per provarlo. |
| `describe_model` | Legge o cambia la scheda di un modello: etichette, versioni, qualità e uso. |
| `create_api_server` | Aggiunge al progetto un server API REST in C#, con una route per ognuno dei suoi modelli IA, o aggiorna queste route. |
| `quick_create` | Crea in una volta le tabelle, le schermate o le route, i legami e le funzioni di un programma, da ciò che gestisce. |
| `write_program` | Scrive il codice sorgente di un programma C# o Python dal suo disegno, senza alcun modello, e restituisce ciò che resta da completare. |
| `add_ready_screens` | Disegna schermate pronte con le loro funzioni, da modificare in seguito: scienza, amministrazione, finanza, montaggio video e audio, videogioco. |
| `create_agent` | Aggiunge un agente IA al programma dell'utente, come codice C#: uno semplice, o uno ricorsivo che affida lavoro ad altri agenti. Lo stesso nome cambia i suoi parametri. |
| `add_skill` | Aggiunge una skill di Claude Code a un progetto, in .claude/skills. Non sostituisce mai una skill esistente. |
| `add_subagent` | Aggiunge un subagente di Claude Code a un progetto, in .claude/agents. Non sostituisce mai un subagente esistente. |
| `add_hook` | Aggiunge un hook a .claude/settings.json: un'azione che Claude Code esegue da solo a un evento. Da usare solo quando l'utente l'ha chiesto. |
| `add_mcp_server` | Dichiara un server MCP in .mcp.json: un nuovo server C# scritto per il progetto (dare serverTools), un programma esistente (dare command) o un server remoto (dare url). |
| `get_next_request` | Prende la richiesta più vecchia che l'utente ha lasciato per Claude Code nell'interfaccia. Fa' il lavoro nella cartella del progetto, poi chiama complete_request. |
| `complete_request` | Registra il risultato di una richiesta presa con get_next_request. |

Nel repository GBNEWS, `/softmaker` apre la finestra e `/softmaker work` esegue le richieste in attesa.

## 18. Git e GitHub

SYNCHRONIZE registra le modifiche, riceve quelle di GitHub, poi invia le tue. Un conflitto non è mai forzato: lo scambio è annullato e va risolto in un editor. MCPSoftMaker usa l'accesso Git del tuo computer e non vede mai la tua password.

## 19. Dati e sicurezza

| Elemento | Luogo |
| --- | --- |
| Cartella dei dati su Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Cartella dei dati su Linux e altri Unix | `~/.local/share/MCPSoftMaker` |
| Cartella dei dati su macOS | `~/Library/Application Support/MCPSoftMaker` |
| Database | `softmaker.db`, nella cartella dei dati, o il file indicato da `MCPSOFTMAKER_DB` |
| Programmi C# e Rust finalizzati | `apps`, accanto al database |
| Lingua dell'interfaccia | `language.txt`, accanto al database |
| Vista dell'interfaccia | `view.txt`, accanto al database |
| Programma installato ed esempi | `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo` su Windows, `~/.local/opt/mcpsoftmaker-demo` su Linux, `~/Applications/MCPSoftMaker Demo.app` su macOS |
| Disegno letto da Claude Code | `.softmaker/DESIGN.md`, in ogni progetto |
| Parametri degli agenti | `.softmaker/agents`, nel progetto |
| Strumenti di Claude Code | `.claude` e `.mcp.json`, nel progetto |

| Tabella | Contenuto |
| --- | --- |
| SoftProject | I progetti, con la loro cartella, il framework e le opzioni |
| SoftApp | Le versioni finalizzate, le loro note e i loro avvii |
| Screen, ScreenControl, ScreenLink | Le schermate, i loro plug e i collegamenti |
| SoftFunction, FunctionNode, NodeLink | Le funzioni, i loro passi e i collegamenti |
| DataSource, AiModel | I dati, i modelli e gli agenti |
| ClaudeRequest | Le richieste e i loro risultati |

- Nulla nel database è cifrato: non scrivete mai una password in un design o in una richiesta. Per proteggere i dati di un programma finito, date al progetto la libreria di sicurezza e cifrate i dati voi stessi.
- I programmi sono avviati senza una shell, quindi un nome non è mai letto come un comando.
- Un database di una versione precedente è aggiornato al primo avvio.
- MCPSoftMaker non invia nulla da solo. Claude Code, GitHub e i gestori di pacchetti usano Internet quando lo chiedi.

### Sicurezza, cifratura e comunicazione

A un progetto si può dare una libreria di sicurezza fatta in casa, **senza pacchetto esterno**, scritta per C# e per Rust. Viene copiata nel progetto come `<Name>.Security` (un modulo Rust `security`), e le tavolozze DESIGN e FUNCTIONS ottengono passi di sicurezza (cifrare, decifrare, calcolare un'impronta, firmare, verificare una firma, scambiare una chiave, derivare una chiave da una password, oltre al server TCP, connettere, inviare e ricevere).

| Parte | Contenuto |
| --- | --- |
| Cifrari | AES-256-GCM e ChaCha20-Poly1305 (autenticati), password PBKDF2, SHA-2, HMAC; in C# anche RSA-OAEP, ECDH ed ECDSA |
| Post-quantistico | ML-KEM-768 (FIPS 203), scritto da zero su un Keccak fatto in casa, con un involucro che lo unisce a un cifrario veloce. Le versioni C# e Rust coincidono byte per byte |
| Comunicazione | Un client e un server TCP su IPv4 e IPv6 insieme, con una modalità sicura opzionale: TLS in C#, un canale cifrato con ML-KEM in Rust |

I cifrari comuni in C# usano la crittografia integrata nella piattaforma, che è collaudata; l'ML-KEM post-quantistico e gli hash sono fatti in casa, così un programma non dipende da nulla di esterno. La crittografia fatta in casa è fornita per questo prodotto; verificatela prima di un uso ad alto rischio.

Un progetto C# può anche essere **offuscato e protetto** alla finalizzazione. L'offuscamento nasconde le stringhe di testo in chiaro del programma, su una copia così che il vostro sorgente non sia mai modificato. L'anti-manomissione costruisce una versione Release irrobustita senza simboli, fa sì che il programma rifiuti di essere eseguito sotto un debugger, e lo sigilla con il proprio hash. Un programma gestito non può conservare un vero segreto: questo ferma quindi la manomissione occasionale e il debug ordinario, non un reverse-engineer paziente.

### E-mail

La tavolozza FUNCTIONS ha un gruppo **Email** perché un programma possa usare la posta come client, come server o entrambi. Un client apre una casella e invia con SMTP, legge con IMAP o POP3, compone un messaggio con i suoi allegati e lo consegna. Un server resta in ascolto dei messaggi con SMTP su IPv4 e IPv6 e li prende uno per uno. Per l'elaborazione, un messaggio ricevuto viene analizzato nelle sue parti e la posta in arrivo viene filtrata con regole sul mittente, l'oggetto o il contenuto. Claude Code li scrive con la libreria di posta del progetto, come MailKit per C#; non viene inviato nulla finché il programma non è in esecuzione, e il design registra solo l'intento e i nomi, mai un account né una password.

### Dispositivi: USB, porta seriale e MQTT

I plug **IoT** collegano un programma a una scheda o a uno strumento: Arduino, ESP32, ricevitore GPS, bilancia. **SerialConnection** sceglie la porta e la sua velocità, e **SerialMonitor** mostra le righe che arrivano: ognuna può avviare una funzione. **SensorGauge** mostra un valore, **DeviceSwitch** invia un ordine e **DeviceTable** elenca gli oggetti.

- **Read sensor value** prende un numero dal suo nome: `temp` nella riga `temp=21.5;hum=48`.
- La porta **Simulator** è un dispositivo che non esiste. Invia una temperatura, un'umidità, una luce e una posizione GPS, per provare il programma senza l'hardware.
- **Send over MQTT** e **Read from MQTT** parlano con gli oggetti connessi tramite un server: `mqtt://` o, cifrato, `mqtts://`. La password resta in una variabile d'ambiente.
- Un telefono non dà una porta seriale alle sue applicazioni: lì usa MQTT. MCPSoftMaker scrive queste parti in C# e in Python; in un altro linguaggio le scrive l'agente.

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### Mappe e posizioni GPS

**MapView** mostra i punti di una tabella su una mappa che l'utente sposta e ingrandisce. Indica i campi della latitudine, della longitudine e del nome. **GpsInput** controlla una posizione scritta, **Read GPS position** legge un ricevitore, **Distance between points** dà i chilometri e **Show on map** segna un luogo.

- Lo sfondo viene da OpenStreetMap e richiede Internet. **Address of another background** accetta l'indirizzo di un altro server di mappe, con `{z}`, `{x}` e `{y}`. Con **None** si disegnano solo i punti.
- Lascia la dicitura «© OpenStreetMap contributors» sulla mappa e leggi le condizioni d'uso del suo server prima di dare il programma a molte persone.

## 20. Struttura del codice sorgente

| Cartella | Contenuto |
| --- | --- |
| `src/MCPSoftMaker.Core` | Il database, il disegno, la scrittura dei progetti, i pacchetti, RUN, le applicazioni, i modelli, gli agenti, Git e Claude Code |
| `src/MCPSoftMaker` | La finestra (Avalonia) e il server MCP |
| `src/MCPSoftMaker/Languages` | Le traduzioni dell'interfaccia: un file per ogni lingua, in cui il testo inglese è la chiave |
| `Examples` | Gli esempi |
| `tests/MCPSoftMaker.Tests` | I test |
| `Documents` | I documenti in undici lingue, le loro immagini e `build.py`, che scrive i file PDF |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Per i soli test rapidi, aggiungi `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

## 21. Limiti

- Il disegno viene letto dal codice quando si importa un programma. Le modifiche fatte dopo nel codice non appaiono nell'interfaccia.
- Un repository GitHub deve prima essere creato su GitHub.
- I programmi che MCPSoftMaker scrive da solo sono stati costruiti e provati con i framework C# citati nel capitolo 11. La versione mobile è stata provata solo su un computer.
- MCPSoftMaker è compilato, installato e provato su Windows, Linux (Ubuntu) e macOS da GitHub Actions. Su macOS vengono eseguiti tutti i test tranne quello che verifica che la disposizione sia la stessa in tutte le lingue, che dipende dalla misura del testo del sistema. Su Linux e macOS nessuno ha ancora usato la sua finestra a mano. Un altro sistema Unix, come FreeBSD, richiede una versione di .NET 11 apposita, e non è stato provato.
- Su Linux e macOS, **STOP** chiude subito un programma finalizzato con una finestra, senza chiedere di salvare.
- I 30 esempi funzionanti sono stati compilati, e i loro test riescono. I 47 disegni sono stati importati; i programmi che Claude Code scrive a partire da essi non sono stati provati.
- RUN e FINALIZE sono stati provati con progetti C#, Python e Rust. I comandi per Node.js e Java sono quelli del loro README, ma non sono stati provati da RUN.
- La finestra Kivy e il progetto Java per Android non sono stati eseguiti. Nessuna applicazione è stata installata su un telefono. .NET MAUI per computer è stato avviato su Windows, non su un Mac.
- I Dockerfile e i workflow GitHub Actions non sono stati eseguiti.
- Gli agenti sono stati provati con server Claude e Ollama simulati.
- L'interfaccia e i documenti inglesi sono il riferimento: le traduzioni sono state scritte da Claude e non sono state verificate da persone madrelingua.
- I programmi Python che MCPSoftMaker scrive sono stati provati su Windows, con Python 3.13.
- La porta seriale è stata provata con un dispositivo simulato e MQTT con un server di prova: nessuna scheda reale e nessun ricevitore GPS sono stati collegati.
- Gli installatori di PACKAGE sono stati creati su Windows per i tre sistemi. Quelli di Windows sono stati provati: installazione e disinstallazione. Quelli di Linux e macOS non sono stati avviati, quelli dei programmi Rust non sono stati creati, e la firma di Apple non è stata provata.
- Solo Claude Code è stato provato con MCPSoftMaker. Gli altri agenti sono avviati come indicava la documentazione dei loro produttori nel dicembre 2026, e possono cambiare.
- Rileggi e prova sempre il codice generato prima di pubblicarlo.

## Appendice A. Framework e i loro comandi

| Id | Framework | Linguaggio | Tipo | Licenza | Comando |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C# | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | .NET MAUI: Windows and Mac | C# | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C# | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C# | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C# | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C# | API web | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C# | API web | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | API web | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | API web | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | API web | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum con pagine Askama | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | API web | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus: Android, iPhone e computer | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` è il nome del progetto. I pacchetti di un progetto Python o Node.js sono installati per primi: RUN lo fa da solo.

## Appendice B. Plug

### Di una schermata o di una pagina

| Campo | Plug |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (Titolo di una pagina o di una sua parte), **Badge** (Parola breve che mostra uno stato), **Avatar** (Piccola immagine di una persona o di un'azienda), **Note** (Consiglio o spiegazione solo da leggere) |
| Action | **Button**, **FileDialog**, **AddButton** (Avvia la funzione che aggiunge qualcosa), **SaveButton** (Avvia la funzione che salva il modulo), **DeleteButton** (Avvia la funzione che rimuove la riga scelta), **SearchButton** (Avvia la funzione che trova le righe), **RefreshButton** (Rilegge i dati), **PrintButton** (Avvia la funzione che stampa), **ExportButton** (Avvia la funzione che scrive un file) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (Tabella breve con i totali), **RecentList** (Le ultime righe di una tabella), **FavoriteList** (Le righe che l'utente ha scelto di tenere) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (Riquadro attorno a cose collegate), **GroupBox** (Campi dello stesso argomento, con titolo), **Sidebar** (Area al lato dello schermo), **Header** (Area in alto nello schermo), **Toolbar** (Area per i pulsanti più usati), **DetailPane** (Area che mostra la riga scelta) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (Accende o spegne un servizio del programma), **ConnectionState** (Dice se il servizio risponde), **ServerAddress** (Indirizzo del servizio, scritto dall'utente), **SyncButton** (Chiede al servizio gli ultimi dati), **ServiceLog** (Ciò che il servizio ha risposto), **ServiceTable** (Servizi usati dal programma, da una tabella) |
| AI | **AiModel**, **AiChat**, **PromptBox** (Domanda o ordine per l'IA), **AnswerBox** (Risposta dell'IA), **AskButton** (Invia la domanda all'IA), **ModelPicker** (Modello che risponde), **AnswerHistory** (Domande e risposte precedenti), **CreativitySlider** (Quanto possono essere libere le risposte) |
| Finance | **PortfolioTable** (Posizioni con costo, valore e guadagno), **BudgetTable** (Budget di ogni mese, con la differenza), **LedgerTable** (Scritture contabili: il dare è sempre uguale all'avere), **LoanCalculator** (Rate di un prestito e relativo piano), **CurrencyConverter** (Importo convertito al tasso di una data scelta), **AmountInput** (Importo di denaro, controllato mentre si scrive), **TransactionTable** (Pagamenti entrati e usciti), **ExpenseTable** (Spese con data e tipo) |
| Science | **FunctionPlot** (Curve di una o più funzioni, con zoom e il valore sotto il puntatore), **ScatterPlot** (Punti misurati, con barre di errore e una curva adattata), **Histogram** (Distribuzione di una serie, con il numero di classi), **Heatmap** (Tabella di valori mostrati come colori, con una scala), **SurfacePlot** (Superficie in tre dimensioni che ruota con il puntatore), **SpectrumPlot** (Ampiezza per ogni frequenza di un segnale), **FormulaEditor** (Formula scritta dall'utente, controllata durante la digitazione. È analizzata, mai eseguita come codice), **MatrixGrid** (Matrice che l'utente compila), **UnitConverter** (Valore con la sua unità, convertito esattamente), **StatisticsPanel** (Riepilogo di una serie: numero, media, mediana, deviazione, quartili), **SimulationView** (Disegno di un modello che cambia nel tempo: avvio, pausa, passo e velocità), **SensorInput** (Misure lette da uno strumento, con ora e unità), **MoleculeViewer** (Molecola in tre dimensioni, letta da un file MOL o PDB) |
| Administration | **LoginForm** (Nome e password, con gli errori e l'accesso in corso), **UserTable** (Utenti del programma: cercare, aggiungere, disattivare), **RoleMatrix** (Permessi di ogni ruolo), **AuditLog** (Chi ha fatto che cosa e quando. Si legge soltanto, non si modifica mai), **CalendarView** (Calendario con eventi: giorno, settimana o mese), **ApprovalList** (Richieste da approvare o rifiutare, con un commento), **DocumentList** (Documenti con le loro versioni e la ricerca), **InvoiceEditor** (Fattura o preventivo: righe, imposte e totale), **EmployeeTable** (Dipendenti e le loro schede), **StockTable** (Scorte con un avviso sotto il minimo), **SignatureBox** (Firma tracciata con il puntatore o il dito), **KpiTile** (Un dato importante con la sua variazione), **PrintPreview** (Pagine come saranno stampate o salvate in PDF), **SettingsForm** (Impostazioni del programma, controllate prima di essere salvate) |
| Video and audio | **VideoPlayer** (Video con riproduzione, pausa, fotogramma per fotogramma e tempo), **Timeline** (Tracce video e audio: spostare, tagliare e rifilare le clip, con la testina), **MediaBin** (File importati con miniatura e durata, da trascinare sulla timeline), **WaveformView** (Forma di un suono, per sceglierne una parte), **AudioMixer** (Livello, bilanciamento, muto e assolo per ogni traccia), **Equalizer** (Livello di ogni banda di frequenze), **LevelMeter** (Livello del suono, con un segnale quando è troppo forte), **EffectsPanel** (Effetti per la clip scelta e le loro impostazioni), **TransitionsPanel** (Transizioni tra due clip), **ColorPanel** (Colori dell'immagine, con una vista prima e dopo), **SubtitleEditor** (Sottotitoli, letti e salvati in SRT o VTT), **RecorderPanel** (Registra una sorgente che l'utente ha scelto e vede), **ExportPanel** (Scrive il risultato, con l'avanzamento e un modo per fermarsi) |
| Games | **GameCanvas** (Area in cui il gioco è disegnato, con un passo di tempo fisso), **SpriteView** (Immagine che si muove, con le sue animazioni e i suoi limiti), **TileMap** (Mappa fatta di tessere, con quelle che fermano il giocatore), **Hud** (Informazioni disegnate sopra il gioco), **HealthBar** (Salute o energia di un personaggio), **Inventory** (Oggetti del giocatore: usare, spostare, lasciare), **Minimap** (Piccola mappa con la posizione del giocatore), **DialogueBox** (Discorso di un personaggio e risposte del giocatore), **VirtualJoystick** (Joystick su uno schermo tattile), **GameMenu** (Primo menu e menu di pausa), **LevelSelector** (Livelli, con quelli ancora bloccati), **ScoreBoard** (Migliori punteggi) |
| Mathematics | **NumberInput** (Numero scritto dall'utente, controllato durante la digitazione), **ResultBox** (Risultato di un calcolo, in sola lettura), **EquationEditor** (Equazione scritta dall'utente e mostrata come in un libro), **GeometryCanvas** (Punti, rette, cerchi e angoli che l'utente sposta), **VectorGrid** (Vettori che l'utente compila), **GraphCanvas** (Grafo di punti e linee, con il percorso più breve), **PercentInput** (Percentuale, controllata mentre si scrive), **NumberSeries** (Numeri di una serie, uno per riga) |
| Physics | **QuantityInput** (Grandezza fisica: un numero con la sua unità nel suggerimento), **CircuitEditor** (Circuito elettrico: componenti, fili, tensione e corrente), **OscilloscopeView** (Segnale nel tempo, con periodo e ampiezza), **TrajectoryView** (Percorso di un corpo in moto, con velocità e forze), **OpticsBench** (Raggi di luce attraverso lenti e specchi), **InstrumentDial** (Quadrante di uno strumento, con limiti e allarme), **MeasurementTable** (Valori misurati con la loro ora), **QuantitySlider** (Grandezza da cambiare col mouse, fra due limiti) |
| Biology | **SequenceEditor** (Sequenza di DNA, RNA o proteina scritta o incollata dall'utente), **SequenceAlignment** (Sequenze allineate, con le differenze a colori), **SpeciesTree** (Albero di parentela tra specie o sequenze), **MicroscopeView** (Immagine al microscopio con la scala, per misurare e contare le cellule), **PlateGrid** (Piastra a pozzetti, con il campione e il valore di ognuno), **PopulationPlot** (Crescita di una o più popolazioni nel tempo), **SampleTable** (Campioni con data e origine), **SpeciesPicker** (Specie da scegliere in una tabella) |
| Communication | **ConversationList** (Conversazioni dell'utente, dalla più recente), **MessageList** (Messaggi di una conversazione, in ordine di tempo), **MessageBox** (Messaggio scritto dall'utente, su più righe), **ContactPicker** (Persona da scegliere tra i contatti), **CallPanel** (Chiamata vocale o video, con la durata), **PresenceLight** (Dice chi è in linea, occupato o assente), **SubjectBox** (Oggetto del messaggio), **AttachmentList** (File che accompagnano il messaggio) |
| IoT | **SensorGauge** (Livello di un sensore tra il minimo e il massimo), **DeviceSwitch** (Accende o spegne una lampada, un motore o un relè del dispositivo), **DeviceTable** (Oggetti connessi, da una tabella), **SerialConnection** (Sceglie la porta seriale o USB di un dispositivo e lo connette: Arduino, ESP32, ricevitore GPS, strumento), **SerialMonitor** (Righe inviate dal dispositivo. Ognuna può avviare una funzione), **DevicePicker** (Dispositivo da scegliere fra quelli noti), **CommandBox** (Comando da inviare al dispositivo), **ThresholdSlider** (Limite da cui parte un avviso), **BatteryLevel** (Carica rimasta nel dispositivo), **AlarmLight** (Dice se un limite è superato) |
| Maps | **MapView** (Mappa con i punti GPS di una tabella. L'utente la sposta, la ingrandisce, sceglie un punto o segna un luogo), **GpsInput** (Posizione GPS scritta dall'utente: latitudine e longitudine, verificate), **PlacePicker** (Luogo da scegliere fra quelli salvati), **PlaceList** (Luoghi salvati, da una tabella), **RouteTable** (Tappe di un viaggio, con la distanza), **AddressInput** (Indirizzo postale scritto dall'utente), **DistanceBox** (Distanza in chilometri), **RadiusSlider** (Quanto lontano cercare attorno a un luogo) |

### Di un'applicazione mobile, in più

| Campo | Plug |
| --- | --- |
| Mobile | **AppBar** (Barra in alto: indietro, titolo e azioni), **BottomTabs** (Schermate principali, in basso), **Drawer** (Menu che scorre dal lato), **FloatingButton** (Azione principale della schermata), **SwipeList** (Elenco da tirare giù per aggiornare, con azioni quando un elemento scorre), **CameraView** (Fotocamera. Il permesso è chiesto al primo uso), **BarcodeScanner** (Legge un codice QR o un codice a barre), **MotionSensor** (Movimento e direzione del telefono), **Notification** (Notifica, anche quando l'applicazione è chiusa), **BiometricLogin** (Accesso con il dito o il volto, tramite il sistema), **ShareButton** (Invia un testo o un file a un'altra applicazione) |

### Di un'API web

| Campo | Plug |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## Appendice C. Passi di una funzione

| Campo | Passo | Che cosa fa |
| --- | --- | --- |
| General | Event | Avvia la funzione: un evento di un controllo, una richiesta, l'avvio del programma |
| General | Read value | Legge un controllo o un parametro della richiesta |
| General | Set value | Cambia un controllo o la risposta |
| General | Open screen | Mostra una schermata o una pagina |
| General | Close screen | Chiude una schermata |
| General | Read data | Legge un database o un file |
| General | Write data | Aggiunge o modifica dati |
| General | Delete data | Elimina dati |
| General | Condition | Sceglie una strada: chiama i collegamenti sì e no |
| General | Loop | Ripete i passi seguenti |
| General | Calculate | Calcola un risultato |
| General | Call API | Chiama un servizio web |
| General | Ask model | Invia un testo a un modello IA del progetto |
| General | Run agent | Dà un compito a un agente IA del progetto |
| Science | Statistics | Media, deviazione, correlazione, test |
| Science | Solve equation | Trova i valori che risolvono un'equazione o un sistema |
| Science | Fit curve | Trova la curva più vicina ai punti misurati |
| Science | Transform signal | Filtro, spettro, livellamento |
| Science | Simulate | Calcola lo stato successivo di un modello |
| Science | Convert units | Cambia l'unità di un valore |
| Science | Read measurements | Legge uno strumento o un file di misure |
| Science | Compute average | Media di valori: (First + Second) / 2 |
| Administration | Check permission | Si ferma quando l'utente non ha il diritto |
| Administration | Approve or refuse | Registra la decisione e chi l'ha presa |
| Administration | Write audit log | Registra chi ha fatto che cosa e quando |
| Administration | Create PDF | Scrive un documento da stampare o inviare |
| Administration | Send email | Invia un messaggio dopo la conferma dell'utente |
| Administration | Schedule task | Esegue i passi seguenti più tardi o regolarmente |
| Administration | Back up data | Copia i dati e verifica la copia |
| Administration | Create task | Aggiunge un'attività a una tabella, con la data |
| Finance | Calculate loan | Rate e piano di un prestito |
| Finance | Convert currency | Usa il tasso di una data scelta |
| Finance | Value portfolio | Valore, guadagno e rischio delle posizioni |
| Finance | Post entry | Registra una scrittura contabile: dare uguale ad avere |
| Finance | Compute tax | Imposta su un importo: Amount * Rate / 100 |
| Finance | Compute discount | Prezzo dopo uno sconto: Price * (1 - Discount / 100) |
| Finance | Record payment | Aggiunge un pagamento a una tabella |
| Finance | Find invoices | Trova le fatture che rispettano una condizione |
| Video and audio | Import media | Legge un video, un suono o un'immagine, e le sue proprietà |
| Video and audio | Cut clip | Conserva una parte di una clip, senza cambiare il file originale |
| Video and audio | Join clips | Mette le clip una dopo l'altra, con una transizione |
| Video and audio | Apply effect | Cambia l'immagine o il suono di una clip |
| Video and audio | Mix audio | Combina suoni con i loro livelli |
| Video and audio | Add subtitles | Aggiunge testi con i loro tempi |
| Video and audio | Export media | Scrive il file finale, con l'avanzamento |
| Video and audio | Add to playlist | Aggiunge un file alla tabella della playlist |
| Games | Game loop | Ripete i passi seguenti a ogni passo di tempo |
| Games | Read player input | Tastiera, mouse, gamepad o tocco |
| Games | Move object | Cambia una posizione a partire da una velocità |
| Games | Detect collision | Dice quali oggetti si toccano |
| Games | Create object | Aggiunge un nemico, un colpo o un oggetto |
| Games | Change score | Punti, vite, livello |
| Games | Play sound | Musica o effetto |
| Games | Save game | Conserva i progressi del giocatore |
| Mobile | Take picture | Fotocamera o galleria del telefono |
| Mobile | Read position | Posizione del telefono, se l'utente lo consente |
| Mobile | Send notification | Messaggio sul telefono, ora o più tardi |
| Mobile | Vibrate | Breve segnale nella mano |
| Mobile | Share | Dà un testo o un file a un'altra applicazione |
| Mobile | Load from server | Legge gli ultimi dati di un servizio web |
| Mobile | Save on the phone | Conserva i valori, anche senza rete |
| Mobile | Show alert | Informa l'utente sopra lo schermo |
| Security | Encrypt data | Cifra un testo o dei byte, con un cifrario classico o post-quantistico |
| Security | Decrypt data | Rilegge dati che sono stati cifrati |
| Security | Hash data | Calcola un'impronta dei dati con SHA-2 |
| Security | Sign data | Firma i dati con una chiave privata |
| Security | Check signature | Verifica una firma rispetto a una chiave pubblica |
| Security | Exchange key | Concorda una chiave condivisa con l'altra parte |
| Security | Key from password | Deriva una chiave da una password con PBKDF2 |
| Security | Start TCP server | Ascolta le connessioni su IPv4 e IPv6, con una modalità sicura opzionale |
| Security | Connect over TCP | Apre una connessione a un server, con una modalità sicura opzionale |
| Security | Send over TCP | Invia un messaggio su una connessione |
| Security | Receive over TCP | Legge il messaggio successivo da una connessione |
| Email | Open mailbox | Si connette a una casella come client con SMTP, IMAP o POP3 |
| Email | Fetch email | Legge i messaggi dalla casella, con un filtro |
| Email | Compose email | Costruisce un messaggio con il suo corpo e i suoi allegati |
| Email | Deliver email | Invia un messaggio composto attraverso la connessione |
| Email | Parse email | Analizza un messaggio ricevuto nelle sue parti |
| Email | Filter email | Ordina i messaggi in arrivo con regole |
| Email | Start email server | Riceve messaggi con SMTP su IPv4 e IPv6 |
| Email | Receive email | Prende il messaggio successivo ricevuto dal server |
| Mathematics | Evaluate formula | Calcola la formula scritta dall'utente nel passo precedente |
| Mathematics | Derive or integrate | Pendenza di una funzione, o area sotto la curva |
| Mathematics | Compute matrices | Prodotto, inversa e determinante, dopo il controllo delle dimensioni |
| Mathematics | Find shortest way | Percorso più breve tra due punti di un grafo |
| Mathematics | Draw random numbers | Numeri estratti tra due limiti, per una prova o un gioco |
| Mathematics | Compute percentage | Parte di un tutto: Part / Total * 100 |
| Mathematics | Round number | Meno cifre: round(Price, 2) |
| Mathematics | Compare numbers | Il più grande o il più piccolo: max(First, Second) |
| Physics | Compute motion | Posizione e velocità successive di un corpo dalle sue forze |
| Physics | Compute circuit | Tensione e corrente in ogni parte di un circuito |
| Physics | Trace light | Percorso della luce attraverso lenti e specchi |
| Physics | Compute wave | Altezza di un'onda in ogni luogo e istante |
| Physics | Compute force | Massa per accelerazione: Mass * 9.81 |
| Physics | Compute energy | Energia di un corpo in moto: 0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | Forza su una superficie: Force / Area |
| Physics | Convert temperature | Da Celsius a Fahrenheit: Celsius * 9 / 5 + 32 |
| Biology | Read sequence | Legge una sequenza di DNA, RNA o proteina, come un file FASTA |
| Biology | Align sequences | Trova ciò che due sequenze hanno in comune |
| Biology | Translate sequence | Trasforma il DNA in RNA e in una proteina |
| Biology | Count cells | Conta e misura le cellule di un'immagine |
| Biology | Compute growth | Dimensione successiva di una popolazione da crescita e limite |
| Biology | Record observation | Conserva in una tabella ciò che si è visto, con la data |
| Biology | Find sample | Trova i campioni che rispettano una condizione |
| Biology | Compute concentration | Quantità in un volume: Mass / Volume |
| Communication | Send message | Invia un messaggio a una persona o a un gruppo, con una connessione cifrata |
| Communication | Receive messages | Legge i nuovi messaggi di una conversazione |
| Communication | Start call | Chiama una persona, dopo il permesso dell'utente per microfono e fotocamera |
| Communication | Send file | Invia un file scelto dall'utente, con l'avanzamento |
| Communication | Add contact | Aggiunge una persona alla tabella dei contatti |
| Communication | Find contact | Trova una persona nella tabella dei contatti |
| Communication | Delete message | Rimuove il messaggio scelto |
| Communication | Invite by email | Apre il programma di posta con un invito |
| IoT | List serial ports | Nomi delle porte seriali e USB del computer, uno per riga |
| IoT | Open serial port | Connette un dispositivo: Arduino, ESP32, ricevitore GPS, bilancia, strumento |
| IoT | Close serial port | Disconnette il dispositivo |
| IoT | Send over serial | Invia una riga al dispositivo, per esempio LED ON |
| IoT | Read serial line | La riga arrivata, o la prossima |
| IoT | Read sensor value | Prende un numero in ciò che il dispositivo ha inviato, per esempio temp=21.5 |
| IoT | Send over MQTT | Invia un messaggio agli oggetti connessi tramite un server MQTT |
| IoT | Read from MQTT | Aspetta il prossimo messaggio di un oggetto connesso |
| IoT | Record measurement | Conserva in una tabella il valore di un sensore |
| IoT | Read last measurements | Legge i valori conservati |
| IoT | Convert measurement | Valore grezzo in un'unità: Raw * 3.3 / 4095 |
| IoT | Call device | Interroga un dispositivo che ha un indirizzo web |
| IoT | Switch device | Accende o spegne un dispositivo con un server MQTT |
| Maps | Read GPS position | Latitudine e longitudine da un ricevitore GPS, da una riga o da una posizione scritta |
| Maps | Distance between points | Chilometri tra due posizioni GPS, sulla superficie della Terra |
| Maps | Show on map | Segna una posizione su una mappa e la mostra |
| Maps | Save place | Conserva una posizione col nome in una tabella |
| Maps | Find places | Legge i luoghi salvati che rispettano una condizione |
| Maps | Delete place | Rimuove il luogo scelto |
| Maps | Compute travel time | Ore di un viaggio: Distance / Speed |
| Maps | Convert distance | Da chilometri a miglia: Kilometers * 0.621371 |
| General | Show message | Informa l'utente |
| General | Instruction | Qualsiasi altro passo, descritto con parole tue |

## Appendice D. Componenti facoltativi

| Linguaggio | Componente | Licenza |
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
| C# | QuestPDF | **A pagamento**: commerciale, edizione community gratuita a certe condizioni |
| C# | Telerik UI | **A pagamento**: commerciale |
| C# | DevExpress | **A pagamento**: commerciale |
| C# | Syncfusion | **A pagamento**: commerciale, edizione community gratuita a certe condizioni |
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
| TypeScript | AG Grid Enterprise | **A pagamento**: commerciale |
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

## Appendice E. Le parole dell'interfaccia

Le parole dell'interfaccia in inglese, come nelle immagini, e in italiano, quando questa lingua è scelta in alto a destra.

| English | Italiano |
| --- | --- |
| ACTIONS | AZIONI |
| ADD OR CHANGE | AGGIUNGI / MODIFICA |
| ADD READY-MADE SCREENS | AGGIUNGI SCHERMATE PRONTE |
| ADD TO PROJECT | AGGIUNGI |
| ADD TO THE NEW PROJECT | AGGIUNGI AL NUOVO PROGETTO |
| ADD TO THE PROJECT | AGGIUNGI AL PROGETTO |
| AGENTS | AGENTI |
| AI | IA |
| ALL GROUPS | TUTTI I GRUPPI |
| ANOTHER QUESTION | ALTRA DOMANDA |
| APPLICATIONS | APPLICAZIONI |
| ASK AI TO FIX | CORREGGI CON IA |
| Ask an AI for help | Chiedere aiuto a un'IA |
| BACK | INDIETRO |
| Biology | Biologia |
| BROWSE | SFOGLIA |
| CallPanel | Pannello chiamata |
| CANCEL | ANNULLA |
| CHECK | VERIFICA |
| CircuitEditor | Editor di circuiti |
| CODE AGENT | AGENTE CODICE |
| COLORS | COLORI |
| CLAUDE TOOLS | TOOL CLAUDE |
| CLOSE | CHIUDI |
| Communication | Comunicazione |
| ContactPicker | Scelta contatto |
| CONTENT | CONTENUTO |
| ConversationList | Conversazioni |
| CREATE ITS SCREENS | CREA LE SUE SCHERMATE |
| CREATE PROJECT | CREA IL PROGETTO |
| CREATE REST API SERVER | CREA SERVER REST API |
| CREATE THE FILE | CREA IL FILE |
| CREATE | CREA |
| Dark blue | Blu scuro |
| Dark mode | Modalità scura |
| DATA | DATI |
| DECLINE AND QUIT | RIFIUTA ED ESCI |
| DEFINITION | DEFINIZIONE |
| DELETE FUNCTION | ELIMINA FUNZIONE |
| DELETE LINK | ELIMINA LINK |
| DELETE SCREEN | ELIMINA SCHERMO |
| DELETE THE TABLE | ELIMINA LA TABELLA |
| DELETE | ELIMINA |
| DESIGN | DISEGNO |
| DeviceSwitch | Interruttore del dispositivo |
| DeviceTable | Tabella dei dispositivi |
| DUPLICATE | DUPLICA |
| EASY | FACILE |
| EASY ASSISTANCE | ASSISTENZA FACILE |
| EquationEditor | Editor di equazioni |
| EXAMPLES | ESEMPI |
| EXECUTE | ESEGUI |
| EXPERT | ESPERTO |
| EXPORT DESIGN ONLY | SOLO IL DISEGNO |
| EXPORT | ESPORTA |
| FILE | FILE |
| FINALIZE | FINALIZZA |
| FOLDER MISSING | CARTELLA ASSENTE |
| FUNCTIONS | FUNZIONI |
| GENERATE | GENERA |
| GeometryCanvas | Figura geometrica |
| GO TO THE NEXT PAGE | VAI ALLA PAGINA SEGUENTE |
| GpsInput | Inserimento GPS |
| GraphCanvas | Grafo |
| I ACCEPT | ACCETTO |
| IMPORT A PROGRAM | IMPORTA UN PROGRAMMA |
| Light blue | Azzurro chiaro |
| Light mode | Modalità chiara |
| MAKE SOMETHING ELSE HERE | CREA ALTRO QUI |
| Maps | Mappe |
| NEW MODEL | NUOVO |
| CARD | SCHEDA |
| PUT IT IN THE FIELD | METTI NEL CAMPO |
| SensorGauge | Indicatore del sensore |
| SerialConnection | Connessione seriale |
| SerialMonitor | Monitor seriale |
| Show the links | Mostra i link |
| TRAIN AGAIN OR CHANGE | RIADDESTRA O MODIFICA |
| PLUG IT IN A SCREEN | METTI IN UNA SCHERMATA |
| TOOL OF THE AGENTS | STRUMENTO DEGLI AGENTI |
| OPEN ITS PAGE | APRI LA PAGINA |
| OPEN IT IN OLLAMA | VEDI SU OLLAMA |
| VOTE | VOTO |
| Run the tests of the program first | Eseguire prima i test del programma |
| IMPORT A PROJECT | IMPORTA UN PROGETTO |
| IMPORT THIS EXAMPLE | IMPORTA QUESTO ESEMPIO |
| IMPORT | IMPORTA |
| IN PROGRESS | IN CORSO |
| INSTALL | INSTALLA |
| InstrumentDial | Quadrante |
| LAUNCH | AVVIA |
| LEAVE FOR THE AGENT | LASCIA ALL'AGENTE |
| LINKS | LEGAMI |
| LIST INSTALLED | ELENCA INSTALLATI |
| LIVE PREVIEW | ANTEPRIMA DAL VIVO |
| LOCK | BLOCCA |
| LOCKED | BLOCCATO |
| Mathematics | Matematica |
| MessageBox | Casella messaggio |
| MessageList | Elenco messaggi |
| MicroscopeView | Vista al microscopio |
| MODELS | MODELLI |
| NEW DATABASE | NUOVO DATABASE |
| NEW FIELD | NUOVO CAMPO |
| NEW FUNCTION | NUOVA FUNZIONE |
| NEW INDEX | NUOVO INDICE |
| NEW PROJECT | NUOVO PROGETTO |
| NEW TABLE | NUOVA TABELLA |
| NEW VERSION | NUOVA VERSIONE |
| NEXT | AVANTI |
| NO | NO |
| NumberInput | Campo numerico |
| OPEN EDITOR | APRI EDITOR |
| OPEN IN BROWSER | APRI NEL BROWSER |
| OPEN WORKSPACE | APRI IL PROGETTO |
| OPEN | APRI |
| OpticsBench | Banco ottico |
| OscilloscopeView | Oscilloscopio |
| PACKAGE | PACCHETTO |
| PALETTE | TAVOLOZZA |
| Physics | Fisica |
| PlateGrid | Piastra a pozzetti |
| PopulationPlot | Curva di popolazione |
| PresenceLight | Spia di presenza |
| PROJECT | PROGETTO |
| PROJECTS | PROGETTI |
| PROPERTIES | PROPRIETÀ |
| QuantityInput | Campo di grandezza |
| QUICK CREATION | CREAZIONE RAPIDA |
| READ THE FILE | LEGGI IL FILE |
| REFRESH | AGGIORNA |
| REMOVE | RIMUOVI |
| RENAME | RINOMINA |
| ResultBox | Risultato |
| RUN | ESEGUI |
| RUNNING | IN CORSO |
| SAVE | SALVA |
| SequenceAlignment | Allineamento |
| SequenceEditor | Editor di sequenze |
| SIMPLE | SEMPLICE |
| SOURCE FOLDER | CARTELLA SORGENTE |
| SpeciesTree | Albero delle specie |
| SQL OF THE DESIGN | SQL DEL DISEGNO |
| SQL | SQL |
| START AGAIN | RICOMINCIA |
| START TRAINING | AVVIA ADDESTRAMENTO |
| START WITH THIS SCREEN | INIZIA CON QUESTA SCHERMATA |
| STOP | FERMA |
| STRUCTURE | STRUTTURA |
| SYNCHRONIZE | SINCRONIZZA |
| TEST | PROVA |
| TrajectoryView | Traiettoria |
| TRY THIS FUNCTION | PROVA QUESTA FUNZIONE |
| TRY THIS SCREEN | PROVA QUESTA SCHERMATA |
| TRY | PROVA |
| UNLOCK | SBLOCCA |
| UPDATE THE FILE | ADEGUA IL FILE |
| VectorGrid | Griglia di vettori |
| VIEW PAGE | VEDI LA PAGINA |
| VIEW PROCESS | VEDI IL PROCESSO |
| VIEW SCREEN | VEDI LA SCHERMATA |
| VIEW | VISTA |
| VIEWER | VISORE |
| WHOLE DESIGN | DISEGNO INTERO |
| WIDE VIEW | LARGA |
| WORKING PROGRAM | PROGRAMMA PRONTO |
| WRITE THE PROGRAM | SCRIVI IL PROGRAMMA |
| WRITE WITH AI | SCRIVI CON L'IA |
| YES | SÌ |
| AiChat | Chat IA |
| AiModel | Modello IA |
| AppBar | Barra dell'app |
| ApprovalList | Approvazioni |
| AudioMixer | Mixer audio |
| AuditLog | Registro di controllo |
| BarcodeScanner | Lettore di codici |
| BiometricLogin | Accesso biometrico |
| BottomTabs | Schede in basso |
| BudgetTable | Tabella budget |
| Button | Pulsante |
| CalendarView | Calendario |
| CameraView | Fotocamera |
| Chart | Grafico |
| CheckBox | Casella di controllo |
| ColorPanel | Colori |
| ComboBox | Elenco a discesa |
| Condition | Condizione |
| CurrencyConverter | Convertitore di valute |
| DataGrid | Tabella |
| DatePicker | Data |
| DialogueBox | Riquadro di dialogo |
| DocumentList | Elenco documenti |
| Drawer | Menu laterale |
| EffectsPanel | Effetti |
| EmployeeTable | Tabella dipendenti |
| Equalizer | Equalizzatore |
| Event | Evento |
| ExportPanel | Pannello esportazione |
| FileDialog | Scelta file |
| FileViewer | Visore di file |
| Finalize | Finalizza |
| FloatingButton | Pulsante mobile |
| FormulaEditor | Editor di formule |
| FunctionPlot | Grafico di funzione |
| GameCanvas | Area di gioco |
| GameMenu | Menu di gioco |
| GitHub repository | Repository GitHub |
| HealthBar | Barra vita |
| Heatmap | Mappa di calore |
| Histogram | Istogramma |
| Hud | Info di gioco |
| Image | Immagine |
| Instruction | Istruzione |
| Inventory | Inventario |
| InvoiceEditor | Editor di fatture |
| KpiTile | Indicatore chiave |
| Label | Etichetta |
| LedgerTable | Libro contabile |
| LevelMeter | Livello sonoro |
| LevelSelector | Scelta livello |
| ListBox | Elenco |
| LoanCalculator | Calcolo prestito |
| LoginForm | Modulo di accesso |
| Loop | Ciclo |
| MCP server | Server MCP |
| MapView | Mappa |
| MatrixGrid | Matrice |
| MediaBin | File importati |
| Menu | Menu |
| Minimap | Minimappa |
| MoleculeViewer | Visore di molecole |
| MotionSensor | Sensore di movimento |
| Notification | Notifica |
| Objects of the project | Oggetti del progetto |
| Opened by | Aperta da |
| Panel | Pannello |
| PasswordBox | Password |
| PortfolioTable | Tabella portafoglio |
| PrintPreview | Anteprima di stampa |
| ProgressBar | Barra di avanzamento |
| RadioButton | Pulsante di opzione |
| RecorderPanel | Registratore |
| RoleMatrix | Matrice dei ruoli |
| ScatterPlot | Grafico a dispersione |
| Scheduler | Pianificatore |
| ScoreBoard | Classifica |
| SensorInput | Sensore |
| SettingsForm | Impostazioni |
| ShareButton | Pulsante condividi |
| SignatureBox | Firma |
| SimulationView | Vista simulazione |
| Slider | Cursore |
| SpectrumPlot | Spettro |
| SpriteView | Sprite |
| Start from | Parti da |
| StatisticsPanel | Pannello statistiche |
| StatusBar | Barra di stato |
| StockTable | Tabella scorte |
| SubtitleEditor | Editor di sottotitoli |
| SurfacePlot | Superficie 3D |
| SwipeList | Elenco a scorrimento |
| Tabs | Schede |
| Text | Testo |
| TextArea | Testo lungo |
| TextBox | Casella di testo |
| TextViewer | Visore di testo |
| TileMap | Mappa a tessere |
| Timeline | Timeline |
| TransitionsPanel | Transizioni |
| TreeView | Vista ad albero |
| UnitConverter | Convertitore di unità |
| UserTable | Tabella utenti |
| VideoPlayer | Lettore video |
| VirtualJoystick | Joystick virtuale |
| WaveformView | Forma d'onda |
| WebRequest | Richiesta web |
| What it does | Che cosa fa |
| Working programs | Programmi pronti |

## Appendice F. Le proprietà

Le proprietà di ogni oggetto, oltre a nome, testo e dimensione. Una proprietà vuota lascia la scelta a Claude Code.

| Oggetto | PROPERTIES |
| --- | --- |
| Schermata di un'applicazione desktop | **Title** (Titolo), **Background color** (Colore dello sfondo), **Color theme** (Tema dei colori), **First screen** (Prima schermata), **Sign-in required** (Accesso obbligatorio), **Role allowed** (Ruolo ammesso), **When it opens** (Quando si apre), **The user can resize it** (L'utente può cambiarne la dimensione), **Place at the opening** (Posizione all'apertura), **Maximized at the opening** (Ingrandita all'apertura), **Close button** (Pulsante di chiusura), **Icon** (Icona), **Background image** (Immagine di sfondo), **Smallest width** (Larghezza minima), **Smallest height** (Altezza minima), **Scroll bars when needed** (Barre di scorrimento se servono), **When it closes** (Alla chiusura), **Ask before losing changes** (Chiedi prima di perdere le modifiche), **Refresh every, in seconds** (Aggiorna ogni, in secondi), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
| Collegamento tra schermate | **How it opens** (Come si apre), **Close the first screen** (Chiudi la prima schermata), **The user can go back** (L'utente può tornare indietro), **Transition** (Transizione), **Values to pass, one per line** (Valori da passare, uno per riga), **Only when** (Solo quando), **Question before the action** (Domanda prima dell'azione), **Keyboard shortcut** (Scorciatoia da tastiera), **Role allowed** (Ruolo ammesso), **Duration of the transition in milliseconds** (Durata della transizione in millisecondi), **Values to bring back, one per line** (Valori da riportare, uno per riga), **Load the second screen in advance** (Carica in anticipo la seconda schermata), **Message when it is refused** (Messaggio in caso di rifiuto), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
| Ogni plug | **Font size** (Dimensione del testo), **Bold** (Grassetto), **Alignment** (Allineamento), **Text color** (Colore del testo), **Background color** (Colore dello sfondo), **When the window grows** (Quando la finestra cresce), **Visible** (Visibile), **Enabled** (Attivato), **Tooltip** (Suggerimento), **Tab order** (Ordine di tabulazione), **Font** (Carattere), **Italic** (Corsivo), **Border color** (Colore del bordo), **Border thickness** (Spessore del bordo), **Rounded corners** (Angoli arrotondati), **Opacity in percent** (Opacità in percentuale), **Inner margin** (Margine interno), **Pointer** (Puntatore), **Visible only when** (Visibile solo se), **Enabled only when** (Attivo solo se), **Message when the value is refused** (Messaggio quando il valore è rifiutato), **Keep the value for the next start** (Conserva il valore per il prossimo avvio), **Name for screen readers** (Nome per i lettori di schermo), **Identifier for the tests** (Identificatore per i test), **Remarks for the developer** (Note per lo sviluppatore) |
| Label<br>Etichetta | **Data shown** (Dato mostrato), **On several lines** (Su più righe) |
| Button<br>Pulsante | **Question before the action** (Domanda prima dell'azione), **Keyboard shortcut** (Scorciatoia da tastiera), **Started by Enter** (Avviato da Invio), **Role allowed** (Ruolo ammesso) |
| TextBox<br>Casella di testo | **Data shown** (Dato mostrato), **Value at the start** (Valore iniziale), **Hint in the empty field** (Aiuto nel campo vuoto), **Required** (Richiesto), **Read only** (Sola lettura), **Maximum length** (Lunghezza massima), **Format to check** (Formato da controllare) |
| PasswordBox<br>Password | **Hint in the empty field** (Aiuto nel campo vuoto), **Required** (Richiesto), **Minimum length** (Lunghezza minima) |
| TextArea<br>Testo lungo | **Data shown** (Dato mostrato), **Value at the start** (Valore iniziale), **Hint in the empty field** (Aiuto nel campo vuoto), **Required** (Richiesto), **Read only** (Sola lettura), **Maximum length** (Lunghezza massima) |
| CheckBox<br>Casella di controllo | **Data shown** (Dato mostrato), **Checked at the start** (Spuntato all'inizio) |
| RadioButton<br>Pulsante di opzione | **Data shown** (Dato mostrato), **Checked at the start** (Spuntato all'inizio), **Group** (Gruppo) |
| ComboBox<br>Elenco a discesa | **Data shown** (Dato mostrato), **Table** (Tabella), **Items, one per line** (Voci, una per riga), **Value at the start** (Valore iniziale), **Required** (Richiesto), **Other values allowed** (Altri valori ammessi) |
| ListBox<br>Elenco | **Table** (Tabella), **Items, one per line** (Voci, una per riga), **Several choices** (Più scelte) |
| DataGrid<br>Tabella | **Table** (Tabella), **Columns, one per line** (Colonne, una per riga), **Sort by column** (Ordina per colonna), **Filter** (Filtro), **Read only** (Sola lettura), **Several choices** (Più scelte), **Rows per page** (Righe per pagina) |
| TreeView<br>Vista ad albero | **Table** (Tabella), **Items, one per line** (Voci, una per riga), **Several choices** (Più scelte) |
| DatePicker<br>Data | **Data shown** (Dato mostrato), **Required** (Richiesto), **First date** (Prima data), **Last date** (Ultima data) |
| Slider<br>Cursore | **Data shown** (Dato mostrato), **Minimum** (Minimo), **Maximum** (Massimo), **Value at the start** (Valore iniziale), **Step size** (Incremento) |
| ProgressBar<br>Barra di avanzamento | **Data shown** (Dato mostrato), **Minimum** (Minimo), **Maximum** (Massimo), **Value at the start** (Valore iniziale) |
| Image<br>Immagine | **File**, **Size of the image** (Dimensione dell'immagine), **Description for screen readers** (Descrizione per i lettori di schermo) |
| Chart<br>Grafico | **Table** (Tabella), **Kind of chart** (Tipo di grafico), **Horizontal axis** (Asse orizzontale), **Vertical axis** (Asse verticale), **Legend** (Legenda), **Refresh every, in seconds** (Aggiorna ogni, in secondi) |
| TextViewer<br>Visore di testo | **Data shown** (Dato mostrato), **Copy button** (Pulsante di copia) |
| Tabs<br>Schede | **Items, one per line** (Voci, una per riga) |
| FileViewer<br>Visore di file | **File extensions allowed** (Estensioni di file ammesse) |
| Scheduler<br>Pianificatore | **Repeat every, in seconds** (Ripeti ogni, in secondi), **Start with the program** (Avvia con il programma) |
| WebRequest<br>Richiesta web | **Method** (Metodo), **Address** (Indirizzo), **Headers, one per line** (Intestazioni, una per riga), **Time limit in seconds** (Limite di tempo in secondi) |
| AiModel<br>Modello IA | **Model** (Modello), **Instructions** (Istruzioni), **Time limit in seconds** (Limite di tempo in secondi) |
| AiChat<br>Chat IA | **Model** (Modello), **Instructions** (Istruzioni), **Keep the conversation** (Conserva la conversazione) |
| Finance<br>Finanza | **Table** (Tabella), **Read only** (Sola lettura), **Currency** (Valuta), **Decimals** (Decimali) |
| Science<br>Scienza | **Table** (Tabella), **Unit** (Unità), **Decimals** (Decimali), **Horizontal axis** (Asse orizzontale), **Vertical axis** (Asse verticale), **Refresh every, in seconds** (Aggiorna ogni, in secondi) |
| Administration<br>Amministrazione | **Table** (Tabella), **Read only** (Sola lettura), **Role allowed** (Ruolo ammesso), **Refresh every, in seconds** (Aggiorna ogni, in secondi) |
| Video and audio<br>Video e audio | **File**, **Start with the program** (Avvia con il programma), **Repeat** (Ripeti), **Volume in percent** (Volume in percentuale) |
| Games<br>Giochi | **File**, **Frames per second** (Immagini al secondo) |
| SensorGauge<br>Indicatore del sensore | **Data shown** (Dato mostrato), **Minimum** (Minimo), **Maximum** (Massimo), **Value at the start** (Valore iniziale) |
| DeviceSwitch<br>Interruttore del dispositivo | **Data shown** (Dato mostrato), **Checked at the start** (Spuntato all'inizio) |
| DeviceTable<br>Tabella dei dispositivi | **Table** (Tabella), **Columns, one per line** (Colonne, una per riga), **Sort by column** (Ordina per colonna), **Filter** (Filtro), **Read only** (Sola lettura), **Several choices** (Più scelte), **Rows per page** (Righe per pagina) |
| SerialConnection<br>Connessione seriale | **Speed in bauds** (Velocità in baud), **Role allowed** (Ruolo ammesso) |
| MapView<br>Mappa | **Table** (Tabella), **Latitude field** (Campo della latitudine), **Longitude field** (Campo della longitudine), **Name field** (Campo del nome), **Position at the start** (Posizione all'inizio), **Line between the points** (Linea tra i punti), **Map background** (Sfondo della mappa), **Address of another background** (Indirizzo di un altro sfondo) |
| GpsInput<br>Inserimento GPS | **Data shown** (Dato mostrato), **Value at the start** (Valore iniziale), **Hint in the empty field** (Aiuto nel campo vuoto), **Required** (Richiesto), **Read only** (Sola lettura) |
| Menu | **Items, one per line** (Voci, una per riga) |
| FileDialog<br>Scelta file | **File extensions allowed** (Estensioni di file ammesse), **Several files** (Più file) |
| Link<br>Collegamento | **Address** (Indirizzo), **Open in a new tab** (Apri in una nuova scheda) |
| NavBar<br>Barra di navigazione | **Items, one per line** (Voci, una per riga) |
| Form<br>Modulo | **Table** (Tabella), **Question before the action** (Domanda prima dell'azione) |
| FileUpload<br>Invio file | **File extensions allowed** (Estensioni di file ammesse), **Several files** (Più file), **Maximum size in MB** (Dimensione massima in MB), **Required** (Richiesto) |
| Mobile | **Message when the permission is asked** (Messaggio alla richiesta del permesso) |
| Richiesta di un'API web | **Sign-in required** (Accesso obbligatorio), **Role allowed** (Ruolo ammesso), **Request body** (Corpo della richiesta), **Response** (Risposta), **Success code** (Codice di riuscita), **Requests per minute** (Richieste al minuto), **Keep the answer, in seconds** (Conserva la risposta, in secondi), **Time limit in seconds** (Limite di tempo in secondi), **Format of the answer** (Formato della risposta), **Error answers** (Risposte di errore), **Query parameters, one per line** (Parametri di query, uno per riga), **Maximum size in MB** (Dimensione massima in MB), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
| Funzione | **When it runs** (Quando si esegue), **Repeat every, in seconds** (Ripeti ogni, in secondi), **In the background** (In secondo piano), **Parameters, one per line** (Parametri, uno per riga), **Result** (Risultato), **Message when it fails** (Messaggio se fallisce), **Time limit in seconds** (Limite di tempo in secondi), **Role allowed** (Ruolo ammesso), **Only one at a time** (Solo una alla volta), **The user can stop it** (L'utente può fermarla), **Undo everything when it fails** (Annulla tutto se fallisce), **Example of a call and its result** (Esempio di chiamata e suo risultato), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
| Ogni passo | **Keep the result as** (Conserva il risultato come), **If it fails** (Se fallisce), **Number of tries** (Numero di tentativi), **Active** (Attivo), **Only when** (Solo quando), **Wait before, in milliseconds** (Attendi prima, in millisecondi), **Message when it fails** (Messaggio se fallisce), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
| Read value<br>Leggi valore | **Required** (Richiesto) |
| Set value<br>Imposta valore | **Value** (Valore) |
| Open screen<br>Apri schermata | **Values to pass, one per line** (Valori da passare, uno per riga) |
| Read data<br>Leggi dati | **Table** (Tabella), **Condition** (Condizione), **Sort by** (Ordina per), **Maximum number of rows** (Numero massimo di righe) |
| Write data<br>Scrivi dati | **Table** (Tabella), **What to write** (Che cosa scrivere), **Values to pass, one per line** (Valori da passare, uno per riga) |
| Delete data<br>Elimina dati | **Table** (Tabella), **Condition** (Condizione), **Question before the action** (Domanda prima dell'azione) |
| Condition<br>Condizione | **Condition** (Condizione) |
| Loop<br>Ciclo | **For each** (Per ogni), **Number of times** (Numero di volte), **Stop when** (Ferma quando) |
| Calculate<br>Calcola | **Formula**, **Decimals** (Decimali) |
| Call API<br>Chiama API | **Method** (Metodo), **Address** (Indirizzo), **Headers, one per line** (Intestazioni, una per riga), **Request body** (Corpo della richiesta), **Time limit in seconds** (Limite di tempo in secondi) |
| Ask model<br>Chiedi al modello | **Question** (Domanda), **Time limit in seconds** (Limite di tempo in secondi) |
| Run agent<br>Esegui agente | **Question** (Domanda), **Time limit in seconds** (Limite di tempo in secondi) |
| Check permission<br>Verifica permesso | **Role allowed** (Ruolo ammesso) |
| Send email<br>Invia e-mail | **To** (A), **Subject** (Oggetto), **Question before the action** (Domanda prima dell'azione) |
| Schedule task<br>Pianifica attività | **Repeat every, in seconds** (Ripeti ogni, in secondi) |
| Compose email | **To** (A), **Subject** (Oggetto) |
| Open serial port<br>Apri la porta seriale | **Port name** (Nome della porta), **Speed in bauds** (Velocità in baud) |
| Send over serial<br>Invia sulla seriale | **Text to send** (Testo da inviare) |
| Read serial line<br>Leggi una riga seriale | **Time limit in seconds** (Limite di tempo in secondi) |
| Read sensor value<br>Leggi il valore di un sensore | **Name of the value** (Nome del valore), **Time limit in seconds** (Limite di tempo in secondi) |
| Send over MQTT<br>Invia con MQTT | **Address** (Indirizzo), **Topic** (Argomento MQTT), **Text to send** (Testo da inviare), **User name** (Nome utente), **Environment variable of the password** (Variabile d'ambiente della password), **Time limit in seconds** (Limite di tempo in secondi) |
| Read from MQTT<br>Leggi da MQTT | **Address** (Indirizzo), **Topic** (Argomento MQTT), **User name** (Nome utente), **Environment variable of the password** (Variabile d'ambiente della password), **Time limit in seconds** (Limite di tempo in secondi) |
| Read GPS position<br>Leggi la posizione GPS | **Time limit in seconds** (Limite di tempo in secondi) |
| Distance between points<br>Distanza tra i punti | **From** (Da), **To** (A) |
| Show on map<br>Mostra sulla mappa | **Position** (Posizione) |
| Show message<br>Mostra messaggio | **Message** (Messaggio), **Kind of message** (Tipo di messaggio) |
| Collegamento tra passi | **Followed when** (Seguito quando), **Condition** (Condizione), **Priority** (Priorità), **Wait in milliseconds** (Attesa in millisecondi), **Values to pass, one per line** (Valori da passare, uno per riga), **Active** (Attivo), **Remarks for the developer** (Note per lo sviluppatore) |
| File | **Back up** (Copia di sicurezza), **Copies to keep** (Copie da conservare), **Separator** (Separatore), **Read only** (Sola lettura), **Create the tables** (Crea le tabelle), **First rows to add** (Prime righe da aggiungere), **Text encoding** (Codifica del testo), **Encrypted file** (File cifrato), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
| Server di database | **Port** (Porta), **Schema**, **User name** (Nome utente), **Environment variable of the password** (Variabile d'ambiente della password), **Encrypted connection** (Connessione cifrata), **Maximum number of connections** (Numero massimo di connessioni), **Time limit in seconds** (Limite di tempo in secondi), **Read only** (Sola lettura), **Create the tables** (Crea le tabelle), **First rows to add** (Prime righe da aggiungere), **Text encoding** (Codifica del testo), **Encrypted file** (File cifrato), **Write in the log** (Scrivi nel registro), **Remarks for the developer** (Note per lo sviluppatore) |
