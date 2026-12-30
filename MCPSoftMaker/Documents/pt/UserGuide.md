# MCPSoftMaker: guia do utilizador

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | [Deutsch](../de/UserGuide.md) | [Italiano](../it/UserGuide.md) | [Español](../es/UserGuide.md) | **Português** | [中文](../zh/UserGuide.md) | [日本語](../ja/UserGuide.md) | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> A interface e os documentos em inglês são a referência: as traduções foram escritas pelo Claude e não foram verificadas por falantes nativos.

Como instalar o MCPSoftMaker e depois criar, executar, partilhar e usar os seus programas, passo a passo. Para a descrição de cada página, opção e formato, leia o [guia de referência](Guide.md).

![A página DESIGN de um projeto](design.png)

*Um espaço de trabalho: os projetos, a árvore do design, a paleta, o ecrã desenhado e as propriedades.*

## 1. O que pode fazer com ele

O MCPSoftMaker cria programas sem que escreva o código. Desenha os ecrãs, as ligações e as funções com um ecrã visual. Depois, o Claude Code escreve o código-fonte num projeto real no seu disco, que pode executar, testar, alterar e publicar.

Escreva o que o programa gere, veja os seus ecrãs enquanto escreve, experimente-os e clique em RUN. O MCPSoftMaker escreve sozinho o código-fonte para os frameworks C#; o Claude Code, ou você, podem escrever o resto ou ir mais longe.

| Quer | Leia |
| --- | --- |
| Instalar o programa | Capítulo 2 |
| Ver um programa a funcionar em cinco minutos | Capítulo 3 |
| Fazer o seu próprio programa | Capítulos 4 a 7 |
| Guardar, copiar ou partilhar um projeto | Capítulo 8 |
| Usar os seus programas terminados todos os dias | Capítulo 9 |
| Trabalhar a partir de uma conversa com o Claude | Capítulo 10 |
| Resolver um problema | Capítulo 12 |

## 2. Instalar

### 2.1 O que é preciso

| Ferramenta | Necessária para | Verificar num terminal |
| --- | --- | --- |
| Windows 10 ou 11, Linux com um ambiente gráfico, ou macOS | MCPSoftMaker |  |
| SDK .NET 11, https://dotnet.microsoft.com | Os projetos C# | `dotnet --version` |
| Git, https://git-scm.com | O histórico de cada projeto | `git --version` |
| Claude Code, ou a sua extensão para Visual Studio Code, com a sessão iniciada | Escrever os programas. Os exemplos completos não precisam dele | `claude --version` |

Cada linguagem precisa das suas próprias ferramentas. Instale só as que usa:

| Linguagem | Instale |
| --- | --- |
| C# | Mais nada. Para .NET MAUI num computador, execute uma vez como administrador: `dotnet workload install maui-windows` |
| Python | Python 3 de https://www.python.org |
| TypeScript ou JavaScript | Node.js de https://nodejs.org |
| Java | Um JDK Java e o Maven, https://maven.apache.org |
| Rust | Rust a partir de https://rustup.rs. No Windows, o seu instalador propõe também as ferramentas C++ do Visual Studio: aceite-as |
| Android application | Android Studio, que traz o Java e o SDK Android |
| Local language models | Ollama, https://ollama.com |

**Não tem de as instalar.** Quando escolhe uma linguagem ausente, em **NEW PROJECT** ou na lista de **RUN**, uma janela mostra o que falta, quem o publica, quanto é transferido aproximadamente e o comando exato. Clique em **INSTALL NOW** para instalar, ou em **NOT NOW** para continuar sem ela: **CREATE PROJECT** e **RUN** funcionam como antes, e **RUN** volta a propor.

![INSTALL NOW](../images/language-setup.png)

*A janela mostra o que será instalado antes de algo começar.*

O MCPSoftMaker usa o winget no Windows, o Homebrew num Mac e o gestor de pacotes do sistema no Linux; o seu sistema pode pedir a sua autorização ou a sua palavra-passe. Se esta ferramenta faltar, **WEBSITE** abre a página do editor. As ferramentas C++ da Microsoft são grandes: cerca de 2,5 GB. Esta janela não instala o Android Studio.

Diga ao Git quem é, uma vez por computador:

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 Obter o programa

Transfira o instalador do seu sistema da pasta [Installation](../../Installation) e siga o [guia de instalação](Installation.md). O código-fonte está num repositório privado.

**Demonstração e chave de licença.** Estes instaladores contêm a versão normal do MCPSoftMaker. Sem chave de licença é uma demonstração: todas as funções, durante 10 minutos. Depois espera 10 minutos antes de a iniciar de novo. Os 10 minutos continuam a contar com a janela fechada, e o servidor MCP partilha-os. Os seus projetos ficam guardados, e os programas que cria não têm limite de tempo. Com uma chave de licença, introduzida no arranque, não há limite de tempo. Se tem o programa anterior «MCPSoftMaker Demo», desinstale-o: os seus projetos ficam.

### 2.3 Instalá-lo com um ícone

Depois de instalar o MCPSoftMaker, inicie-o pelo seu ícone:

| Sistema | Ícone | Pasta do programa |
| --- | --- | --- |
| Windows | No ambiente de trabalho | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux e outros Unix | No menu das aplicações. Num terminal: `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | Na pasta Aplicações da sua pasta pessoal | `~/Applications/MCPSoftMaker.app` |

### 2.4 Escolher a sua língua

Abra a lista em cima à direita da janela: inglês, francês, alemão, italiano, espanhol, português, chinês, japonês, árabe, russo ou hindi. Toda a interface muda de imediato, e a sua escolha é guardada para a próxima vez.

O que escreve, os exemplos e os desenhos ficam como estão. Os documentos dão as palavras da interface em inglês, como nas suas imagens; o anexo E de cada [guia de referência](Guide.md) traduzido dá-as na sua língua.

O botão com um pequeno desenho (sol, lua, nuvem ou estrela), ao lado da lista de línguas, abre os quatro temas da janela: **Light mode** (claro), **Dark mode** (escuro), **Light blue** (azul claro) e **Dark blue** (azul escuro). Esta escolha também é guardada.

![DESIGN](../images/design-sky.png)

*O tema Light blue.*

![DESIGN](../images/design-night.png)

*O tema Dark blue.*

### 2.5 Ligá-lo ao Claude Code

É opcional: permite criar e alterar designs a partir de uma conversa (capítulo 10).

O instalador fá-lo quando **Claude Code** está marcado. Para o fazer manualmente:

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Reinicie o Claude Code e peça: «abre o MCPSoftMaker».

### 2.6 Atualizar

Feche o MCPSoftMaker e as sessões do Claude Code que o usam e, depois, instale a nova versão.

Os seus projetos são conservados. A base de dados de uma versão anterior é atualizada sozinha no primeiro arranque.

### 2.7 Desinstalar

1. Inicie o instalador e clique em **Desinstalar**: remove o programa, o seu ícone e o servidor MCP.
2. Para apagar também a lista dos seus projetos, os seus designs e os programas finalizados, apague a pasta de dados: `%LOCALAPPDATA%\MCPSoftMaker` no Windows, `~/.local/share/MCPSoftMaker` no Linux, `~/Library/Application Support/MCPSoftMaker` no macOS. As pastas dos seus projetos estão noutro lugar e ficam.

## 3. Primeiros passos: executar um exemplo em cinco minutos

![A página EXAMPLES](../images/examples.png)

*Os exemplos, com o que fazer com cada um e o que ele contém.*

1. Clique em **EXAMPLES**, à esquerda.
2. Escolha **Working programs** na primeira lista e depois **ContactsApi**. O lado direito explica o exemplo.
3. Mantenha o nome ou escreva o seu, escolha a pasta local (**local folder**) e clique em **IMPORT THIS EXAMPLE**. O projeto recebe a sua própria pasta lá dentro.
4. O espaço de trabalho do projeto abre-se. Clique em **RUN** na barra preta e depois no botão **RUN**.
5. A primeira compilação demora um pouco mais. Quando o servidor está pronto, aparece **OPEN IN BROWSER**: clique nele.
6. Clique em **STOP** quando terminar.

Há 77 exemplos:

- **WORKING PROGRAM** (30): o código e os seus testes estão incluídos. Não precisam de conta Claude.
- **DESIGN** (47): os ecrãs, as ligações, as funções e os dados estão desenhados, e o projeto começa com um primeiro ecrã vazio. Altere o design como quiser e deixe o Claude Code escrever o programa (capítulo 6).

Um exemplo **DESIGN** é uma estrutura, não um programa acabado. Depois da importação, abra **CODE AGENT**, clique em **WHOLE DESIGN** e depois em **GENERATE** para obter o programa acabado. O MCPSoftMaker lembra-lho.

![Dois exemplos no navegador](../images/example-sites.png)

*Dois exemplos completos: PollSite (C#, Blazor) e QuizSite (Python, FastAPI).*

Bons exemplos para começar:

| Exemplo | Aprende |
| --- | --- |
| Calculator, TaskList, TextEditor | Como é organizado um pequeno programa de secretária |
| NotesSite, Guestbook | Um site web que guarda dados |
| ContactsApi, WeatherStationApi | Uma API web e os seus testes |
| InventoryAdmin | Um site com uma página de administração. Crie primeiro a sua conta: veja o seu guia |
| PointOfSale | Um design completo, com uma condição que tem dois caminhos |
| DocumentAssistant, ResearchTeam | Um agente de IA num programa |

A [lista dos exemplos](../../Examples/README.md) descreve-os todos (em inglês).

## 4. Criar o seu próprio projeto

![A página NEW PROJECT](../images/new-project.png)

*NEW PROJECT: o nome, o lugar, a tecnologia e as opções.*

1. Clique em **NEW PROJECT**.
2. Escreva um nome (**name**): 2 a 50 letras, algarismos, "-" ou "_", a começar por uma letra.
3. Escreva uma descrição (**description**) numa ou duas frases. O Claude Code lê-a: diga quem usa o programa e para quê.
4. Escolha a pasta local (**local folder**). O MCPSoftMaker recusa uma pasta de projeto que já contém alguma coisa, por isso nada do que é seu é substituído.
5. Um repositório GitHub (**GitHub repository**) é opcional. Já tem de existir, de preferência vazio.
6. Escolha a linguagem (**language**), o tipo de projeto (**type of project**) e o **framework**.
7. Assinale as opções de que precisa e clique em **CREATE PROJECT**.

O projeto é um pequeno programa que já arranca. Pode verificá-lo logo: clique em **RUN**.

### EASY, SIMPLE ou EXPERT

![A vista SIMPLE](../images/new-project-simple.png)

*NEW PROJECT na vista SIMPLE.*

Três botões em cima à direita na janela escolhem a vista:

- **EASY** (FÁCIL): Para quem nunca fez um programa. NEW PROJECT só pede o nome, o que o programa gere e o seu tipo. Depois, cada página diz para que serve, com palavras simples, e oferece o botão **EASY ASSISTANCE**.
- **SIMPLE**: A vista do primeiro arranque. Só pede o nome, a descrição, a pasta, a linguagem, o tipo e o armazenamento, e tem cinco páginas: DESIGN, LINKS, DATA, CODE AGENT e RUN. O MCPSoftMaker escolhe o resto.
- **EXPERT**: Todas as opções e todas as páginas. Este guia descreve esta vista.

Pode mudar em qualquer momento: nada se perde, e a escolha é mantida para a próxima vez. Deixe o ponteiro dois segundos sobre um framework ou um componente para ler para que serve. As opções do GitHub não estão marcadas no início: marque-as quando o projeto estiver no GitHub.

### EASY ASSISTANCE

O botão **EASY ASSISTANCE** (AJUDA FÁCIL) abre um assistente que cria consigo na página aberta, uma pergunta de cada vez. Está nas nove páginas: DESIGN, LINKS, FUNCTIONS, DATA, MODELS, AGENTS, CLAUDE TOOLS, CODE AGENT e RUN. O botão só aparece na vista EASY.

![EASY](../images/easy.png)

*A vista EASY: a página explica-se sozinha.*

1. Clique em **EASY ASSISTANCE** e escolha o que quer fazer. Uma escolha que ainda não é possível diz o que falta.
2. Responda à pergunta, ou clique num exemplo e altere-o, e depois clique em **NEXT** (SEGUINTE). **BACK** (VOLTAR) volta à pergunta anterior.
3. Leia o resumo e clique no botão em baixo à direita. Nada muda no projeto antes deste clique.
4. Clique em **GO TO THE NEXT PAGE** (IR PARA A PÁGINA SEGUINTE) para continuar, ou em **MAKE SOMETHING ELSE HERE** (FAZER OUTRA COISA AQUI) para ficar.

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE: uma pergunta, os seus exemplos e a ajuda de uma IA.*

À direita, **Ask an AI for help** (Pedir ajuda a uma IA) responde às suas perguntas sobre a página. O assistente usa a IA que encontra neste computador: o seu agente de código ou um modelo do Ollama. A IA recebe a descrição da página e do seu programa, os nomes dos seus ecrãs e tabelas e as suas respostas, e não altera nada. **PUT IT IN THE FIELD** (PÔR NO CAMPO) copia a proposta para a sua resposta. Sem uma IA neste computador, a pergunta é copiada para a IA do seu navegador. O assistente também funciona sem nenhuma IA.

### Criação rápida

Em **What does the program manage?**, escreva uma coisa por linha e depois os seus campos, ou escolha um exemplo na lista. Os ecrãs aparecem logo à direita:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

O MCPSoftMaker adivinha os tipos e as ligações pelos nomes: *Date* é uma data, e *Customer* em *Orders* aponta para *Customers*. Um tipo pode seguir um nome, como `Grade real`. Cria as tabelas, um menu, uma lista e um formulário para cada tabela, e as funções que pesquisam, guardam e eliminam; para uma API web, as rotas. Num projeto que já existe, use **QUICK CREATION** em **DESIGN**.

### Que tipo e que framework?

| Quer | Escolha |
| --- | --- |
| Um programa para Windows, Linux e Mac | GUI application, C#, Avalonia |
| Um programa Windows | GUI application, C#, WPF or Windows Forms |
| Um programa rápido num só ficheiro pequeno | Aplicação gráfica, servidor web ou API web, em Rust |
| Um programa simples em Python | GUI application, Python, Tkinter |
| Um site web com pouco JavaScript | Web server, C# Razor Pages, or Python Django |
| Páginas que mudam sem recarregar | Web server, Blazor or React |
| Um serviço para outros programas | Web API, ASP.NET Core Minimal API or FastAPI |
| Uma aplicação para qualquer telefone, sem loja de aplicações | Mobile application, C#, Blazor WebAssembly |
| Uma aplicação para Android e iPhone | Mobile application, Avalonia, .NET MAUI or Expo |

### Opções

| Opção | Assinale-a quando |
| --- | --- |
| Automated tests<br>Testes automáticos | Sempre, se puder: RUN e FINALIZE usam-nos para verificar o programa |
| Build on GitHub at each push<br>Compilação no GitHub a cada push | O projeto está no GitHub |
| Dockerfile | Vai publicar um servidor web num contentor |
| REST API server in C#<br>Servidor de API REST em C# | Outro programa ou um telefone tem de usar os seus modelos ou agentes |
| Ready-made screens<br>Ecrãs já preparados | Uma área lhe convém: ciência, administração, finanças, vídeo e áudio, jogos |
| AI agents, Claude Code tools<br>Agentes de IA, ferramentas do Claude Code | Já sabe quais quer. Ambos podem ser adicionados mais tarde |
| Security library<br>Biblioteca de segurança | O seu programa precisa de cifrar dados, comunicar por TCP, ou usar criptografia pós-quântica |
| Obfuscate, Anti-tamper (C#)<br>Ofuscar, Anti-adulteração (C#) | O programa C# acabado deve esconder as suas cadeias e recusar ser executado sob um depurador |

## 5. Desenhar o programa

Tudo é guardado enquanto trabalha: não há botão para guardar.

### 5.1 Ecrãs e plugs: DESIGN

1. Escolha um ecrã na árvore **PROJECT**.
2. Arraste um plug, como um botão ou uma tabela, da **PALETTE** para o ecrã. Um duplo clique também o adiciona. A lista por cima da paleta escolhe uma área.
3. Mova-o com o rato ou com as setas. Puxe o quadrado do canto inferior direito para mudar o seu tamanho. **Delete** retira-o.
4. À direita, dê-lhe um nome (**name**) claro (`SaveButton`, não `Button7`) e escreva o que faz (**what it does**) numa frase. É essa frase que o Claude Code segue.
5. **ADD READY-MADE SCREENS** desenha os ecrãs de toda uma área, que altera depois. Cada uma das doze áreas tem pelo menos dez conjuntos.

### 5.2 De um ecrã para outro: LINKS

![A página LINKS](../images/links.png)

*LINKS: o primeiro ecrã abre outros três.*

1. Arraste um tipo de ecrã da paleta para adicionar um ecrã.
2. Puxe o ponto laranja de um ecrã até outro: é criada uma ligação.
3. Clique na ligação para lhe dar um nome e escolher o botão que a abre.

### 5.3 O que acontece: FUNCTIONS

![A página FUNCTIONS](../images/functions.png)

*FUNCTIONS: um evento e depois os passos. A condição tem dois caminhos, «yes» e «no».*

1. Clique em **NEW FUNCTION** e dê-lhe um nome, por exemplo `SaveCustomer`.
2. Arraste os passos da paleta e ligue-os, do ponto laranja ao passo seguinte.
3. Para cada passo, escolha à direita o objeto que usa e escreva o detalhe.
4. Depois de uma **Condition**, chame às ligações `yes` e `no`.
5. Quando nenhum passo servir, use **Instruction** e descreva-o por palavras suas.

A lista por cima do desenho dá todas as funções do projeto, e **DELETE FUNCTION** elimina a escolhida. DESIGN e LINKS têm a mesma lista para os ecrãs e as ligações.

### 5.4 Dados: DATA

![A página DATA](../images/data.png)

*DATA: uma base de dados SQLite e as suas tabelas.*

Arraste um tipo de armazenamento para a zona e descreva uma tabela em cada linha:

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

Os tipos são integer (inteiro), real (decimal), text (texto), boolean (verdadeiro ou falso) e date (data). **CREATE THE FILE** escreve a base de dados SQLite, ou o ficheiro JSON, CSV ou XML. Nunca substitui um ficheiro existente.

O editor das tabelas está no meio da página:

| Botão | O que faz |
| --- | --- |
| STRUCTURE | As tabelas e os seus campos. |
| CONTENT | As linhas do ficheiro: ler, adicionar, alterar, eliminar. |
| SQL | Os comandos que criam as tabelas, e os seus próprios comandos. |
| READ THE FILE | Traz as tabelas do ficheiro para o desenho. |
| UPDATE THE FILE | Adapta a base de dados ao desenho. As linhas são mantidas, e antes é feita uma cópia. |
| WIDE VIEW | Esconde ou mostra os painéis ao lado do editor. |

![O editor das linhas](../images/data-content.png)

*CONTENT: as linhas de uma tabela, alteradas no próprio lugar.*

No texto de uma tabela, estas palavras podem seguir o tipo de um campo: `key` (chave), `required` (obrigatório), `unique` (único), `default` com um valor, e `references` com outra tabela e o seu campo:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

Nunca escreva uma palavra-passe aqui, nem num pedido: estes textos não são cifrados, e o design vai para o GitHub com o projeto.

Um projeto pode ter várias bases de dados: clique em **NEW DATABASE**. Um campo pode apontar para uma tabela de outra base, e uma linha que começa por `index` acelera a pesquisa por esses campos:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

A própria base de dados garante uma ligação dentro de um ficheiro. Numa ligação entre duas bases, é o programa que verifica. **VIEWER** desenha todas as bases, as suas tabelas, índices e ligações. **CREATE ITS SCREENS** cria a lista, o formulário e as funções das tabelas que ainda não os têm.

![VIEWER](../images/viewer.png)

*VIEWER: as tabelas das bases de dados e as ligações entre elas.*

### 5.5 Um modelo ou um agente

- **MODELS**: um assistente (Scenario, Data, Train, Evaluate, Use) que treina um pequeno modelo no seu computador: geração de texto, classificação de textos, perguntas e respostas, previsão de um número ou grupos de textos. Também usa os modelos do Ollama e 24 micromodelos da Microsoft e de outras empresas, volta a treinar um modelo e combina vários modelos num só.
- **Micro models**: uma lista oferece 24 pequenos modelos da Microsoft, Google, Meta, IBM e outros, que um computador comum executa com o Ollama. **OPEN ITS PAGE** e **OPEN IT IN OLLAMA** abrem as suas ligações. Um papel e alguns exemplos fazem dele um especialista.
- **TRAIN AGAIN OR CHANGE**: um modelo aprende novos dados e guarda o que sabe. O resultado compara as duas versões com os mesmos dados.
- **CARD**: cada modelo tem as suas etiquetas, as suas versões, a sua qualidade medida e o seu modo de utilização.
- **PLUG IT IN A SCREEN** e **TOOL OF THE AGENTS**: o modelo torna-se um plug com o seu próprio ecrã, ou uma ferramenta que os agentes do programa chamam.
- **Combined model**: ponha os modelos numa área de desenho e ligue as suas caixas. A resposta de um vai para o seguinte, uma palavra numa ligação escolhe o caminho, e **VOTE** guarda a resposta mais frequente. O resultado é um só modelo.
- **AGENTS** adiciona um agente de IA. Escolha **Assistant** ou **Researcher** em **Start from**, altere as suas instruções e os seus limites, e adicione-o.

![MODELS](../images/combine.png)

*MODELS: vários modelos combinados num só.*

Um agente Claude é faturado por cada utilização, com uma chave na variável `ANTHROPIC_API_KEY`. Um agente Ollama funciona no seu computador sem qualquer custo.

### 5.6 Propriedades e ações

As propriedades preparam o trabalho antes de o Claude Code escrever o código, e ele respeita-as. O botão **ACTIONS**, por cima das propriedades, faz logo os trabalhos habituais, sem o Claude Code. Alguns exemplos:

| Objeto | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Ecrã | **Title** (Título), **Color theme** (Tema de cores), **First screen** (Primeiro ecrã), **Sign-in required** (Início de sessão obrigatório) | **DUPLICATE** (DUPLICAR), **ADD A SCREEN OPENED BY THIS ONE** (ADICIONAR UM ECRÃ ABERTO POR ESTE), **WRITE THIS SCREEN WITH AI** (ESCREVER ESTE ECRÃ COM IA) |
| Plug | **Data shown** (Dado mostrado), **Required** (Obrigatório), **Format to check** (Formato a verificar), **Text color** (Cor do texto), **Keyboard shortcut** (Atalho de teclado) | **DUPLICATE** (DUPLICAR), **CENTER** (CENTRAR), **FULL WIDTH** (TODA A LARGURA), **ADD ITS FUNCTION** (ADICIONAR A SUA FUNÇÃO) |
| Ligação | **How it opens** (Como se abre), **Transition** (Transição), **Only when** (Só quando) | **REVERSE** (INVERTER), **ADD THE LINK BACK** (ADICIONAR A LIGAÇÃO DE VOLTA), **ADD THE BUTTON THAT OPENS IT** (ADICIONAR O BOTÃO QUE O ABRE) |
| Função e passo | **When it runs** (Quando é executada), **Keep the result as** (Guardar o resultado como), **If it fails** (Se falhar), **Number of tries** (Número de tentativas) | **DUPLICATE** (DUPLICAR), **ADD THE NEXT STEP** (ADICIONAR O PASSO SEGUINTE), **INSERT A STEP** (INSERIR UM PASSO), **ARRANGE THE STEPS** (ORDENAR OS PASSOS) |
| Dados | **First rows to add** (Primeiras linhas a adicionar), **Back up** (Cópia de segurança), **Encrypted connection** (Ligação cifrada) | **DUPLICATE** (DUPLICAR) |

### 5.7 Experimentar e definir

- **VIEW SCREEN**, **VIEW PAGE** ou **VIEW PROCESS**, em baixo à direita, abre a pré-visualização ao vivo: os botões, as listas e as funções trabalham com linhas de exemplo em memória. Nada é escrito no disco, e a pré-visualização segue as suas alterações.
- **Start with**, em baixo, escolhe o primeiro ecrã do programa. **RUN** abre-o primeiro.
- **VIEW**, por cima da árvore, mostra a hierarquia do programa a partir do primeiro ecrã: o que abre o quê, e as funções de cada parte.
- **DEFINITION**, em baixo à direita, ou um duplo clique ou um clique direito num objeto, abre a janela com todas as propriedades, ligações e ações.
- Em **LINKS**, o painel lista as ações do programa: o ecrã, o que inicia a ação, a ação e o ecrã que se abre. Uma pequena etiqueta em cada ligação diz o mesmo.
- Deixe o ponteiro dois segundos sobre uma ação para ler o que faz, e sobre um conjunto de ecrãs prontos para ver a sua imagem.
- A linha de baixo propõe o passo seguinte, com um botão que o faz.

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*A pré-visualização ao vivo: o programa funciona antes de o seu código ser escrito.*

### 5.8 Cores

O botão **COLORS** (CORES) de DESIGN muda as cores dos ecrãs e das páginas web, em SIMPLE e em EXPERT:

- Escolha um tema: claro, noite, oceano, floresta, pôr do sol, rosa, violeta, areia, ardósia ou alto contraste.
- Ou escolha a cor do fundo, dos textos e dos botões. **On every screen** (em todos os ecrãs) muda todo o programa de uma vez.
- Um plug tem a sua própria cor do texto (**Text color**) e do fundo (**Background color**) nas suas propriedades. **USE THESE COLORS EVERYWHERE** dá-as aos outros do mesmo tipo.

![DESIGN](../images/colors.png)

*DESIGN com as cores Oceano.*

Um texto sem cor própria continua legível: o MCPSoftMaker escolhe uma escura ou clara conforme o fundo. A pré-visualização e o programa que o MCPSoftMaker escreve usam as mesmas cores.

### 5.9 Um dispositivo ou um mapa

Para ler uma placa como um Arduino por USB:

1. Em DESIGN, coloque **SerialConnection**, **SensorGauge** e **SerialMonitor**. Ou clique em **ADD READY-MADE SCREENS** e escolha **Sensor station** (Estação de sensores) em Science.
2. Em FUNCTIONS, o passo **Read sensor value** obtém o número depois de um nome: `temp` na linha `temp=21.5`.
3. Clique em **VIEW SCREEN**: a pré-visualização usa um dispositivo simulado. No programa terminado, escolha a porta da sua placa, ou **Simulator**.

![VIEW SCREEN](../images/devices-preview.png)

*O exemplo SensorStation na pré-visualização, com um dispositivo simulado. Mapa: © OpenStreetMap contributors.*

Para mostrar lugares num mapa, dê a **MapView** uma tabela com latitude, longitude e nome. O conjunto pronto **Places on a map** (Lugares em um mapa), em Administration, faz isso por si.

![VIEW SCREEN](../images/map-preview.png)

*O exemplo PlacesMap. Mapa: © OpenStreetMap contributors.*

## 6. Mandar o Claude Code escrever o programa

![A página CODE AGENT](../images/claude-code.png)

*CODE AGENT: o seu pedido e depois a resposta.*

1. Abra **CODE AGENT**.
2. Clique em **WHOLE DESIGN** para pedir todo o programa, ou escreva um pedido mais pequeno, como: «Escreve a função Checkout e os seus testes».
3. Clique em **GENERATE**. O Claude Code lê o design, escreve os ficheiros, compila e testa.
4. Leia a resposta: diz o que funciona e o que falta.
5. Abra **RUN** e experimente o programa (capítulo 7).

Conselhos:

- Peça uma função de cada vez. O resultado é mais fácil de verificar e custa menos.
- Diga o que espera: «Um nome vazio tem de ser recusado com uma mensagem».
- **STOP** termina o trabalho. Os ficheiros já escritos são conservados.
- Leia o código antes de o publicar.

O Claude Code pode alterar os ficheiros do projeto e executar os seus comandos de compilação, de teste e de pacotes. Qualquer outro comando é recusado. Usa a sua conta Claude e os seus limites.

### Escolher o agente

A lista **Agent that writes the code** (Agente que escreve o código), à esquerda de cada página, escolhe o agente. Pode mudá-lo a qualquer momento: o design e o código ficam, e o agente seguinte continua a partir deles.

Alguns agentes só podem trabalhar se tiverem permissão para executar qualquer comando sem perguntar. O MCPSoftMaker não os inicia enquanto não marcar a caixa que o permite. Faça-o apenas num projeto que possa recuperar com o Git.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen e Kimi também podem ser usados como páginas web. Não conseguem ler a sua pasta: o MCPSoftMaker copia o pedido e o design, cola-os na página e depois põe os ficheiros da resposta na pasta do código-fonte.

Os outros agentes são iniciados como indicava a documentação dos seus fabricantes em dezembro de 2026, e podem mudar.

A tabela dos agentes, com a sua instalação, está no capítulo 11 do [guia de referência](Guide.md).

### Sem o Claude Code

Num projeto C#, **RUN** escreve o programa a partir do desenho antes de o iniciar, e **WRITE THE PROGRAM** fá-lo a qualquer momento. Não é precisa nenhuma IA nem conta. Funciona com Avalonia (computador e móvel), WPF, Windows Forms, Razor Pages, MVC, Blazor Server, Minimal API, Controllers e FastEndpoints, e com SQLite, JSON e CSV.

| Pasta | Conteúdo |
| --- | --- |
| `src/<Name>/Designed` | O que o MCPSoftMaker escreve: tabelas, ecrãs, ligações, funções, rotas. É reescrito após cada alteração do desenho. Um ficheiro que você altera aqui fica como o deixou |
| `src/<Name>/Custom` | O que é seu: quem pode iniciar sessão, plugs especiais, passos especiais. É escrito uma vez e depois nunca alterado |
| `tests/<Name>.Tests/DesignTests.cs` | Os testes do desenho |

A lista por baixo dos botões diz o que falta completar, com o ficheiro. Uma condição ou um cálculo tem de ser uma fórmula, como `Stock > 0` ou `Price * Quantity`: uma frase torna-se uma pergunta ao utilizador. Tudo o que exige início de sessão ou uma função fica fechado até você escrever quem tem o direito em `AppRights.cs`. Para as outras linguagens, para .NET MAUI e Blazor WebAssembly, e para ficheiros XML e servidores de bases de dados, use o Claude Code ou o seu editor.

**Também Python.** O mesmo funciona com Tkinter, Flask, Bottle e FastAPI (páginas ou rotas), com o Python do computador (3.10 ou posterior). As pastas são então `app/designed` e `app/custom`, e os testes estão em `tests/test_designed.py`.

O programa segue também estas propriedades: **First rows to add**, **Value at the start**, **Started by Enter** e **Keyboard shortcut**.

## 7. Executar, testar e finalizar

![A página RUN](../images/run.png)

*RUN: os testes de uma API web passaram.*

Pode abrir **RUN** em qualquer momento, desde o primeiro minuto do projeto.

| Botão | O que faz |
| --- | --- |
| RUN | Compila e inicia o programa. Da primeira vez, também instala os pacotes de um projeto Python ou Node.js, dentro da sua pasta |
| TEST | Executa os testes automáticos |
| STOP | Termina o programa. Fechar a sua janela faz o mesmo |
| PACKAGE | Cria os instaladores do programa para Windows, Linux e macOS |
| OPEN IN BROWSER | Aparece quando um programa web está pronto |
| ASK AI TO FIX | Aparece depois de uma falha. Prepara um pedido com o fim da saída: leia-o e clique em GENERATE |

Se o projeto tem um servidor de API REST, a lista à esquerda de **RUN** escolhe o que iniciar.

Enquanto um programa funciona, o seu espaço de trabalho fica aberto: pare-o antes de abrir outra página.

### Finalizar

Quando o programa está pronto:

1. Escreva uma versão (**version**), como `1.0`, e o que ela traz de novo.
2. Clique em **FINALIZE**. Primeiro são executados os testes: se um falhar, nada é finalizado.
3. O programa aparece em **APPLICATIONS** (capítulo 9).

Se pediu a ofuscação ou a anti-adulteração, um programa C# é reforçado aqui: as suas cadeias são escondidas numa cópia, por isso o seu próprio código-fonte nunca é alterado, e o programa acabado recusa ser executado sob um depurador e é selado com o seu próprio hash.

Uma aplicação para telefone não pode ser finalizada, porque funciona num telefone. A PWA e a versão de computador de uma aplicação móvel Avalonia podem.

### O mesmo programa noutra linguagem

A primeira lista de **RUN** contém todos os frameworks que fazem o mesmo tipo de programa, o do projeto em primeiro. Para uma janela C#, escolha por exemplo **Python - Tkinter** e clique em **RUN**: o programa é escrito, compilado e iniciado em `versions/<framework>`. O desenho e os dados são os mesmos, e o primeiro programa não muda.

![RUN](../images/run-language.png)

*RUN: o mesmo desenho, pronto a arrancar em Python.*

O MCPSoftMaker escreve todo o programa em C# e em Python, com os frameworks indicados no capítulo 6. Para os outros, escreve os primeiros ficheiros, e **WRITE WITH AI** prepara o pedido. **FINALIZE** atua só na linguagem do projeto.

### Dar o programa a outras pessoas: PACKAGE

**PACKAGE**, à direita de **STOP**, cria instaladores. Têm as mesmas páginas que o instalador do MCPSoftMaker, em onze línguas: instalar, reparar e desinstalar.

![PACKAGE](../images/package.png)

*PACKAGE: os sistemas, os textos do instalador e a assinatura.*

1. Escolha **WINDOWS**, **LINUX**, **MACOS** ou os três ao mesmo tempo.
2. Verifique o nome, a versão, o editor, o aviso a aceitar e o ícone.
3. Escolha uma assinatura se tiver um certificado e clique em **CREATE**. Os testes não correm, a menos que marque **Run the tests of the program first**. Nenhuma janela de consola aparece durante a instalação nem no arranque do programa. Num programa C#, marque **Encrypt the strings in the source code** para cifrar os textos do programa (AES-256-GCM). É feito numa cópia: o seu código-fonte não muda. As constantes, os atributos e os textos compostos (`$"…"`) continuam legíveis.

| Programa | Sistemas | O que o seu utilizador precisa |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF e Windows Forms: só Windows) | Nada |
| Python | Windows, Linux, macOS | Python 3.10 ou posterior, e Internet no primeiro arranque para os pacotes |
| Rust | O sistema do seu computador | Nada |
| Outras linguagens, telemóveis | Nenhum | Escolha C# ou Python em RUN: o desenho é o mesmo |

Os instaladores e o seu `SHA256SUMS` ficam em `dist/installers` do projeto, ou na pasta que escolher. Os seus dados, os seus ficheiros `.env` e os testes não são incluídos. Um programa instalado guarda os dados na pasta do seu utilizador, e desinstalar não os apaga. Para criar um instalador é preciso o SDK .NET, também para um programa Python.

**Assinatura.** No Windows, um certificado do computador (também o de um cartão ou de um serviço em linha como o SimplySign) ou um ficheiro PFX assina o programa e o seu instalador, com um carimbo temporal. A palavra-passe nunca é guardada. Para Linux, o GnuPG escreve uma assinatura ao lado do instalador. Para macOS, a assinatura só se faz num Mac.

## 8. Gerir os seus projetos

![A página PROJECTS](../images/projects.png)

*PROJECTS: todos os projetos da base de dados, com o seu estado.*

Clique em **PROJECTS** e escolha um projeto. A caixa de pesquisa encontra um nome, um grupo, um framework ou um estado.

| Botão | O que faz | O que não faz |
| --- | --- | --- |
| OPEN | Abre o espaço de trabalho. Um duplo clique também o faz |  |
| DUPLICATE | Copia o design e os ficheiros para uma pasta nova, ao lado do original | A cópia não tem repositório GitHub |
| RENAME | Muda o nome no MCPSoftMaker | A pasta e os nomes no código ficam iguais |
| EXPORT | Escreve um só ficheiro `.softmaker` com o design e o código-fonte | Os segredos e os ficheiros que o Git ignora ficam de fora |
| EXPORT DESIGN ONLY | Escreve um ficheiro pequeno sem o código-fonte |  |
| REMOVE | Apaga o projeto da base de dados, com o seu programa finalizado | Os ficheiros do projeto e o GitHub não são tocados |
| DELETE | Elimina para sempre o desenho, a pasta do projeto e o seu repositório no GitHub, depois de uma confirmação | Nada os pode trazer de volta. Para eliminar o repositório, a sua sessão do GitHub precisa do direito `delete_repo`; sem ele, abre-se a página do repositório |

| Estado | Significado |
| --- | --- |
| IN PROGRESS | Está a trabalhar nele |
| LOCKED | O seu design não pode ser alterado. UNLOCK está no seu espaço de trabalho |
| FINALIZED 1.0 | Esta versão está em APPLICATIONS |
| FOLDER MISSING | A sua pasta foi movida ou apagada. Ainda pode exportar o seu design, ou retirá-lo |

### Dar um projeto a alguém

1. Escolha o projeto e clique em **EXPORT**. A barra inferior indica os ficheiros que ficam de fora porque podem conter segredos.
2. Envie o ficheiro `.softmaker`.
3. A outra pessoa clica em **PROJECTS**, **IMPORT A PROJECT**, escolhe o ficheiro e depois um nome.

Um projeto contém código que é executado no seu computador. Importe e execute só os projetos de pessoas em quem confia, e leia **CLAUDE TOOLS** quando a barra inferior disser que o projeto contém hooks ou servidores MCP.

### Importar um programa feito fora do MCPSoftMaker

1. Em **PROJECTS**, clique em **IMPORT A PROGRAM** e escolha a sua pasta.
2. O MCPSoftMaker reconhece a linguagem e a framework, e diz se o programa é compatível. Verifique a framework e confirme.
3. O programa é copiado para um novo projeto. O seu código é lido, nunca executado, e o desenho é preenchido: os ecrãs em **DESIGN**, as ligações em **LINKS**, as funções em **FUNCTIONS**, as tabelas em **DATA** e os modelos em **MODELS**.
4. Verifique o desenho e altere-o. **WHOLE DESIGN**, em **CODE AGENT**, envia-o depois ao agente.

Uma parte que não é reconhecida fica no código: desenhe-a em **DESIGN**, ou pergunte ao agente.

### Fazer uma cópia de segurança

Use **EXPORT** antes de uma grande alteração ou antes de retirar um projeto. Para guardar tudo, copie também a pasta de dados (capítulo 2.7) com o MCPSoftMaker fechado.

## 9. Usar as suas aplicações

![A página APPLICATIONS](../images/applications.png)

*APPLICATIONS: uma API web está a funcionar.*

Clique em **APPLICATIONS**. A lista mostra cada programa finalizado, a sua versão, as suas notas e quando foi iniciado pela última vez.

| Botão | O que faz |
| --- | --- |
| LAUNCH | Inicia o programa. Um programa com janela abre-se sozinho e fica aberto quando o MCPSoftMaker se fecha |
| STOP | Fecha-o |
| OPEN IN BROWSER | Abre a página de um programa web |
| OPEN WORKSPACE | Vai para o seu design |
| NEW VERSION | Abre RUN, onde FINALIZE substitui esta versão |
| REMOVE | Retira-o da lista. O projeto é conservado |

- Um programa web para quando fecha o MCPSoftMaker.
- Dois programas web C# ou Rust podem funcionar juntos: o segundo recebe outra porta sozinho.
- Os ficheiros que um programa C# ou Rust escreveu na sua própria pasta são conservados quando finaliza uma versão nova. **REMOVE** apaga-os.
- Um programa Python, Node.js ou Java é iniciado a partir da pasta do seu projeto: não mova essa pasta.

## 10. Trabalhar a partir de uma conversa com o Claude

Quando o MCPSoftMaker está ligado ao Claude Code (capítulo 2.5), peça por palavras suas. A janela aberta mostra cada alteração em menos de dois segundos.

| Diz | O que acontece |
| --- | --- |
| «Abre o MCPSoftMaker» | A janela abre-se |
| «Que exemplos do MCPSoftMaker são sobre finanças?» | O Claude lê a lista |
| «Importa o exemplo BankApi para C:\Projects com o nome MyBank» | O projeto é criado |
| «Cria um projeto WPF chamado Shop com um espaço de trabalho para as vendas» | O projeto e os seus ecrãs são criados |
| «Adiciona uma base de dados SQLite com clientes e encomendas» | Os dados aparecem em DATA |
| «Duplica Shop como ShopTest», «Exporta Shop para D:\Backup\shop.softmaker» | O projeto é copiado ou exportado |
| «/softmaker work», no repositório GBNEWS | O Claude trata os pedidos que deixou com LEAVE FOR THE AGENT |

## 11. Enviar o seu projeto para o GitHub

1. Crie um repositório vazio no GitHub.
2. Escreva o seu endereço em **NEW PROJECT**.
3. Clique em **SYNCHRONIZE**: as suas alterações são registadas, as do GitHub são recebidas e depois as suas são enviadas. Sem repositório, só é registada uma versão local.

Se as mesmas linhas mudaram dos dois lados, a troca é cancelada e nada se perde. Resolva o conflito no seu editor e sincronize de novo.

## 12. Resolver um problema

| Mensagem ou situação | Solução |
| --- | --- |
| Close MCPSoftMaker... before installing<br>Feche o MCPSoftMaker... antes de instalar | Feche a janela e as sessões do Claude Code que o usam |
| Claude Code was not found<br>O Claude Code não foi encontrado | Instale o Claude Code ou a sua extensão para Visual Studio Code e inicie sessão |
| Python, npm, Maven or Rust was not found<br>O Python, o npm, o Maven ou o Rust não foi encontrado | Instale a ferramenta da linguagem (capítulo 2.1) e reinicie o MCPSoftMaker |
| No example was found<br>Não foi encontrado nenhum exemplo | Instale de novo: os exemplos são copiados para junto do programa |
| The project folder is not empty<br>A pasta do projeto não está vazia | Escolha outro nome ou outra pasta |
| A project is already named...<br>Já há um projeto chamado... | Escolha outro nome, ou mude o do primeiro em PROJECTS |
| The workspace is locked<br>O espaço de trabalho está bloqueado | Clique em UNLOCK no seu cabeçalho |
| RUN: a port or an address is already in use<br>RUN: uma porta ou um endereço já está a ser usado | Outro programa usa-o. Pare-o, em APPLICATIONS ou na sua própria janela |
| RUN: the build fails<br>RUN: a compilação falha | Clique em ASK AI TO FIX, ou abra o editor |
| A test fails, the application was not finalized<br>Um teste falha, a aplicação não foi finalizada | Corrija o programa e finalize de novo |
| The previous version is still running<br>A versão anterior ainda está a funcionar | Feche o programa e finalize de novo |
| The package is damaged, or was not exported by MCPSoftMaker<br>O pacote está danificado, ou não foi exportado pelo MCPSoftMaker | Exporte o projeto de novo: o ficheiro pode ter sido cortado durante a transferência |
| This package was made by a newer version<br>Este pacote foi feito por uma versão mais recente | Atualize o MCPSoftMaker (capítulo 2.6) |
| Git asks for a name and an e-mail<br>O Git pede um nome e um e-mail | Veja o capítulo 2.1 |
| An Ollama model does not answer<br>Um modelo Ollama não responde | Inicie o Ollama e descarregue o modelo, por exemplo `ollama pull llama3.2` |
| A Claude agent does not start<br>Um agente Claude não arranca | Defina `ANTHROPIC_API_KEY` e inicie o programa de novo |
| The build runs out of memory<br>A compilação fica sem memória | Feche outros programas |

## 13. Bons hábitos

- Experimente o programa em **RUN** depois de cada pedido ao Claude Code.
- Use **DUPLICATE** num projeto antes de experimentar uma grande alteração.
- Guarde os segredos em variáveis de ambiente, nunca num design, num pedido ou no código.
- Adicione um início de sessão e HTTPS antes de publicar um programa web para outras pessoas.
- Uma IA pode enganar-se: verifique os resultados importantes.
