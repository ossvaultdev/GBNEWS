# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | **Italiano** | [Español](../es/README.md) | [Português](../pt/README.md) | [中文](../zh/README.md) | [日本語](../ja/README.md) | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> L'interfaccia e i documenti inglesi sono il riferimento: le traduzioni sono state scritte da Claude e non sono state verificate da persone madrelingua.

MCPSoftMaker è un programma grafico e un server MCP per Claude Code. Disegni un programma con uno schermo visivo, e Claude Code scrive il suo codice sorgente in un vero progetto sul tuo disco. Funziona su Windows, Linux e macOS.

![Un negozio disegnato in MCPSoftMaker: il disegno, la tavolozza e le proprietà](design.png)

| Documento | Contenuto |
| --- | --- |
| [Guida all'installazione](Installation.md) ([PDF](Installation.pdf)) | Come scaricare e installare il programma, e collegarlo a Claude |
| [Guida per l'utente](UserGuide.md) ([PDF](UserGuide.pdf)) | Come installare e usare il programma, passo per passo |
| [Guida di riferimento](Guide.md) ([PDF](Guide.pdf)) | Ogni pagina, opzione, formato e limite |
| [Esempi](../../Examples/README.md) | 77 progetti da importare (in inglese) |
| [Tutte le lingue](../README.md) | I documenti in undici lingue |

**Versione demo.** Questi programmi di installazione contengono la versione demo di MCPSoftMaker: tutte le funzioni, per 10 minuti. Poi si aspettano 10 minuti prima di riavviarla. I 10 minuti continuano quando la finestra è chiusa, e il server MCP li condivide. I progetti sono salvati, e i programmi che crei non hanno limiti di tempo.

## Creare un programma in pochi minuti, con o senza Claude Code

Scrivi ciò che il programma gestisce, guarda le sue schermate mentre scrivi, provale, poi fai clic su RUN. MCPSoftMaker scrive da solo il codice sorgente per i framework C# e per Python (Tkinter, Flask, Bottle, FastAPI); Claude Code, o tu, potete scrivere il resto o andare oltre.

- **QUICK CREATION**: una riga per ogni cosa da gestire, come `Customers: Name, Email`. Le tabelle, i loro legami, le schermate o le route, e le funzioni sono create subito.
- **Anteprima**: VIEW SCREEN, VIEW PAGE o VIEW PROCESS, in basso a destra, esegue il disegno con righe di esempio prima che esista il codice.
- **WRITE THE PROGRAM**: il disegno diventa vero codice C# o Python, senza alcuna IA. Il tuo codice non viene mai modificato.
- **Un altro linguaggio**: in RUN, lo stesso disegno parte anche negli altri linguaggi del suo tipo di programma, come Python per una finestra C#.
- **PACKAGE**: crea installatori per Windows, Linux e macOS, firmati se vuoi, con le stesse pagine di quello di MCPSoftMaker.
- **Prima schermata**: scegli la schermata che si apre per prima, anche con RUN. VIEW ridisegna l'albero del progetto a partire da essa.
- **DEFINITION**: un doppio clic o un clic destro su un oggetto mostra che cos'è, i suoi legami, tutte le sue proprietà e azioni.
- **Più database**: legami tra le loro tabelle, indici per una lettura più veloce, e un visore, VIEWER, che li disegna tutti.
- **Schermate pronte**: 127 insiemi in dodici campi, tra cui finanza, sistema, rete, OS e comunicazione. Il puntatore mostra un'immagine di ognuno. Ognuno dei dodici settori ha almeno dieci serie.
- **Scienze e messaggi**: plug, passi e schermate pronte per matematica, fisica, biologia e comunicazione, con formule che calcolano davvero.
- **Quattro temi**: chiaro, scuro, azzurro e blu scuro, con il piccolo disegno in alto a destra.
- **Dispositivi e mappe**: leggi un sensore o comanda una scheda via USB, porta seriale o MQTT, con un dispositivo simulato per iniziare; mostra punti GPS su una mappa e misura le distanze.
- **DELETE**: elimina un progetto, la sua cartella e il suo repository GitHub, dopo una conferma.

![VIEW SCREEN](../images/preview.png)

![VIEW SCREEN](../images/devices-preview.png)

*L'esempio SensorStation nell'anteprima, con un dispositivo simulato. Mappa: © OpenStreetMap contributors.*

## Visita in immagini

**1. Parti da un esempio o da un nuovo progetto.** 30 esempi sono programmi completi con i loro test e 47 sono bozze da modificare e da far scrivere.

![La pagina EXAMPLES](../images/examples.png)

**2. Disegna le schermate e di' che cosa succede.** Una funzione è una catena di passi; una condizione ha due percorsi.

![La pagina FUNCTIONS](../images/functions.png)

**3. Chiedi a Claude Code di scrivere il programma.** Legge il disegno, scrive il codice, lo compila e lo prova.

![La pagina CODE AGENT](../images/claude-code.png)

**4. Avvialo, provalo e finalizzalo.** In qualsiasi momento, dal primo minuto del progetto.

![La pagina RUN](../images/run.png)

**5. Darlo ad altre persone.** PACKAGE crea gli installatori, con una firma se la vuoi.

![PACKAGE](../images/package.png)

**6. Usa i programmi finiti.** Un clic li avvia, e i programmi web mostrano il loro output.

![La pagina APPLICATIONS](../images/applications.png)

**7. Gestisci tutti i progetti.** Duplica, rinomina, esporta in un solo file, importa e rimuovi.

![La pagina PROJECTS](../images/projects.png)

## Funzionalità

- **Nuovo progetto**: applicazione desktop, server web, API web o applicazione mobile in C#, Python, TypeScript, JavaScript, Java, Rust o C++. Ogni framework mostra la sua licenza e i componenti a pagamento sono segnalati. Test, GitHub Actions, Dockerfile, licenza e README sono facoltativi o inclusi.
- **Importa un programma**: porta un programma scritto al di fuori di MCPSoftMaker. Riconosce il linguaggio e il framework, verifica che MCPSoftMaker possa compilarlo, mostra una finestra di convalida e, dopo la tua conferma, lo copia in un nuovo progetto, avvia un repository Git e può inviarlo a GitHub. Gli output di compilazione, le cache e i file che possono contenere segreti vengono esclusi. Le sue schermate, i collegamenti, le funzioni, i dati e i modelli sono letti dal codice e disegnati in MCPSoftMaker.
- **Con o senza Claude Code**: progettazione, generazione dell'impalcatura, modifica nel tuo editor, esecuzione, esportazione e importazione funzionano tutte senza Claude Code. Serve solo per far scrivere un programma da MCPSoftMaker dalla pagina CODE AGENT.
- **Prima in locale**: il progetto vive in una cartella locale con un repository Git. Un repository GitHub esistente può essere collegato e sincronizzato.
- **Editor**: trova Visual Studio Code, Cursor, Visual Studio e Rider, e installa le estensioni del linguaggio in Visual Studio Code e Cursor.
- **Spazi di lavoro**: uno spazio di lavoro per progetto, in gruppi. Un albero mostra tutto il progetto. Uno spazio di lavoro può essere bloccato.
- **EASY, SIMPLE ed EXPERT**: tre pulsanti in alto a destra scelgono la vista. EASY è per chi non ha mai creato un programma: ogni pagina si spiega da sola, e **EASY ASSISTANCE** crea con te, una domanda alla volta, con esempi e l'aiuto di un'IA quando ce n'è una. SIMPLE, la vista del primo avvio, mostra solo ciò che serve a un piccolo programma. EXPERT mostra tutte le pagine e le opzioni.
- **DESIGN**: trascina i plug (controlli o endpoint) su una schermata, spostali e ridimensionali, poi trascina da un punto arancione a un altro plug per collegarli.
- **LINKS**: mappa delle finestre, delle finestre figlie MDI, degli spazi di lavoro, delle finestre di dialogo, delle pagine o delle risorse, e dei collegamenti tra loro.
- **FUNCTIONS**: passi collegati tra loro e agli oggetti del progetto.
- **Proprietà e azioni**: schermate, plug, collegamenti, funzioni, passi e dati hanno le proprie proprietà, impostate prima che Claude Code scriva il codice. Il menu ACTIONS fa subito i lavori comuni: duplicare, allineare, invertire un collegamento, inserire un passo, ordinare.
- **DATA**: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV o XML, con le tabelle. SQLite e i file di dati possono essere creati nella cartella del progetto. Un editor costruisce le tabelle, mostra e modifica le righe del file, ed esegue comandi SQL.
- **MODELS**: una procedura guidata (Scenario, Data, Train, Evaluate, Use) che addestra un piccolo modello sul tuo computer: generazione di testi, classificazione di testi, domande e risposte, previsione di un numero o gruppi di testi. Usa anche i modelli di Ollama e 24 micro modelli di Microsoft e di altre aziende, riaddestra un modello e combina più modelli in uno solo.
- **AGENTS**: agenti IA semplici o ricorsivi per il tuo programma, con Claude o Ollama.
- **CLAUDE TOOLS**: skill, subagenti, hook e server MCP per Claude Code.
- **CODE AGENT**: un prompt che invia il disegno e la tua richiesta a Claude Code.
- **Scelta dell'agente**: in ogni momento, l'elenco a sinistra sceglie chi scrive il codice: Claude Code, Codex (ChatGPT), Mistral Vibe, GitHub Copilot, Gemini CLI, Cursor e altri 16, un tuo comando, o una pagina web come ChatGPT o Le Chat.
- **COLORS** (COLORI): temi già pronti, o i tuoi colori per lo sfondo, i testi e i pulsanti, per un plug, una schermata o tutto il programma, nelle finestre e nelle pagine web.
- **RUN**: avvia e prova il programma in qualsiasi momento, installa i pacchetti dei progetti Python e Node.js, e apre un programma web nel browser. Dopo un errore, un clic prepara la richiesta che chiede a Claude Code di correggerlo.
- **APPLICATIONS**: i programmi finalizzati, con versione e note, da avviare, fermare, aggiornare o rimuovere.
- **PROJECTS**: duplica, rinomina, esporta, importa o rimuovi i progetti del database. Un progetto esportato è un solo file `.softmaker`, con o senza il codice sorgente. I segreti e i file ignorati da Git ne restano fuori.
- **Undici lingue**: l'interfaccia si avvia in inglese. L'elenco in alto a destra la cambia in francese, tedesco, italiano, spagnolo, portoghese, cinese, giapponese, arabo, russo o hindi, e ogni pagina conserva la stessa disposizione.
- **EXAMPLES**: 77 progetti per tutti i framework, nella cartella [Examples](../../Examples/README.md).

### Applicazioni desktop

| Linguaggio | Framework |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

I programmi WPF e Windows Forms si avviano solo su Windows. Linux e macOS possono comunque compilarli. Un progetto .NET MAUI richiede un'installazione in più, che chiede i diritti di amministratore: `dotnet workload install maui-windows`.

### Siti web e API web

| Linguaggio | Sito web | API web |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django, Flask con Jinja2, FastAPI con Jinja2, Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React (TSX o JSX), Vue (Vite), Express con EJS | Express, Fastify |
| Java | Spring Boot con Thymeleaf | Spring Boot REST, Javalin |
| Rust | Axum con Askama | Axum |
| C++ | Drogon con pagine CSP (CMake) | Crow (CMake) |

- **Django** è fornito con il suo sito di amministrazione e SQLite. Su un vero server, imposta `DJANGO_SECRET_KEY`, `DJANGO_ALLOWED_HOSTS` e, dietro HTTPS, `DJANGO_TRUSTED_ORIGINS`.
- **React** usa Vite. Le pagine funzionano nel browser: i loro dati vengono da un'API web. Il Dockerfile le serve con nginx.

### Applicazioni mobili

| Framework | Linguaggio | Funziona su |
| --- | --- | --- |
| Avalonia | C# | Android, iPhone e computer |
| .NET MAUI | C# | Android e iPhone |
| Blazor PWA | C# | Il browser di qualsiasi telefono, senza store |
| Kivy | Python | Android e iPhone |
| Expo | TypeScript | Android e iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android, iPhone e computer |

Il README di ogni progetto dà i comandi per un telefono. Android richiede l'Android SDK e Java; un iPhone richiede un Mac con Xcode.

### Plug per settore e schermate pronte

Le tavolozze di DESIGN e FUNCTIONS hanno plug e passi per scienza, amministrazione, finanza, video e audio, giochi, e-mail e mobile. **ADD READY-MADE SCREENS** disegna le schermate, i collegamenti e le funzioni di un intero settore. Sono un disegno: Claude Code scrive poi il loro codice.

![DESIGN: Physics](../images/science.png)

![DESIGN: Colori](../images/colors.png)

### Codice C# aggiunto al progetto

Questo codice non ha bisogno né di MCPSoftMaker né di Windows. Un programma in un altro linguaggio lo chiama attraverso il server REST.

| Progetto | Contenuto |
| --- | --- |
| `<Name>.Models` | I modelli addestrati e i client Ollama, senza alcun pacchetto |
| `<Name>.Agents` | Gli agenti IA, con i loro limiti (turni, livelli, agenti, token, minuti) e le approvazioni |
| `<Name>.Api` | Server REST per i modelli e gli agenti |
| `<Name>.Security` | La libreria di sicurezza fatta in casa: cifrari, TCP e l'ML-KEM post-quantistico, senza alcun pacchetto |

Un agente Claude usa l'API di Claude, che è fatturata separatamente da Claude Code:

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

Il suo modello predefinito, Claude Opus 5.6, richiede una conservazione dei dati di 30 giorni. Se Claude rifiuta una richiesta, può rispondere un modello di riserva.

### Sicurezza, cifratura e comunicazione

A un progetto si può dare una libreria di sicurezza fatta in casa, **senza pacchetto esterno**, scritta per C# e per Rust. Viene copiata nel progetto come `<Name>.Security` (un modulo Rust `security`), e le tavolozze DESIGN e FUNCTIONS ottengono passi di sicurezza (cifrare, decifrare, calcolare un'impronta, firmare, verificare una firma, scambiare una chiave, derivare una chiave da una password, oltre al server TCP, connettere, inviare e ricevere).

| Parte | Contenuto |
| --- | --- |
| Cifrari | AES-256-GCM e ChaCha20-Poly1305 (autenticati), password PBKDF2, SHA-2, HMAC; in C# anche RSA-OAEP, ECDH ed ECDSA |
| Post-quantistico | ML-KEM-768 (FIPS 203), scritto da zero su un Keccak fatto in casa, con un involucro che lo unisce a un cifrario veloce. Le versioni C# e Rust coincidono byte per byte |
| Comunicazione | Un client e un server TCP su IPv4 e IPv6 insieme, con una modalità sicura opzionale: TLS in C#, un canale cifrato con ML-KEM in Rust |

I cifrari comuni in C# usano la crittografia integrata nella piattaforma, che è collaudata; l'ML-KEM post-quantistico e gli hash sono fatti in casa, così un programma non dipende da nulla di esterno. La crittografia fatta in casa è fornita per questo prodotto; verificatela prima di un uso ad alto rischio.

Un progetto C# può anche essere **offuscato e protetto** alla finalizzazione:

- **Offusca** nasconde le stringhe di testo in chiaro del programma. Il lavoro è fatto su una copia, così il vostro sorgente non è mai modificato, e i punti in cui una stringa non può diventare una chiamata (costanti, attributi, etichette `case`, stringhe interpolate, letterali e grezze) sono lasciati intatti.
- **Anti-manomissione** costruisce una versione Release irrobustita (senza simboli, senza supporto al debugger), fa sì che il programma finito rifiuti di essere eseguito sotto un debugger, e lo sigilla con il proprio hash così che una modifica successiva del file venga notata. Un programma gestito non può conservare un vero segreto: questo ferma quindi la manomissione occasionale e il debug ordinario, non un reverse-engineer paziente.

Scegliete le opzioni quando create un progetto, o aggiungetele più tardi con lo strumento `add_security`.

### E-mail

La tavolozza FUNCTIONS ha un gruppo **Email** perché un programma possa usare la posta come client, come server o entrambi: aprire una casella e inviare con SMTP, recuperare e leggere con IMAP o POP3, comporre un messaggio con i suoi allegati, eseguire un server che riceve con SMTP su IPv4 e IPv6, ed elaborare la posta in arrivo analizzandola e filtrandola con regole. Claude Code li scrive con la libreria di posta del progetto, come MailKit per C#; il design registra solo l'intento e i nomi, mai un account né una password.

## Avvio

Scarica il programma di installazione del tuo sistema dalla cartella [Installation](../../Installation), poi segui la [guida all'installazione](Installation.md). Il codice sorgente è in un repository privato.

## Uso da Claude Code

Claude può aprire l'interfaccia, importare un esempio, creare, duplicare ed esportare progetti, aggiungere schermate, controlli, collegamenti, fonti di dati, funzioni, schermate pronte, modelli, agenti, un server REST e strumenti di Claude Code, leggere un disegno, ed eseguire le richieste salvate con **LEAVE FOR THE AGENT**. L'interfaccia aperta mostra le sue modifiche entro due secondi.

## Che cosa può fare Claude Code

**GENERATE** avvia Claude Code nella cartella del progetto, con il tuo account e i suoi limiti d'uso. Può modificare i file ed eseguire i comandi di compilazione, di test e di pacchetti del linguaggio. Gli altri comandi sono rifiutati. Rileggi il codice prima di pubblicarlo.

## Limiti

- MCPSoftMaker è compilato, installato e provato su Windows, Linux (Ubuntu) e macOS da GitHub Actions. Su macOS vengono eseguiti tutti i test tranne quello che verifica che la disposizione sia la stessa in tutte le lingue, che dipende dalla misura del testo del sistema. Su Linux e macOS nessuno ha ancora usato la sua finestra a mano. Un altro sistema Unix, come FreeBSD, richiede una versione di .NET 11 apposita, e non è stato provato.
- Su Linux e macOS, **STOP** chiude subito un programma finalizzato con una finestra, senza chiedere di salvare.
- RUN e FINALIZE sono stati provati con progetti C#, Python e Rust. I comandi per Node.js e Java non sono stati provati da RUN. Un'applicazione per telefono non può essere finalizzata.
- I programmi che MCPSoftMaker scrive da solo sono stati costruiti e provati con i framework C#. La versione mobile è stata provata solo su un computer.
- I programmi che Claude Code scrive a partire dai 47 esempi di progettazione non sono stati testati.
- Un progetto importato contiene codice che può essere stato scritto da qualcun altro: eseguilo solo se ti fidi del suo autore.
- Il repository GitHub deve già esistere: MCPSoftMaker non lo crea.
- Un conflitto di sincronizzazione non è mai forzato: è annullato e va risolto in un editor.
- Il disegno viene letto dal codice quando si importa un programma. Le modifiche fatte dopo nel codice non appaiono nell'interfaccia.
- I progetti C#, Django, Flask, FastAPI, React, Express, Swing e Spring Boot, Tkinter, PySide6, Electron, la versione desktop di Avalonia mobile, la PWA, Expo e i progetti Rust sono stati compilati o provati. La finestra Kivy e il progetto Java per Android non sono ancora stati eseguiti.
- I Dockerfile e i workflow GitHub Actions non sono ancora stati eseguiti.
- Nessuna applicazione è ancora stata installata su un telefono. Il codice Android, iPhone e MAUI mobile si compila, ma i pacchetti da installare non sono stati prodotti.
- .NET MAUI per computer è stato compilato e avviato su Windows, non su un Mac.
- Gli agenti sono stati provati con server Claude e Ollama simulati, non con i servizi reali.
- Un piccolo modello addestrato imita lo stile dei tuoi testi: non conosce fatti. I modelli multimodali sono usati tramite Ollama, non creati.
- Il server REST risponde solo al computer locale e non ha accesso con password. Aggiungine uno, con HTTPS, prima di pubblicarlo.
- I database su server sono descritti nel disegno; Claude Code scrive la connessione.
- I programmi Python che MCPSoftMaker scrive sono stati provati su Windows, con Python 3.13.
- Gli installatori di PACKAGE sono stati creati su Windows per i tre sistemi. Quelli di Windows sono stati provati: installazione e disinstallazione. Quelli di Linux e macOS non sono stati avviati, quelli dei programmi Rust non sono stati creati, e la firma di Apple non è stata provata.

## Archiviazione e sicurezza

Gli spazi di lavoro sono salvati in `softmaker.db` (SQLite), nella cartella dei dati:

| Sistema | Cartella dei dati |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux e altri Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

Imposta `MCPSOFTMAKER_DB` per usare un altro file. I programmi C# e Rust finalizzati sono nella cartella `apps`, accanto. Non scrivere mai una password in un prompt o in una fonte di dati: nessuno dei due è cifrato. Il disegno è scritto anche in `.softmaker/DESIGN.md` nel progetto, quindi è inviato al suo repository GitHub.

## Struttura

- `src/MCPSoftMaker.Core`: metadati, file dei progetti, pacchetti, esecuzione, applicazioni, modelli, agenti, Git, editor e Claude Code. `Portable` e `Templates` contengono il codice copiato nei progetti.
- `src/MCPSoftMaker`: interfaccia Avalonia, e server MCP con `--mcp`.
- `Examples`: una cartella per ogni esempio, copiata accanto al programma.
- `Install`: il programma di installazione grafico in stile procedura guidata per Windows, Linux e macOS.
- `Documents`: i documenti in undici lingue, una cartella per ogni traduzione. `python build.py` scrive i loro file PDF.
- `tests/MCPSoftMaker.Tests`: nucleo, pacchetti, interfaccia (mouse simulato), server MCP, codice generato ed esempi. `Screenshots.cs` ridisegna le immagini delle guide.

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

I `GeneratedCodeTests` e gli `ExampleRunTests` compilano ed eseguono progetti reali, e richiedono diversi minuti. I secondi hanno bisogno di Python 3, e di Rust per i suoi esempi. GitHub Actions esegue tutti i test su Windows, Linux e macOS. Per i soli test rapidi, aggiungi `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.
