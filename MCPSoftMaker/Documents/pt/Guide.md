# MCPSoftMaker: guia de referência

[English](../Guide.md) | [Français](../fr/Guide.md) | [Deutsch](../de/Guide.md) | [Italiano](../it/Guide.md) | [Español](../es/Guide.md) | **Português** | [中文](../zh/Guide.md) | [日本語](../ja/Guide.md) | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> A interface e os documentos em inglês são a referência: as traduções foram escritas pelo Claude e não foram verificadas por falantes nativos.

A descrição do MCPSoftMaker: cada página e opção, como funciona por dentro, os seus ficheiros, os seus formatos e os seus limites. Para o instalar e aprender a usá-lo passo a passo, leia o [guia do utilizador](UserGuide.md).

![Um espaço de trabalho](design.png)

*Um espaço de trabalho: os projetos e as páginas à esquerda, depois a árvore, a paleta, a zona de desenho e as propriedades.*

## 1. Visão geral

O MCPSoftMaker é dois programas num só:

Escreva o que o programa gere, veja os seus ecrãs enquanto escreve, experimente-os e clique em RUN. O MCPSoftMaker escreve sozinho o código-fonte para os frameworks C#; o Claude Code, ou você, podem escrever o resto ou ir mais longe.

- uma **aplicação de secretária**, onde desenha um programa com um ecrã visual;
- um **servidor MCP** para o Claude Code, iniciado com `--mcp`, com o qual o Claude lê e altera os mesmos designs.

Ambos trabalham com a mesma base de dados SQLite. A janela procura as alterações e mostra o que o Claude fez em menos de dois segundos.

### Do desenho ao programa

1. **Criar** ou **importar**: o MCPSoftMaker escreve um projeto real no disco, com um pequeno programa que arranca e um repositório Git.
2. **Desenhar**: os ecrãs, as ligações, as funções e os dados são guardados na base de dados.
3. **Descrever**: o design também é escrito como texto em `.softmaker/DESIGN.md`, dentro do projeto.
4. **Gerar**: o Claude Code lê este ficheiro e escreve o código-fonte.
5. **Executar e testar**: o programa é iniciado a partir da página RUN, em qualquer momento.
6. **Finalizar**: o programa é testado, compilado e adicionado a APPLICATIONS.
7. **Exportar**: o projeto passa a ser um só ficheiro, para guardar ou partilhar.

O projeto nunca depende do MCPSoftMaker: é um projeto normal, com o seu próprio README e os seus comandos.

### As páginas

| Lugar | Página | Função |
| --- | --- | --- |
| Esquerda | NEW PROJECT | Cria um projeto |
| Esquerda | PROJECTS | Abre, duplica, muda o nome, exporta, importa e retira os projetos |
| Esquerda | EXAMPLES | Importa um projeto já preparado |
| Esquerda | APPLICATIONS | Inicia e gere os programas finalizados |
| Espaço de trabalho | DESIGN | Coloca os plugs num ecrã |
| Espaço de trabalho | LINKS | Liga os ecrãs, páginas ou recursos |
| Espaço de trabalho | FUNCTIONS | Descreve o que acontece, passo a passo |
| Espaço de trabalho | DATA | Descreve bases de dados e ficheiros |
| Espaço de trabalho | MODELS | Cria um pequeno modelo de linguagem ou usa um grande |
| Espaço de trabalho | AGENTS | Adiciona agentes de IA ao programa |
| Espaço de trabalho | CLAUDE TOOLS | Dá ferramentas ao Claude Code para este projeto |
| Espaço de trabalho | CODE AGENT | Manda escrever o programa |
| Espaço de trabalho | RUN | Inicia, testa e finaliza o programa |

Uma página que está a trabalhar mantém o seu lugar: o MCPSoftMaker pede-lhe que pare o trabalho, ou que espere, antes de abrir outra página.

## 2. O espaço de trabalho

| Zona | Função |
| --- | --- |
| Lista à esquerda | Os projetos, filtrados por grupo |
| Barra preta | Os separadores |
| Cabeçalho | Número, grupo, nome, framework e pasta, e depois OPEN EDITOR, SOURCE FOLDER, SYNCHRONIZE e LOCK |
| EASY, SIMPLE, EXPERT | A vista: guiada para um principiante, só o que um programa pequeno precisa, ou tudo. Em cima à direita |
| EASY ASSISTANCE | Abre o assistente da página: uma pergunta de cada vez, com exemplos e a ajuda de uma IA (só na vista EASY) |
| Lista de línguas | A língua da interface, em cima à direita |
| PROJECT | A árvore de todo o projeto. Um clique abre o objeto no separador certo |
| PALETTE | O que pode arrastar para a zona de desenho. A lista em cima escolhe uma área. Puxe a sua margem direita para a alargar e ler os nomes longos. Cada área tem pelo menos oito plugs ou passos |
| Lista por cima do desenho | Escolhe um ecrã em DESIGN, uma ligação em LINKS ou uma função em FUNCTIONS. Ao lado, DELETE SCREEN, DELETE LINK ou DELETE FUNCTION elimina o objeto escolhido |
| Show the links<br>Ver as ligações | Mostra ou esconde as linhas entre os plugs em DESIGN |
| PROPERTIES | As definições do objeto escolhido. Um valor é guardado quando sai do campo ou prime Enter. A lista por cima escolhe um plug do ecrã, e ACTIONS faz os trabalhos habituais |
| Lista por cima das propriedades | Os objetos da página aberta: os plugs do ecrã, os objetos da ligação, os passos da função, os dados ou os modelos. As propriedades e as ações seguem a sua escolha. Está em DESIGN, LINKS, FUNCTIONS, DATA e MODELS |
| Barra inferior | O resultado da última ação, ou o motivo de uma recusa |

Escolha o nome do projeto, no topo da árvore, para mudar o seu grupo e a sua descrição, mostrar a grelha, pedir confirmação antes de cada eliminação ou sincronizar depois de cada geração.

**LOCK** recusa qualquer alteração do design, também do Claude.

### A língua da interface

A interface começa em inglês. A lista em cima à direita muda-a de imediato para francês, alemão, italiano, espanhol, português, chinês, japonês, árabe, russo ou hindi. A escolha é guardada para a próxima vez.

Uma tradução ocupa o lugar do seu texto em inglês, e é escrita um pouco mais pequena quando é mais longa: cada página mantém a mesma disposição em todas as línguas.

O que escreve, o conteúdo dos exemplos, os desenhos da base de dados, as respostas do servidor MCP e a saída dos programas não são traduzidos.

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| Campo | Regra |
| --- | --- |
| Name<br>Nome | 2 a 50 letras, algarismos, "-" ou "_", a começar por uma letra. Alguns nomes, como System, estão reservados. Passa a ser o nome da pasta e do código |
| Description<br>Descrição | Texto livre, lido pelo Claude Code |
| Workspace group<br>Grupo de espaços de trabalho | Ordena a lista à esquerda |
| Author, Project license<br>Autor, licença do projeto | MIT, Proprietary (proprietária) ou None (nenhuma). As duas primeiras escrevem um ficheiro LICENSE |
| Local folder<br>Pasta local | O projeto recebe a sua própria pasta lá dentro. Uma pasta que contém alguma coisa é recusada |
| GitHub repository<br>Repositório GitHub | Opcional. Tem de existir. Se já contém um programa, os seus ficheiros são conservados |
| Screen system<br>Sistema de ecrãs | Janelas independentes, MDI ou espaços de trabalho para uma aplicação de secretária; ecrãs uns sobre os outros, ou separadores em baixo, para um telefone |
| Main data storage<br>Armazenamento principal de dados | SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV ou XML |
| Optional components<br>Componentes opcionais | Bibliotecas que o Claude Code adiciona quando escreve o programa. «Free only» esconde as pagas. Deixe o ponteiro sobre um componente para ler para que serve |
| Security<br>Segurança | A biblioteca de segurança própria, e para C# a ofuscação das cadeias e a proteção anti-adulteração |
| Editor | Visual Studio Code, Cursor, Visual Studio ou Rider, encontrado no computador. As extensões da linguagem são instaladas nos dois primeiros |

### Criação rápida

Em **What does the program manage?**, escreva uma coisa por linha e depois os seus campos, ou escolha um exemplo na lista. Os ecrãs aparecem logo à direita:

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

O MCPSoftMaker adivinha os tipos e as ligações pelos nomes: *Date* é uma data, e *Customer* em *Orders* aponta para *Customers*. Um tipo pode seguir um nome, como `Grade real`. Cria as tabelas, um menu, uma lista e um formulário para cada tabela, e as funções que pesquisam, guardam e eliminam; para uma API web, as rotas. Num projeto que já existe, use **QUICK CREATION** em **DESIGN**.

### O que é escrito

| Ficheiro | Conteúdo |
| --- | --- |
| `src/<Name>` | O código-fonte (`app` em Python, `src` em TypeScript, Java e Rust) |
| `tests` | Os testes automáticos, se escolhidos |
| `README.md` | Os comandos para iniciar e testar o programa |
| `.gitignore`, `.gitattributes`, `.editorconfig` | As definições do Git e dos editores |
| `.github/workflows` | A compilação no GitHub, se escolhida |
| `Dockerfile` | Para um servidor, se escolhido |
| `.softmaker/DESIGN.md` | O design como texto |

A primeira versão é logo registada no Git.

### Partes em C# adicionadas a um projeto

| Projeto | Conteúdo |
| --- | --- |
| `<Name>.Models` | Os modelos treinados e os clientes Ollama, sem qualquer pacote |
| `<Name>.Agents`, `<Name>.AgentApp` | Os agentes de IA, e um programa para os executar num terminal |
| `<Name>.Api` | O servidor REST para os outros dois |
| `<Name>.Security` | A biblioteca de segurança própria: cifras, TCP e o ML-KEM pós-quântico, sem nenhum pacote |

Um programa C# usa-as diretamente. Um programa Python, TypeScript, Java ou Rust usa-as através do servidor REST. A biblioteca de segurança também está escrita para Rust, como um módulo `security` no projeto.

## 4. DESIGN

![Um ecrã móvel](../images/mobile.png)

*DESIGN: uma aplicação móvel, com os plugs de um telefone.*

Um **plug** é um controlo de um ecrã, ou um pedido de uma API web.

Na paleta, cada plug, passo e tipo traz um pequeno ícone que lembra o que faz; o ícone é omitido onde apertaria o rótulo.

| Ação | Como |
| --- | --- |
| Adicionar | Arraste-o da paleta, faça duplo clique nele ou prima Enter sobre ele |
| Mover | Rato ou setas. As posições seguem uma grelha |
| Mudar o seu tamanho | Puxe o quadrado em baixo à direita |
| Apagar | Tecla Delete, ou DELETE |
| Ligar dois plugs | Puxe o ponto laranja do primeiro até ao segundo. É criada uma função com ambos |
| Adicionar toda uma área | ADD READY-MADE SCREENS: os ecrãs, as suas ligações e as suas funções. Cada uma das doze áreas tem pelo menos dez conjuntos. |

| Tipo de projeto | Tipos de ecrãs |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| API web | Resource |
| Mobile application | Screen, Tab, Modal |

O nome (**name**) de um plug passa a ser um nome no código: letras, algarismos e "_", a começar por uma letra, uma só vez em cada ecrã. **Text** é o que o utilizador vê: para uma tabela, as colunas separadas por "|"; para um pedido, a sua rota. **What it does** é a instrução para o Claude Code.

Os nomes dos plugs de cada área estão no apêndice B.

### Propriedades e ações

As propriedades preparam o trabalho antes de o Claude Code escrever o código, e ele respeita-as. O botão **ACTIONS**, por cima das propriedades, faz logo os trabalhos habituais, sem o Claude Code. Alguns exemplos:

| Objeto | PROPERTIES | ACTIONS |
| --- | --- | --- |
| Ecrã | **Title** (Título), **Color theme** (Tema de cores), **First screen** (Primeiro ecrã), **Sign-in required** (Início de sessão obrigatório) | **DUPLICATE** (DUPLICAR), **ADD A SCREEN OPENED BY THIS ONE** (ADICIONAR UM ECRÃ ABERTO POR ESTE), **WRITE THIS SCREEN WITH AI** (ESCREVER ESTE ECRÃ COM IA) |
| Plug | **Data shown** (Dado mostrado), **Required** (Obrigatório), **Format to check** (Formato a verificar), **Text color** (Cor do texto), **Keyboard shortcut** (Atalho de teclado) | **DUPLICATE** (DUPLICAR), **CENTER** (CENTRAR), **FULL WIDTH** (TODA A LARGURA), **ADD ITS FUNCTION** (ADICIONAR A SUA FUNÇÃO) |
| Ligação | **How it opens** (Como se abre), **Transition** (Transição), **Only when** (Só quando) | **REVERSE** (INVERTER), **ADD THE LINK BACK** (ADICIONAR A LIGAÇÃO DE VOLTA), **ADD THE BUTTON THAT OPENS IT** (ADICIONAR O BOTÃO QUE O ABRE) |
| Função e passo | **When it runs** (Quando é executada), **Keep the result as** (Guardar o resultado como), **If it fails** (Se falhar), **Number of tries** (Número de tentativas) | **DUPLICATE** (DUPLICAR), **ADD THE NEXT STEP** (ADICIONAR O PASSO SEGUINTE), **INSERT A STEP** (INSERIR UM PASSO), **ARRANGE THE STEPS** (ORDENAR OS PASSOS) |
| Dados | **First rows to add** (Primeiras linhas a adicionar), **Back up** (Cópia de segurança), **Encrypted connection** (Ligação cifrada) | **DUPLICATE** (DUPLICAR) |

### Experimentar e definir

- **VIEW SCREEN**, **VIEW PAGE** ou **VIEW PROCESS**, em baixo à direita, abre a pré-visualização ao vivo: os botões, as listas e as funções trabalham com linhas de exemplo em memória. Nada é escrito no disco, e a pré-visualização segue as suas alterações.
- **Start with**, em baixo, escolhe o primeiro ecrã do programa. **RUN** abre-o primeiro.
- **VIEW**, por cima da árvore, mostra a hierarquia do programa a partir do primeiro ecrã: o que abre o quê, e as funções de cada parte.
- **DEFINITION**, em baixo à direita, ou um duplo clique ou um clique direito num objeto, abre a janela com todas as propriedades, ligações e ações.
- Em **LINKS**, o painel lista as ações do programa: o ecrã, o que inicia a ação, a ação e o ecrã que se abre. Uma pequena etiqueta em cada ligação diz o mesmo.
- Deixe o ponteiro dois segundos sobre uma ação para ler o que faz, e sobre um conjunto de ecrãs prontos para ver a sua imagem.
- A linha de baixo propõe o passo seguinte, com um botão que o faz.

![VIEW SCREEN](../images/preview.png)

*A pré-visualização ao vivo: o programa funciona antes de o seu código ser escrito.*

### Cores

O botão **COLORS** (CORES) de DESIGN muda as cores dos ecrãs e das páginas web, em SIMPLE e em EXPERT:

- Escolha um tema: claro, noite, oceano, floresta, pôr do sol, rosa, violeta, areia, ardósia ou alto contraste.
- Ou escolha a cor do fundo, dos textos e dos botões. **On every screen** (em todos os ecrãs) muda todo o programa de uma vez.
- Um plug tem a sua própria cor do texto (**Text color**) e do fundo (**Background color**) nas suas propriedades. **USE THESE COLORS EVERYWHERE** dá-as aos outros do mesmo tipo.

![DESIGN](../images/colors.png)

*DESIGN com as cores Oceano.*

Um texto sem cor própria continua legível: o MCPSoftMaker escolhe uma escura ou clara conforme o fundo. A pré-visualização e o programa que o MCPSoftMaker escreve usam as mesmas cores.

## 5. LINKS

![LINKS](../images/links.png)

*LINKS: o mapa dos ecrãs.*

Cada caixa é um ecrã, com o seu número de plugs. Uma ligação significa «abre». Tem uma etiqueta e, em **Opened by**, o plug que o faz. Um mapa com uma coluna para cada número de cliques é fácil de ler.

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS: os passos de Checkout.*

Uma função começa com um **Event** e continua ao longo das suas ligações. Cada passo tem um tipo (**kind**), um objeto (**object**) do projeto e um detalhe (**detail**). A área **Objects of the project** da paleta contém os seus ecrãs, plugs, dados, modelos e agentes.

Uma **Condition** tem duas ligações, chamadas «yes» e «no». Um ciclo (**Loop**) repete os passos que se seguem. **Instruction** aceita qualquer frase. **WRITE WITH AI** prepara o pedido para a função que está no ecrã. Todos os passos estão no apêndice C.

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| Tipo | Onde | CREATE THE FILE |
| --- | --- | --- |
| SQLite | Ficheiro do projeto | Cria a base de dados e as suas tabelas |
| JSON, CSV, XML | Ficheiro do projeto | Cria um ficheiro vazio com os campos |
| PostgreSQL, SQL Server, MySQL | Servidor | Não: o Claude Code escreve a ligação |

Uma tabela é uma linha: `Name: Field type, Field type`. Os tipos são integer, real, text, boolean e date.

No texto de uma tabela, estas palavras podem seguir o tipo de um campo: `key` (chave), `required` (obrigatório), `unique` (único), `default` com um valor, e `references` com outra tabela e o seu campo:

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

O editor das tabelas está no meio da página:

| Botão | O que faz |
| --- | --- |
| STRUCTURE | As tabelas e os seus campos. |
| CONTENT | As linhas do ficheiro: ler, adicionar, alterar, eliminar. |
| SQL | Os comandos que criam as tabelas, e os seus próprios comandos. |
| READ THE FILE | Traz as tabelas do ficheiro para o desenho. |
| UPDATE THE FILE | Adapta a base de dados ao desenho. As linhas são mantidas, e antes é feita uma cópia. |
| WIDE VIEW | Esconde ou mostra os painéis ao lado do editor. |

Um projeto pode ter várias bases de dados: clique em **NEW DATABASE**. Um campo pode apontar para uma tabela de outra base, e uma linha que começa por `index` acelera a pesquisa por esses campos:

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

A própria base de dados garante uma ligação dentro de um ficheiro. Numa ligação entre duas bases, é o programa que verifica. **VIEWER** desenha todas as bases, as suas tabelas, índices e ligações. **CREATE ITS SCREENS** cria a lista, o formulário e as funções das tabelas que ainda não os têm.

![VIEWER](../images/viewer.png)

*VIEWER: as tabelas das bases de dados e as ligações entre elas.*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS: os cinco passos do assistente.*

| Cenário | Resultado | Precisa de |
| --- | --- | --- |
| Text generation<br>Geração de texto | Um pequeno modelo que escreve no estilo dos seus textos | Ficheiros de texto |
| Text classification<br>Classificação de texto | Um modelo que arruma textos em categorias | Um ficheiro CSV com um texto e uma etiqueta |
| Ollama model<br>Modelo Ollama | O cliente de um modelo grande, que também pode ler imagens | Ollama, onde o programa funciona |
| Questions and answers (perguntas e respostas) | Um modelo que encontra a resposta mais próxima no seu ficheiro | Um ficheiro CSV com uma pergunta e uma resposta |
| Number prediction (previsão de um número) | Um modelo que estima um número, como um preço | Um ficheiro CSV com colunas de valores |
| Text groups (grupos de textos) | Um modelo que junta os textos semelhantes | Textos, sem etiqueta |
| Combined model (modelo combinado) | Um só modelo feito de vários outros | Pelo menos um modelo do projeto |

| Tamanho de um gerador | Valores | Tempo |
| --- | --- | --- |
| Small (pequeno) | Cerca de 100 000 | Rápido de experimentar |
| Medium (médio) | Cerca de 360 000 | 10 minutos ou mais |
| Large (grande) | Cerca de 1,3 milhões | Uma hora ou mais |

O treino é feito no seu computador. Mostra o erro em textos postos de lado, e STOP guarda o melhor resultado. O modelo passa a ser uma classe C# sem qualquer pacote.

Um gerador de texto imita: não conhece factos nem responde a perguntas. Para isso, escolha **Questions and answers**, um micromodelo ou um modelo grande. O MCPSoftMaker não cria modelos multimodais: usa os do Ollama.

- **Micro models**: uma lista oferece 24 pequenos modelos da Microsoft, Google, Meta, IBM e outros, que um computador comum executa com o Ollama. **OPEN ITS PAGE** e **OPEN IT IN OLLAMA** abrem as suas ligações. Um papel e alguns exemplos fazem dele um especialista.
- **TRAIN AGAIN OR CHANGE**: um modelo aprende novos dados e guarda o que sabe. O resultado compara as duas versões com os mesmos dados.
- **CARD**: cada modelo tem as suas etiquetas, as suas versões, a sua qualidade medida e o seu modo de utilização.
- **PLUG IT IN A SCREEN** e **TOOL OF THE AGENTS**: o modelo torna-se um plug com o seu próprio ecrã, ou uma ferramenta que os agentes do programa chamam.
- **Combined model**: ponha os modelos numa área de desenho e ligue as suas caixas. A resposta de um vai para o seguinte, uma palavra numa ligação escolhe o caminho, e **VOTE** guarda a resposta mais frequente. O resultado é um só modelo.

![MODELS](../images/combine.png)

*MODELS: vários modelos combinados num só.*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS: um agente recursivo e os seus limites.*

Um agente recebe uma tarefa, escolhe as suas ferramentas e trabalha durante vários turnos. Um agente **recursivo** também dá partes do seu trabalho a outros agentes. O MCPSoftMaker escreve o seu código C# e, se quiser, o seu ecrã.

| Parâmetro | Função | Valores |
| --- | --- | --- |
| Model runs with, Model, Effort<br>Serviço do modelo, modelo, esforço | Claude, faturado por cada utilização, ou Ollama, no seu computador |  |
| Instructions<br>Instruções | O que faz, e como | Texto |
| Read, Write files<br>Ler, escrever ficheiros | Acesso a uma só pasta de trabalho. Uma pessoa aprova cada ficheiro escrito |  |
| Its own tools<br>As suas próprias ferramentas | Uma em cada linha: `name(parameter:type): description`. "!" antes dos dois pontos pede uma aprovação. O Claude Code escreve o seu código | string, int, number, bool |
| Levels<br>Níveis | Profundidade da recursão | 1 a 5 |
| Agents in all<br>Agentes no total | Para um agente recursivo | 2 a 100 |
| Turns<br>Turnos | Para cada agente | 1 a 200 |
| Tokens for the whole task<br>Tokens para toda a tarefa | Limita o custo | 1 000 a 100 000 000 |
| Tokens for one answer<br>Tokens para uma resposta |  | 256 a 32 000 |
| Minutes<br>Minutos |  | 1 a 240 |
| Questions at the same time<br>Perguntas ao mesmo tempo |  | 1 a 16 |

O agente para no primeiro limite que atinge. Funciona num terminal, a partir de C# ou através do servidor REST, onde as ferramentas que precisam de aprovação são recusadas porque ninguém pode responder.

Um agente Claude precisa de `ANTHROPIC_API_KEY`. A assinatura do Claude Code não é usada.

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

Estas ferramentas ajudam o Claude Code enquanto escreve o programa. Os agentes do capítulo anterior trabalham dentro do programa.

| Ferramenta | Função | Ficheiro |
| --- | --- | --- |
| Skill | Um método que o Claude segue quando é útil, ou com /name | `.claude/skills` |
| Subagente | Um assistente separado, com as suas próprias instruções e ferramentas | `.claude/agents` |
| Hook | Um comando que é executado sozinho num momento escolhido | `.claude/settings.json` |
| Servidor MCP | Novas ferramentas para o Claude: um servidor novo em C#, um programa ou um servidor remoto | `.mcp.json` |

Um hook é executado sem perguntar: adicione só comandos que compreende. Escreva um segredo como `${NAME}`, para que seja lido de uma variável de ambiente.

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| Botão | O que faz |
| --- | --- |
| GENERATE | Executa o Claude Code na pasta do projeto, com o design e o seu pedido |
| STOP | Termina-o. Os ficheiros já escritos são conservados |
| WHOLE DESIGN | Prepara um pedido para todo o programa |
| LEAVE FOR THE AGENT | Guarda o pedido para uma sessão, que o recebe com `/softmaker work` |
| Pedidos anteriores | O histórico, com cada resultado |

A conversa continua de um pedido para o seguinte. O Claude Code pode alterar os ficheiros e executar só estes comandos:

| Linguagem | Comandos |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`, `pip install`, `py_compile`; para Django, `makemigrations`, `migrate` e `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

O MCPSoftMaker encontra o Claude Code no PATH, na sua pasta habitual, ou na extensão do Visual Studio Code ou do Cursor. Defina `MCPSOFTMAKER_CLAUDE` para usar outro.

### Escolher o agente

A lista **Agent that writes the code** (Agente que escreve o código), à esquerda de cada página, escolhe o agente. Pode mudá-lo a qualquer momento: o design e o código ficam, e o agente seguinte continua a partir deles.

Cada agente é um programa do seu fabricante, com a sua conta, preço e limites. Se não estiver instalado, a página CODE AGENT mostra como o instalar:

| Agente | Fabricante | Instalação |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: Ver o seu site |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: Ver o seu site |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | Ver o seu site |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: Ver o seu site |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: Ver o seu site |

**Another agent** (Outro agente) inicia o seu próprio comando: `{file}` é substituído pelo ficheiro do pedido, e `{prompt}` por uma frase que remete para ele.

ChatGPT, Le Chat, Claude, Gemini, Copilot, DeepSeek, Grok, Perplexity, Qwen e Kimi também podem ser usados como páginas web. Não conseguem ler a sua pasta: o MCPSoftMaker copia o pedido e o design, cola-os na página e depois põe os ficheiros da resposta na pasta do código-fonte.

Alguns agentes só podem trabalhar se tiverem permissão para executar qualquer comando sem perguntar. O MCPSoftMaker não os inicia enquanto não marcar a caixa que o permite. Faça-o apenas num projeto que possa recuperar com o Git.

Só o Claude Code foi experimentado com o MCPSoftMaker. Os outros agentes são iniciados como indicava a documentação dos seus fabricantes em dezembro de 2026, e podem mudar.

Um agente que aceita servidores MCP também pode usar as ferramentas do MCPSoftMaker: dê-lhe o comando `MCPSoftMaker --mcp`, com o caminho completo do programa.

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

## 12. RUN

![RUN](../images/run.png)

*RUN: a saída dos testes, e FINALIZE.*

### O que acontece quando clica em RUN

1. Python: o ambiente `.venv` é criado no projeto e `requirements.txt` é instalado. Node.js: `npm install` é executado. Ambos só são repetidos quando a lista de pacotes muda.
2. Django: `migrate` é aplicado.
3. O comando do README é iniciado. A sua saída aparece linha a linha; são conservados os últimos 200 000 caracteres.
4. Quando um programa web escreve o seu endereço, aparece **OPEN IN BROWSER**. Só é aceite um endereço deste computador.
5. **STOP** termina o programa e tudo o que ele iniciou.

Os comandos estão no apêndice A. `<Name>.Api` pode ser iniciado da mesma forma quando o projeto tem um servidor REST.

### O que faz FINALIZE

1. Executa os testes. Uma falha para tudo.
2. Um programa C# ou Rust é compilado em Release na pasta `apps` dos dados (capítulo 19), separado do projeto: pode continuar a alterar o código enquanto usa a versão terminada. Os ficheiros que a versão anterior escreveu na sua pasta são copiados para a nova.
3. Um programa Python, Node.js, Java ou .NET MAUI mantém os seus comandos e é iniciado a partir do seu projeto.
4. A versão, as notas e a data são registadas.

Se a compilação falhar, a versão anterior fica como estava. .NET MAUI para telefones, Expo e Android views não podem ser finalizados.

### O mesmo programa noutra linguagem

A primeira lista de **RUN** contém todos os frameworks que fazem o mesmo tipo de programa, o do projeto em primeiro. Para uma janela C#, escolha por exemplo **Python - Tkinter** e clique em **RUN**: o programa é escrito, compilado e iniciado em `versions/<framework>`. O desenho e os dados são os mesmos, e o primeiro programa não muda.

![RUN](../images/run-language.png)

*RUN: o mesmo desenho, pronto a arrancar em Python.*

O MCPSoftMaker escreve todo o programa em C# e em Python, com os frameworks indicados no capítulo 11. Para os outros, escreve os primeiros ficheiros, e **WRITE WITH AI** prepara o pedido. **FINALIZE** atua só na linguagem do projeto.

### Dar o programa a outras pessoas: PACKAGE

**PACKAGE**, à direita de **STOP**, cria instaladores. Têm as mesmas páginas que o instalador do MCPSoftMaker, em onze línguas: instalar, reparar e desinstalar.

![PACKAGE](../images/package.png)

*PACKAGE: os sistemas, os textos do instalador e a assinatura.*

1. Escolha **WINDOWS**, **LINUX**, **MACOS** ou os três ao mesmo tempo.
2. Verifique o nome, a versão, o editor, o aviso a aceitar e o ícone.
3. Escolha uma assinatura se tiver um certificado e clique em **CREATE**. Os testes não correm, a menos que marque **Run the tests of the program first**. Nenhuma janela de consola aparece durante a instalação nem no arranque do programa.

| Programa | Sistemas | O que o seu utilizador precisa |
| --- | --- | --- |
| C# | Windows, Linux, macOS (WPF e Windows Forms: só Windows) | Nada |
| Python | Windows, Linux, macOS | Python 3.10 ou posterior, e Internet no primeiro arranque para os pacotes |
| Rust | O sistema do seu computador | Nada |
| Outras linguagens, telemóveis | Nenhum | Escolha C# ou Python em RUN: o desenho é o mesmo |

Os instaladores e o seu `SHA256SUMS` ficam em `dist/installers` do projeto, ou na pasta que escolher. Os seus dados, os seus ficheiros `.env` e os testes não são incluídos. Um programa instalado guarda os dados na pasta do seu utilizador, e desinstalar não os apaga. Para criar um instalador é preciso o SDK .NET, também para um programa Python.

**Assinatura.** No Windows, um certificado do computador (também o de um cartão ou de um serviço em linha como o SimplySign) ou um ficheiro PFX assina o programa e o seu instalador, com um carimbo temporal. A palavra-passe nunca é guardada. Para Linux, o GnuPG escreve uma assinatura ao lado do instalador. Para macOS, a assinatura só se faz num Mac.

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### Duplicar e mudar o nome

Uma cópia tem a sua própria pasta, o seu próprio histórico Git e nenhum endereço GitHub. Os nomes no seu código-fonte não mudam: o MCPSoftMaker lembra-se deles, e os seus comandos continuam a usá-los. Mudar o nome funciona da mesma forma, e não move a pasta.

### Exportar

Um ficheiro `.softmaker` é um arquivo ZIP:

| Conteúdo | Função |
| --- | --- |
| `project.json` | O design: ecrãs, plugs, ligações, funções, dados, modelos e agentes. Os objetos referem-se uns aos outros pelo nome |
| `files/` | Os ficheiros-fonte, a não ser que tenha exportado só o design |

Estes ficheiros ficam de fora:

- os que o Git ignora: compilações, pacotes, bases de dados locais;
- os ficheiros `.env`, exceto `.env.example`; `secrets.json`; chaves e certificados (`.pfx`, `.p12`, `.key`, `.pem`, `.jks`, `.keystore`). O MCPSoftMaker indica-os;
- as ligações simbólicas, que poderiam trazer um ficheiro de outro lugar.

Um segredo escrito dentro de um ficheiro-fonte não pode ser reconhecido: verifique o seu código antes de o partilhar.

### Importar

Um pacote pode vir de qualquer pessoa, por isso tudo é verificado antes de se escrever alguma coisa:

- o formato, o framework e cada tipo de ecrã, plug, passo e dados;
- as ligações entre os objetos;
- o caminho de cada ficheiro, que tem de ficar dentro do projeto e fora de `.git`;
- o número de ficheiros (50 000) e o tamanho total (2 GB), medidos durante a leitura.

A pasta tem de ser nova ou estar vazia. Uma importação falhada não deixa nada, nem na base de dados nem no disco. Um design exportado sozinho recebe código inicial novo. Um modelo treinado não faz parte de um design exportado sozinho: crie-o de novo.

O MCPSoftMaker não executa sozinho um programa importado. Avisa-o quando o projeto contém hooks ou servidores MCP, que o Claude Code iniciaria.

### Importar um programa feito fora do MCPSoftMaker

1. Em **PROJECTS**, clique em **IMPORT A PROGRAM** e escolha a sua pasta.
2. O MCPSoftMaker reconhece a linguagem e a framework, e diz se o programa é compatível. Verifique a framework e confirme.
3. O programa é copiado para um novo projeto. O seu código é lido, nunca executado, e o desenho é preenchido: os ecrãs em **DESIGN**, as ligações em **LINKS**, as funções em **FUNCTIONS**, as tabelas em **DATA** e os modelos em **MODELS**.
4. Verifique o desenho e altere-o. **WHOLE DESIGN**, em **CODE AGENT**, envia-o depois ao agente.

Uma parte que não é reconhecida fica no código: desenhe-a em **DESIGN**, ou pergunte ao agente.

### Retirar

REMOVE apaga o projeto da base de dados, com os seus pedidos e o seu programa finalizado. A pasta do projeto e o GitHub não são tocados.

### DELETE

Elimina para sempre o desenho, a pasta do projeto e o seu repositório no GitHub, depois de uma confirmação. Nada os pode trazer de volta. Para eliminar o repositório, a sua sessão do GitHub precisa do direito `delete_repo`; sem ele, abre-se a página do repositório.

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 exemplos cobrem todos os frameworks e estas áreas: primeiros passos, inteligência artificial, empresa, finanças, jogos, multimédia, aplicações móveis, ciência e educação, segurança, API web e sites web. 30 são programas completos com os seus testes; 47 são designs. A lista completa está em `MCPSoftMaker/Examples/README.md`.

Um exemplo é uma pasta com o mesmo conteúdo que um projeto exportado. Para adicionar o seu:

1. Use **EXPORT DESIGN ONLY**, ou **EXPORT** para incluir o código.
2. Extraia o arquivo para uma pasta nova de `MCPSoftMaker/Examples`.
3. Adicione `category`, `description` e `guide` em `project.json`.
4. Instale o MCPSoftMaker de novo.

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| Tipo de programa | Como funciona |
| --- | --- |
| Com uma janela | Na sua própria janela. Fica aberto quando o MCPSoftMaker se fecha |
| Site web ou API web | Dentro do MCPSoftMaker, que mostra a sua saída e o para quando se fecha |

Um programa web C# recebe uma porta livre quando a habitual está ocupada. Cada arranque é contado. **NEW VERSION** abre RUN, onde FINALIZE substitui a versão. **REMOVE** apaga o programa compilado e os dados que ele escreveu na sua própria pasta; o projeto fica.

## 16. O servidor de API REST

Um pequeno programa C# ao lado do seu, para qualquer linguagem e para telefones.

| Pedido | Resposta |
| --- | --- |
| `GET /api/status` | O servidor funciona |
| `GET /api/models` | A lista dos modelos |
| `POST /api/models/{name}/classify`, `/generate` ou `/chat` | A resposta de um modelo |
| `POST /api/agents/{name}/run` | O resultado de um agente |

Escuta em `http://127.0.0.1:5080`, só para este computador. Com a variável `API_KEY`, cada pedido tem de a enviar no cabeçalho `X-Api-Key`. Adicione um verdadeiro início de sessão e HTTPS antes de o publicar.

## 17. O servidor MCP

| Instalação | Comando |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| Ferramenta | O que faz |
| --- | --- |
| `open_interface` | Abre a interface gráfica do MCPSoftMaker no computador do utilizador. |
| `list_projects` | Indica os projetos com a sua pasta, o seu tipo e o número de pedidos em espera. |
| `list_applications` | Indica os programas finalizados que o utilizador inicia a partir da página APPLICATIONS. |
| `list_examples` | Indica os exemplos que import_project pode trazer, com o seu framework e o seu conteúdo. |
| `import_project` | Cria um projeto a partir de um exemplo de list_examples, ou de um ficheiro .softmaker exportado pelo MCPSoftMaker. Nunca substitui uma pasta existente. O código de um ficheiro pode vir de qualquer pessoa: leia-o antes de o executar. |
| `inspect_external_project` | Examina uma pasta de código escrito fora do MCPSoftMaker e diz se pode ser importada. Nunca executa esse código. |
| `import_external_project` | Importa esse programa para um novo projeto e preenche o seu desenho a partir do código. |
| `export_project` | Escreve um projeto num só ficheiro .softmaker, para o guardar ou dar a alguém. Os ficheiros ignorados pelo Git e os que contêm segredos ficam de fora. |
| `duplicate_project` | Copia um projeto, com o seu design e o seu código-fonte, para uma pasta nova ao lado do original. |
| `list_options` | Indica as linguagens, os frameworks com as suas licenças, os tipos de armazenamento, os controlos e os passos de função. |
| `get_design` | Devolve o design completo de um projeto: ecrãs, controlos, ligações, dados e funções. |
| `create_project` | Cria um projeto no disco local, com os seus primeiros ficheiros e um repositório Git. Nunca substitui uma pasta existente. |
| `add_screen` | Adiciona uma janela, uma página web ou um recurso de API a um design. |
| `add_control` | Coloca um controlo num ecrã, ou um ponto de acesso num recurso de API (kind é o método HTTP e text a rota). As posições são em píxeis a partir do canto superior esquerdo. |
| `link_screens` | Liga dois ecrãs, opcionalmente através do controlo que abre o segundo. |
| `add_data_source` | Adiciona uma base de dados ou um ficheiro a um design. Não cria o ficheiro. |
| `add_function` | Adiciona uma função feita de passos que são executados um após o outro. |
| `set_properties` | Define as propriedades de um ecrã, um plug, uma ligação, uma função, um passo ou uma fonte de dados. Sem valores, indica as que este objeto pode ter. |
| `set_colors` | Dá um tema de cores a todos os ecrãs ou a um deles, e aos seus botões. |
| `create_text_generator` | Treina um pequeno modelo de linguagem com os textos do utilizador, neste computador, e adiciona-o ao projeto como código C# portátil. Demora o número de minutos indicado. Imita um estilo: não conhece factos nem responde a perguntas. |
| `create_text_classifier` | Treina um modelo que arruma textos em categorias, a partir de um ficheiro CSV, e adiciona-o ao projeto como código C# portátil. |
| `add_ollama_model` | Adiciona o cliente C# de um modelo grande existente (LLM ou multimodal) executado pelo Ollama. Não descarrega o modelo. |
| `train_model` | Treina, a partir de um ficheiro CSV, um modelo de perguntas e respostas, de previsão de um número ou de grupos de textos. |
| `retrain_model` | Volta a treinar um modelo do projeto com novos dados e compara as duas versões. |
| `list_micro_models` | Lista os micromodelos da Microsoft, Google, Meta, IBM e outros, com o seu tamanho, licença e ligações. |
| `combine_models` | Faz um só modelo a partir de vários modelos do projeto. |
| `use_model` | Põe um modelo num ecrã pronto, ou entre as ferramentas dos agentes. |
| `ask_model` | Pergunta a um modelo do projeto, para o experimentar. |
| `describe_model` | Lê ou altera a ficha de um modelo: etiquetas, versões, qualidade e utilização. |
| `create_api_server` | Adiciona ao projeto um servidor de API REST em C#, com uma rota para cada um dos seus modelos de IA, ou atualiza essas rotas. |
| `quick_create` | Cria de uma vez as tabelas, os ecrãs ou as rotas, as ligações e as funções de um programa, a partir do que ele gere. |
| `write_program` | Escreve o código-fonte de um programa C# ou Python a partir do seu desenho, sem nenhum modelo, e devolve o que falta completar. |
| `add_ready_screens` | Desenha ecrãs já preparados com as suas funções, para alterar depois: ciência, administração, finanças, edição de vídeo e áudio, videojogo. |
| `create_agent` | Adiciona um agente de IA ao programa do utilizador, como código C#: um simples, ou um recursivo que dá trabalho a outros agentes. O mesmo nome altera os seus parâmetros. |
| `add_skill` | Adiciona um skill do Claude Code a um projeto, em .claude/skills. Nunca substitui um existente. |
| `add_subagent` | Adiciona um subagente do Claude Code a um projeto, em .claude/agents. Nunca substitui um existente. |
| `add_hook` | Adiciona um hook a .claude/settings.json: uma ação que o Claude Code executa sozinho num evento. Use-o só quando o utilizador o pediu. |
| `add_mcp_server` | Declara um servidor MCP em .mcp.json: um servidor C# novo escrito para o projeto (indique serverTools), um programa existente (indique command) ou um servidor remoto (indique url). |
| `get_next_request` | Recebe o pedido mais antigo que o utilizador deixou para o Claude Code na interface. Faça o trabalho na pasta do projeto e depois chame complete_request. |
| `complete_request` | Regista o resultado de um pedido recebido com get_next_request. |

No repositório GBNEWS, `/softmaker` abre a janela e `/softmaker work` trata os pedidos em espera.

## 18. Git e GitHub

SYNCHRONIZE regista as alterações, recebe as do GitHub e depois envia as suas. Um conflito nunca é forçado: a troca é cancelada e o conflito tem de ser resolvido num editor. O MCPSoftMaker usa o início de sessão Git do seu computador e nunca vê a sua palavra-passe.

## 19. Dados e segurança

| Elemento | Lugar |
| --- | --- |
| Pasta de dados no Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Pasta de dados no Linux e noutros Unix | `~/.local/share/MCPSoftMaker` |
| Pasta de dados no macOS | `~/Library/Application Support/MCPSoftMaker` |
| Base de dados | `softmaker.db`, na pasta de dados, ou o ficheiro indicado por `MCPSOFTMAKER_DB` |
| Programas C# e Rust finalizados | `apps`, ao lado da base de dados |
| Língua da interface | `language.txt`, ao lado da base de dados |
| Vista da interface | `view.txt`, ao lado da base de dados |
| Programa instalado e exemplos | `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo` no Windows, `~/.local/opt/mcpsoftmaker-demo` no Linux, `~/Applications/MCPSoftMaker Demo.app` no macOS |
| Design lido pelo Claude Code | `.softmaker/DESIGN.md`, em cada projeto |
| Parâmetros dos agentes | `.softmaker/agents`, no projeto |
| Ferramentas do Claude Code | `.claude` e `.mcp.json`, no projeto |

| Tabela | Conteúdo |
| --- | --- |
| SoftProject | Os projetos, com a sua pasta, o seu framework e as suas opções |
| SoftApp | As versões finalizadas, as suas notas e os seus arranques |
| Screen, ScreenControl, ScreenLink | Os ecrãs, os seus plugs e as ligações |
| SoftFunction, FunctionNode, NodeLink | As funções, os seus passos e as ligações |
| DataSource, AiModel | Os dados, os modelos e os agentes |
| ClaudeRequest | Os pedidos e os seus resultados |

- Nada na base de dados está cifrado: nunca escreva uma senha num design ou num pedido. Para proteger os dados de um programa acabado, dê ao projeto a biblioteca de segurança e cifre os dados você mesmo.
- Os programas são iniciados sem shell, por isso um nome nunca é lido como um comando.
- A base de dados de uma versão anterior é atualizada no primeiro arranque.
- O MCPSoftMaker não envia nada sozinho. O Claude Code, o GitHub e os gestores de pacotes usam a Internet quando os pede.

### Segurança, cifragem e comunicação

A um projeto pode ser dada uma biblioteca de segurança própria, **sem pacote externo**, escrita para C# e para Rust. É copiada para o projeto como `<Name>.Security` (um módulo Rust `security`), e as paletas DESIGN e FUNCTIONS ganham passos de segurança (cifrar, decifrar, calcular uma impressão, assinar, verificar uma assinatura, trocar uma chave, derivar uma chave de uma senha, além do servidor TCP, conectar, enviar e receber).

| Parte | Conteúdo |
| --- | --- |
| Cifras | AES-256-GCM e ChaCha20-Poly1305 (autenticados), senhas PBKDF2, SHA-2, HMAC; em C# também RSA-OAEP, ECDH e ECDSA |
| Pós-quântico | ML-KEM-768 (FIPS 203), escrito do zero sobre um Keccak próprio, com um envelope que o une a uma cifra rápida. As versões C# e Rust concordam byte a byte |
| Comunicação | Um cliente e um servidor TCP sobre IPv4 e IPv6 ao mesmo tempo, com um modo seguro opcional: TLS em C#, um canal cifrado com ML-KEM em Rust |

As cifras comuns em C# usam a criptografia integrada na plataforma, que é testada; o ML-KEM pós-quântico e os hashes são próprios, para que um programa não dependa de nada externo. A criptografia própria é fornecida para este produto; audite-a antes de um uso de alto risco.

Um projeto C# também pode ser **ofuscado e protegido** na finalização. A ofuscação esconde as cadeias de texto em claro do programa, numa cópia para que o seu próprio código-fonte nunca seja alterado. A anti-adulteração constrói uma versão Release reforçada sem símbolos, faz o programa recusar ser executado sob um depurador, e sela-o com o seu próprio hash. Um programa gerido não pode guardar um verdadeiro segredo: isto trava portanto a adulteração ocasional e a depuração comum, não um engenheiro reverso paciente.

### E-mail

A paleta FUNCTIONS tem um grupo **Email** para que um programa use o correio como cliente, como servidor ou ambos. Um cliente abre uma caixa de correio e envia com SMTP, lê com IMAP ou POP3, compõe uma mensagem com os seus anexos e entrega-a. Um servidor fica à escuta de mensagens por SMTP em IPv4 e IPv6 e recebe-as uma a uma. Para o tratamento, uma mensagem recebida é analisada nas suas partes e o correio recebido é filtrado por regras sobre o remetente, o assunto ou o conteúdo. O Claude Code escreve-os com a biblioteca de correio do projeto, como o MailKit para C#; nada é enviado enquanto o programa não for executado, e o design só regista a intenção e os nomes, nunca uma conta nem uma palavra-passe.

### Dispositivos: USB, porta série e MQTT

Os plugs **IoT** ligam um programa a uma placa ou a um instrumento: Arduino, ESP32, recetor GPS, balança. **SerialConnection** escolhe a porta e a sua velocidade, e **SerialMonitor** mostra as linhas que chegam: cada uma pode iniciar uma função. **SensorGauge** mostra um valor, **DeviceSwitch** envia uma ordem e **DeviceTable** lista os objetos.

- **Read sensor value** obtém um número pelo seu nome: `temp` na linha `temp=21.5;hum=48`.
- A porta **Simulator** é um dispositivo que não existe. Envia uma temperatura, uma humidade, uma luz e uma posição GPS, para experimentar o programa sem o hardware.
- **Send over MQTT** e **Read from MQTT** falam com os objetos ligados através de um servidor: `mqtt://` ou, cifrado, `mqtts://`. A palavra-passe fica numa variável de ambiente.
- Um telefone não dá uma porta série às suas aplicações: use aí o MQTT. O MCPSoftMaker escreve estas partes em C# e Python; noutra linguagem, é o agente que as escreve.

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### Mapas e posições GPS

**MapView** mostra os pontos de uma tabela num mapa que o utilizador move e amplia. Indique-lhe os campos da latitude, da longitude e do nome. **GpsInput** verifica uma posição escrita, **Read GPS position** lê um recetor, **Distance between points** dá os quilómetros e **Show on map** marca um lugar.

- O fundo vem do OpenStreetMap e precisa da Internet. **Address of another background** aceita o endereço de outro servidor de mapas, com `{z}`, `{x}` e `{y}`. Com **None**, só os pontos são desenhados.
- Mantenha a menção «© OpenStreetMap contributors» no mapa e leia as condições de utilização do seu servidor antes de dar o programa a muitas pessoas.

## 20. Estrutura do código-fonte

| Pasta | Conteúdo |
| --- | --- |
| `src/MCPSoftMaker.Core` | A base de dados, o design, a escrita dos projetos, os pacotes, RUN, as aplicações, os modelos, os agentes, o Git e o Claude Code |
| `src/MCPSoftMaker` | A janela (Avalonia) e o servidor MCP |
| `src/MCPSoftMaker/Languages` | As traduções da interface: um ficheiro por língua, em que o texto em inglês é a chave |
| `Examples` | Os exemplos |
| `tests/MCPSoftMaker.Tests` | Os testes |
| `Documents` | Os documentos em onze línguas, as suas imagens e `build.py`, que escreve os ficheiros PDF |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Só para os testes rápidos, adicione `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.

## 21. Limites

- O desenho é lido do código quando se importa um programa. As alterações feitas depois no código não aparecem na interface.
- Um repositório GitHub tem de ser criado primeiro no GitHub.
- Os programas que o MCPSoftMaker escreve sozinho foram construídos e experimentados com os frameworks C# indicados no capítulo 11. A versão móvel só foi experimentada num computador.
- O MCPSoftMaker é compilado, instalado e testado no Windows, no Linux (Ubuntu) e no macOS pelo GitHub Actions. No macOS são executados todos os testes exceto o que verifica se a disposição é a mesma em todos os idiomas, que depende da medição do texto do sistema. No Linux e no macOS, ninguém usou ainda a sua janela à mão. Outro sistema Unix, como o FreeBSD, precisa de uma versão do .NET 11 para ele, e não foi experimentado.
- No Linux e no macOS, **STOP** termina logo um programa finalizado que tem uma janela, sem perguntar se quer guardar.
- Os 30 exemplos completos foram compilados, e os seus testes passam. Os 47 designs foram importados; os programas que o Claude Code escreve a partir deles não foram testados.
- RUN e FINALIZE foram testados com projetos C#, Python e Rust. Os comandos para Node.js e Java são os do seu README, mas não foram experimentados a partir de RUN.
- A janela Kivy e o projeto Android Java não foram executados. Não foi instalada nenhuma aplicação num telefone. O .NET MAUI para computador foi iniciado no Windows, não num Mac.
- Os Dockerfiles e os fluxos do GitHub Actions não foram executados.
- Os agentes foram testados com servidores Claude e Ollama simulados.
- A interface e os documentos em inglês são a referência: as traduções foram escritas pelo Claude e não foram verificadas por falantes nativos.
- Os programas Python que o MCPSoftMaker escreve foram experimentados no Windows, com Python 3.13.
- A porta série foi experimentada com um dispositivo simulado, e o MQTT com um servidor de teste: nenhuma placa real nem recetor GPS foi ligado.
- Os instaladores de PACKAGE foram criados no Windows para os três sistemas. Os de Windows foram experimentados: instalar e desinstalar. Os de Linux e macOS não foram iniciados, os de programas Rust não foram criados, e a assinatura da Apple não foi experimentada.
- Só o Claude Code foi experimentado com o MCPSoftMaker. Os outros agentes são iniciados como indicava a documentação dos seus fabricantes em dezembro de 2026, e podem mudar.
- Reveja e teste sempre o código gerado antes de o publicar.

## Apêndice A. Os frameworks e os seus comandos

| Id | Framework | Linguagem | Tipo | Licença | Comando |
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
| `axum-askama` | Axum com páginas Askama | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | API web | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus: Android, iPhone e computador | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` é o nome do projeto. Os pacotes de um projeto Python ou Node.js são instalados primeiro: RUN fá-lo sozinho.

## Apêndice B. Plugs

### De um ecrã ou de uma página

| Campo | Plugs |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (Título de uma página ou de uma parte dela), **Badge** (Palavra curta que mostra um estado), **Avatar** (Pequena imagem de uma pessoa ou empresa), **Note** (Conselho ou explicação só para ler) |
| Action | **Button**, **FileDialog**, **AddButton** (Inicia a função que adiciona algo), **SaveButton** (Inicia a função que salva o formulário), **DeleteButton** (Inicia a função que remove a linha escolhida), **SearchButton** (Inicia a função que encontra linhas), **RefreshButton** (Lê os dados de novo), **PrintButton** (Inicia a função que imprime), **ExportButton** (Inicia a função que grava um arquivo) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (Tabela curta com os totais), **RecentList** (As últimas linhas de uma tabela), **FavoriteList** (As linhas que o usuário escolheu guardar) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (Moldura em volta do que anda junto), **GroupBox** (Campos do mesmo assunto, com título), **Sidebar** (Área ao lado da tela), **Header** (Área no topo da tela), **Toolbar** (Área dos botões mais usados), **DetailPane** (Área que mostra a linha escolhida) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (Liga ou desliga um serviço do programa), **ConnectionState** (Diz se o serviço responde), **ServerAddress** (Endereço do serviço, escrito pelo usuário), **SyncButton** (Pede ao serviço os últimos dados), **ServiceLog** (O que o serviço respondeu), **ServiceTable** (Serviços usados pelo programa, de uma tabela) |
| AI | **AiModel**, **AiChat**, **PromptBox** (Pergunta ou ordem para a IA), **AnswerBox** (Resposta da IA), **AskButton** (Envia a pergunta à IA), **ModelPicker** (Modelo que responde), **AnswerHistory** (Perguntas e respostas anteriores), **CreativitySlider** (Liberdade dada às respostas) |
| Finance | **PortfolioTable** (Posições com o seu custo, valor e ganho), **BudgetTable** (Orçamento de cada mês, com a diferença), **LedgerTable** (Lançamentos contabilísticos: os débitos são sempre iguais aos créditos), **LoanCalculator** (Prestações de um empréstimo e o seu calendário), **CurrencyConverter** (Montante convertido à taxa de uma data indicada), **AmountInput** (Valor em dinheiro, verificado ao digitar), **TransactionTable** (Pagamentos recebidos e feitos), **ExpenseTable** (Despesas com data e tipo) |
| Science | **FunctionPlot** (Curvas de uma ou mais funções, com zoom e o valor sob o ponteiro), **ScatterPlot** (Pontos medidos, com barras de erro e uma curva ajustada), **Histogram** (Distribuição de uma série, com o número de classes), **Heatmap** (Tabela de valores mostrados como cores, com uma escala), **SurfacePlot** (Superfície em três dimensões que roda com o ponteiro), **SpectrumPlot** (Amplitude para cada frequência de um sinal), **FormulaEditor** (Fórmula escrita pelo utilizador, verificada enquanto escreve. É analisada, nunca executada como código), **MatrixGrid** (Matriz que o utilizador preenche), **UnitConverter** (Valor com a sua unidade, convertido com exatidão), **StatisticsPanel** (Resumo de uma série: contagem, média, mediana, desvio, quartis), **SimulationView** (Desenho de um modelo que muda com o tempo: iniciar, pausa, passo e velocidade), **SensorInput** (Medições lidas de um instrumento, com a sua hora e unidade), **MoleculeViewer** (Molécula em três dimensões, lida de um ficheiro MOL ou PDB) |
| Administration | **LoginForm** (Nome e palavra-passe, com os erros e o início de sessão em curso), **UserTable** (Utilizadores do programa: procurar, adicionar, desativar), **RoleMatrix** (Permissões de cada função), **AuditLog** (Quem fez o quê e quando. Só é lido, nunca alterado), **CalendarView** (Calendário com eventos: dia, semana ou mês), **ApprovalList** (Pedidos para aprovar ou recusar, com um comentário), **DocumentList** (Documentos com as suas versões e pesquisa), **InvoiceEditor** (Fatura ou orçamento: linhas, impostos e total), **EmployeeTable** (Empregados e as suas fichas), **StockTable** (Stock com um alerta abaixo do mínimo), **SignatureBox** (Assinatura desenhada com o ponteiro ou o dedo), **KpiTile** (Um número importante com a sua variação), **PrintPreview** (Páginas tal como serão impressas ou guardadas em PDF), **SettingsForm** (Definições do programa, verificadas antes de serem guardadas) |
| Video and audio | **VideoPlayer** (Vídeo com reprodução, pausa, fotograma a fotograma e tempo), **Timeline** (Pistas de vídeo e áudio: mover, cortar e aparar os clipes, com a cabeça de leitura), **MediaBin** (Ficheiros importados com uma miniatura e uma duração, para arrastar para a linha de tempo), **WaveformView** (Forma de um som, para escolher uma parte), **AudioMixer** (Nível, balanço, silêncio e solo para cada pista), **Equalizer** (Nível de cada banda de frequências), **LevelMeter** (Nível do som, com um sinal quando está demasiado alto), **EffectsPanel** (Efeitos para o clipe escolhido e as suas definições), **TransitionsPanel** (Transições entre dois clipes), **ColorPanel** (Cores da imagem, com uma vista de antes e depois), **SubtitleEditor** (Legendas, lidas e guardadas em SRT ou VTT), **RecorderPanel** (Grava uma fonte que o utilizador escolheu e vê), **ExportPanel** (Escreve o resultado, com o seu progresso e uma forma de o parar) |
| Games | **GameCanvas** (Zona onde o jogo é desenhado, com um passo de tempo fixo), **SpriteView** (Imagem que se move, com as suas animações e os seus limites), **TileMap** (Mapa feito de mosaicos, com os que param o jogador), **Hud** (Informações desenhadas sobre o jogo), **HealthBar** (Saúde ou energia de uma personagem), **Inventory** (Objetos do jogador: usar, mover, largar), **Minimap** (Mapa pequeno com o lugar do jogador), **DialogueBox** (Falas de uma personagem e respostas do jogador), **VirtualJoystick** (Joystick num ecrã tátil), **GameMenu** (Primeiro menu e menu de pausa), **LevelSelector** (Níveis, com os que ainda estão bloqueados), **ScoreBoard** (Melhores pontuações) |
| Mathematics | **NumberInput** (Número escrito pelo utilizador, verificado ao escrever), **ResultBox** (Resultado de um cálculo, só de leitura), **EquationEditor** (Equação escrita pelo utilizador e mostrada como num livro), **GeometryCanvas** (Pontos, retas, círculos e ângulos que o utilizador move), **VectorGrid** (Vetores que o utilizador preenche), **GraphCanvas** (Grafo de pontos e linhas, com o caminho mais curto), **PercentInput** (Percentual, verificado ao digitar), **NumberSeries** (Números de uma série, um por linha) |
| Physics | **QuantityInput** (Grandeza física: um número com a sua unidade na indicação), **CircuitEditor** (Circuito elétrico: componentes, fios, tensão e corrente), **OscilloscopeView** (Sinal ao longo do tempo, com o período e a amplitude), **TrajectoryView** (Percurso de um corpo em movimento, com a velocidade e as forças), **OpticsBench** (Raios de luz através de lentes e espelhos), **InstrumentDial** (Mostrador de um instrumento, com limites e um alerta), **MeasurementTable** (Valores medidos com a hora), **QuantitySlider** (Grandeza a mudar com o mouse, entre dois limites) |
| Biology | **SequenceEditor** (Sequência de ADN, ARN ou proteína escrita ou colada pelo utilizador), **SequenceAlignment** (Sequências alinhadas, com as diferenças a cores), **SpeciesTree** (Árvore de parentesco entre espécies ou sequências), **MicroscopeView** (Imagem de microscópio com a escala, para medir e contar as células), **PlateGrid** (Placa de poços, com a amostra e o valor de cada um), **PopulationPlot** (Crescimento de uma ou mais populações ao longo do tempo), **SampleTable** (Amostras com data e origem), **SpeciesPicker** (Espécie a escolher numa tabela) |
| Communication | **ConversationList** (Conversas do utilizador, a última primeiro), **MessageList** (Mensagens de uma conversa, por ordem de tempo), **MessageBox** (Mensagem que o utilizador escreve, em várias linhas), **ContactPicker** (Pessoa a escolher entre os contactos), **CallPanel** (Chamada de voz ou vídeo, com a duração), **PresenceLight** (Indica quem está em linha, ocupado ou ausente), **SubjectBox** (Assunto da mensagem), **AttachmentList** (Arquivos que vão com a mensagem) |
| IoT | **SensorGauge** (Nível de um sensor entre o mínimo e o máximo), **DeviceSwitch** (Liga ou desliga uma lâmpada, um motor ou um relé do dispositivo), **DeviceTable** (Objetos conectados, a partir de uma tabela), **SerialConnection** (Escolhe a porta serial ou USB de um dispositivo e o conecta: Arduino, ESP32, receptor GPS, instrumento), **SerialMonitor** (Linhas que o dispositivo envia. Cada uma pode iniciar uma função), **DevicePicker** (Dispositivo a escolher entre os conhecidos), **CommandBox** (Ordem a enviar ao dispositivo), **ThresholdSlider** (Limite a partir do qual começa um alerta), **BatteryLevel** (Carga que resta no dispositivo), **AlarmLight** (Diz se um limite foi passado) |
| Maps | **MapView** (Mapa com os pontos GPS de uma tabela. O usuário move, amplia, escolhe um ponto ou marca um lugar), **GpsInput** (Posição GPS digitada pelo usuário: latitude e longitude, verificadas), **PlacePicker** (Lugar a escolher entre os guardados), **PlaceList** (Lugares guardados, de uma tabela), **RouteTable** (Etapas de uma viagem, com a distância), **AddressInput** (Endereço postal escrito pelo usuário), **DistanceBox** (Distância em quilômetros), **RadiusSlider** (Até onde procurar em volta de um lugar) |

### De uma aplicação móvel, além disso

| Campo | Plugs |
| --- | --- |
| Mobile | **AppBar** (Barra no topo: voltar, título e ações), **BottomTabs** (Ecrãs principais, em baixo), **Drawer** (Menu que desliza do lado), **FloatingButton** (Ação principal do ecrã), **SwipeList** (Lista que se puxa para baixo para atualizar, com ações quando um elemento desliza), **CameraView** (Câmara. A autorização é pedida na primeira utilização), **BarcodeScanner** (Lê um código QR ou um código de barras), **MotionSensor** (Movimento e direção do telefone), **Notification** (Notificação, também com a aplicação fechada), **BiometricLogin** (Início de sessão com o dedo ou o rosto, através do sistema), **ShareButton** (Envia um texto ou um ficheiro para outra aplicação) |

### De uma API web

| Campo | Plugs |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## Apêndice C. Passos de uma função

| Campo | Passo | O que faz |
| --- | --- | --- |
| General | Event | Inicia a função: um evento de um controlo, um pedido, o arranque do programa |
| General | Read value | Lê um controlo ou um parâmetro do pedido |
| General | Set value | Altera um controlo ou a resposta |
| General | Open screen | Mostra um ecrã ou uma página |
| General | Close screen | Fecha um ecrã |
| General | Read data | Lê uma base de dados ou um ficheiro |
| General | Write data | Adiciona ou altera dados |
| General | Delete data | Retira dados |
| General | Condition | Escolhe um caminho: chame às ligações yes e no |
| General | Loop | Repete os passos seguintes |
| General | Calculate | Calcula um resultado |
| General | Call API | Chama um serviço web |
| General | Ask model | Envia um texto a um modelo de IA do projeto |
| General | Run agent | Dá uma tarefa a um agente de IA do projeto |
| Science | Statistics | Média, desvio, correlação, teste |
| Science | Solve equation | Encontra os valores que resolvem uma equação ou um sistema |
| Science | Fit curve | Encontra a curva mais próxima dos pontos medidos |
| Science | Transform signal | Filtro, espetro, suavização |
| Science | Simulate | Calcula o estado seguinte de um modelo |
| Science | Convert units | Muda a unidade de um valor |
| Science | Read measurements | Lê um instrumento ou um ficheiro de medições |
| Science | Compute average | Média de valores: (First + Second) / 2 |
| Administration | Check permission | Para quando o utilizador não tem o direito |
| Administration | Approve or refuse | Regista a decisão e quem a tomou |
| Administration | Write audit log | Regista quem fez o quê e quando |
| Administration | Create PDF | Escreve um documento para imprimir ou enviar |
| Administration | Send email | Envia uma mensagem depois de o utilizador a confirmar |
| Administration | Schedule task | Executa os passos seguintes mais tarde ou com regularidade |
| Administration | Back up data | Copia os dados e verifica a cópia |
| Administration | Create task | Adiciona uma tarefa a uma tabela, com a data |
| Finance | Calculate loan | Prestações e calendário de um empréstimo |
| Finance | Convert currency | Usa a taxa de uma data indicada |
| Finance | Value portfolio | Valor, ganho e risco das posições |
| Finance | Post entry | Regista um lançamento contabilístico: débitos iguais a créditos |
| Finance | Compute tax | Imposto sobre um valor: Amount * Rate / 100 |
| Finance | Compute discount | Preço após um desconto: Price * (1 - Discount / 100) |
| Finance | Record payment | Adiciona um pagamento a uma tabela |
| Finance | Find invoices | Encontra as faturas que cumprem uma condição |
| Video and audio | Import media | Lê um vídeo, um som ou uma imagem, e as suas propriedades |
| Video and audio | Cut clip | Guarda uma parte de um clipe, sem alterar o ficheiro original |
| Video and audio | Join clips | Põe clipes uns a seguir aos outros, com uma transição |
| Video and audio | Apply effect | Altera a imagem ou o som de um clipe |
| Video and audio | Mix audio | Combina sons com os seus níveis |
| Video and audio | Add subtitles | Adiciona textos com os seus tempos |
| Video and audio | Export media | Escreve o ficheiro final, com o seu progresso |
| Video and audio | Add to playlist | Adiciona um arquivo à tabela da lista |
| Games | Game loop | Repete os passos seguintes em cada passo de tempo |
| Games | Read player input | Teclado, rato, comando ou toque |
| Games | Move object | Muda um lugar a partir de uma velocidade |
| Games | Detect collision | Diz que objetos se tocam |
| Games | Create object | Adiciona um inimigo, um tiro ou um objeto |
| Games | Change score | Pontos, vidas, nível |
| Games | Play sound | Música ou efeito |
| Games | Save game | Guarda o progresso do jogador |
| Mobile | Take picture | Câmara ou galeria do telefone |
| Mobile | Read position | Lugar do telefone, se o utilizador permitir |
| Mobile | Send notification | Mensagem no telefone, agora ou mais tarde |
| Mobile | Vibrate | Sinal curto na mão |
| Mobile | Share | Dá um texto ou um ficheiro a outra aplicação |
| Mobile | Load from server | Lê os últimos dados de um serviço web |
| Mobile | Save on the phone | Guarda os valores, também sem rede |
| Mobile | Show alert | Informa o usuário sobre a tela |
| Security | Encrypt data | Cifra um texto ou bytes, com uma cifra clássica ou pós-quântica |
| Security | Decrypt data | Relê dados que foram cifrados |
| Security | Hash data | Calcula uma impressão dos dados com SHA-2 |
| Security | Sign data | Assina os dados com uma chave privada |
| Security | Check signature | Verifica uma assinatura contra uma chave pública |
| Security | Exchange key | Acorda uma chave partilhada com o outro lado |
| Security | Key from password | Deriva uma chave de uma senha com PBKDF2 |
| Security | Start TCP server | Escuta ligações sobre IPv4 e IPv6, com um modo seguro opcional |
| Security | Connect over TCP | Abre uma ligação a um servidor, com um modo seguro opcional |
| Security | Send over TCP | Envia uma mensagem numa ligação |
| Security | Receive over TCP | Lê a mensagem seguinte de uma ligação |
| Email | Open mailbox | Liga-se a uma caixa de correio como cliente com SMTP, IMAP ou POP3 |
| Email | Fetch email | Lê as mensagens da caixa de correio, com um filtro |
| Email | Compose email | Cria uma mensagem com o seu corpo e os seus anexos |
| Email | Deliver email | Envia uma mensagem composta através da ligação |
| Email | Parse email | Analisa uma mensagem recebida nas suas partes |
| Email | Filter email | Ordena as mensagens recebidas por regras |
| Email | Start email server | Recebe mensagens por SMTP em IPv4 e IPv6 |
| Email | Receive email | Recebe a mensagem seguinte recebida pelo servidor |
| Mathematics | Evaluate formula | Calcula a fórmula que o utilizador escreveu no passo anterior |
| Mathematics | Derive or integrate | Declive de uma função, ou área sob a curva |
| Mathematics | Compute matrices | Produto, inversa e determinante, após verificar os tamanhos |
| Mathematics | Find shortest way | Caminho mais curto entre dois pontos de um grafo |
| Mathematics | Draw random numbers | Números sorteados entre dois limites, para um ensaio ou um jogo |
| Mathematics | Compute percentage | Parte de um todo: Part / Total * 100 |
| Mathematics | Round number | Menos dígitos: round(Price, 2) |
| Mathematics | Compare numbers | O maior ou o menor: max(First, Second) |
| Physics | Compute motion | Posição e velocidade seguintes de um corpo a partir das forças |
| Physics | Compute circuit | Tensão e corrente em cada parte de um circuito |
| Physics | Trace light | Caminho da luz através de lentes e espelhos |
| Physics | Compute wave | Altura de uma onda em cada lugar e instante |
| Physics | Compute force | Massa vezes aceleração: Mass * 9.81 |
| Physics | Compute energy | Energia de um corpo em movimento: 0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | Força sobre uma superfície: Force / Area |
| Physics | Convert temperature | De Celsius para Fahrenheit: Celsius * 9 / 5 + 32 |
| Biology | Read sequence | Lê uma sequência de ADN, ARN ou proteína, como um ficheiro FASTA |
| Biology | Align sequences | Encontra o que duas sequências têm em comum |
| Biology | Translate sequence | Transforma o ADN em ARN e numa proteína |
| Biology | Count cells | Conta e mede as células de uma imagem |
| Biology | Compute growth | Tamanho seguinte de uma população a partir do crescimento e do limite |
| Biology | Record observation | Guarda numa tabela o que foi visto, com a data |
| Biology | Find sample | Encontra as amostras que cumprem uma condição |
| Biology | Compute concentration | Quantidade num volume: Mass / Volume |
| Communication | Send message | Envia uma mensagem a uma pessoa ou a um grupo, por uma ligação cifrada |
| Communication | Receive messages | Lê as mensagens novas de uma conversa |
| Communication | Start call | Chama uma pessoa, depois de o utilizador permitir o microfone e a câmara |
| Communication | Send file | Envia um ficheiro escolhido pelo utilizador, com o progresso |
| Communication | Add contact | Adiciona uma pessoa à tabela de contatos |
| Communication | Find contact | Encontra uma pessoa na tabela de contatos |
| Communication | Delete message | Remove a mensagem escolhida |
| Communication | Invite by email | Abre o programa de e-mail com um convite |
| IoT | List serial ports | Nomes das portas seriais e USB do computador, um por linha |
| IoT | Open serial port | Conecta um dispositivo: Arduino, ESP32, receptor GPS, balança, instrumento |
| IoT | Close serial port | Desconecta o dispositivo |
| IoT | Send over serial | Envia uma linha ao dispositivo, por exemplo LED ON |
| IoT | Read serial line | A linha que chegou, ou a próxima |
| IoT | Read sensor value | Pega um número no que o dispositivo enviou, por exemplo temp=21.5 |
| IoT | Send over MQTT | Envia uma mensagem a objetos conectados por um servidor MQTT |
| IoT | Read from MQTT | Espera a próxima mensagem de um objeto conectado |
| IoT | Record measurement | Guarda numa tabela o valor de um sensor |
| IoT | Read last measurements | Lê os valores guardados |
| IoT | Convert measurement | Valor bruto para uma unidade: Raw * 3.3 / 4095 |
| IoT | Call device | Consulta um dispositivo que tem endereço web |
| IoT | Switch device | Liga ou desliga um dispositivo por um servidor MQTT |
| Maps | Read GPS position | Latitude e longitude de um receptor GPS, de uma linha ou de uma posição digitada |
| Maps | Distance between points | Quilômetros entre duas posições GPS, pela superfície da Terra |
| Maps | Show on map | Marca uma posição em um mapa e a mostra |
| Maps | Save place | Guarda uma posição com o nome numa tabela |
| Maps | Find places | Lê os lugares guardados que cumprem uma condição |
| Maps | Delete place | Remove o lugar escolhido |
| Maps | Compute travel time | Horas de uma viagem: Distance / Speed |
| Maps | Convert distance | De quilômetros para milhas: Kilometers * 0.621371 |
| General | Show message | Informa o utilizador |
| General | Instruction | Qualquer outro passo, descrito por palavras suas |

## Apêndice D. Componentes opcionais

| Linguagem | Componente | Licença |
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
| C# | QuestPDF | **Pago**: comercial, edição comunitária gratuita sob condições |
| C# | Telerik UI | **Pago**: comercial |
| C# | DevExpress | **Pago**: comercial |
| C# | Syncfusion | **Pago**: comercial, edição comunitária gratuita sob condições |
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
| TypeScript | AG Grid Enterprise | **Pago**: comercial |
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

## Anexo E. As palavras da interface

As palavras da interface em inglês, como nas imagens, e em português, quando esta língua é escolhida em cima à direita.

| English | Português |
| --- | --- |
| ACTIONS | AÇÕES |
| ADD OR CHANGE | ADICIONAR / MUDAR |
| ADD READY-MADE SCREENS | ADICIONAR ECRÃS PRONTOS |
| ADD TO PROJECT | ADICIONAR |
| ADD TO THE NEW PROJECT | ADICIONAR AO NOVO PROJETO |
| ADD TO THE PROJECT | ADICIONAR AO PROJETO |
| AGENTS | AGENTES |
| AI | IA |
| ALL GROUPS | TODOS OS GRUPOS |
| ANOTHER QUESTION | OUTRA PERGUNTA |
| APPLICATIONS | APLICAÇÕES |
| ASK AI TO FIX | CORRIGIR COM IA |
| Ask an AI for help | Pedir ajuda a uma IA |
| BACK | VOLTAR |
| Biology | Biologia |
| BROWSE | PROCURAR |
| CallPanel | Painel de chamada |
| CANCEL | CANCELAR |
| CHECK | VERIFICAR |
| CircuitEditor | Editor de circuitos |
| CODE AGENT | AGENTE CÓDIGO |
| COLORS | CORES |
| CLAUDE TOOLS | TOOLS CLAUDE |
| CLOSE | FECHAR |
| Communication | Comunicação |
| ContactPicker | Escolha de contacto |
| CONTENT | CONTEÚDO |
| ConversationList | Conversas |
| CREATE ITS SCREENS | CRIAR OS SEUS ECRÃS |
| CREATE PROJECT | CRIAR PROJETO |
| CREATE REST API SERVER | CRIAR SERVIDOR REST |
| CREATE THE FILE | CRIAR O FICHEIRO |
| CREATE | CRIAR |
| Dark blue | Azul escuro |
| Dark mode | Modo escuro |
| DATA | DADOS |
| DECLINE AND QUIT | RECUSAR E SAIR |
| DEFINITION | DEFINIÇÃO |
| DELETE FUNCTION | EXCLUIR FUNÇÃO |
| DELETE LINK | EXCLUIR LIGAÇÃO |
| DELETE SCREEN | EXCLUIR TELA |
| DELETE THE TABLE | ELIMINAR A TABELA |
| DELETE | ELIMINAR |
| DESIGN | DESENHO |
| DeviceSwitch | Interruptor do dispositivo |
| DeviceTable | Tabela de dispositivos |
| DUPLICATE | DUPLICAR |
| EASY | FÁCIL |
| EASY ASSISTANCE | AJUDA FÁCIL |
| EquationEditor | Editor de equações |
| EXAMPLES | EXEMPLOS |
| EXECUTE | EXECUTAR |
| EXPERT | PERITO |
| EXPORT DESIGN ONLY | SÓ O DESENHO |
| EXPORT | EXPORTAR |
| FILE | FICHEIRO |
| FINALIZE | FINALIZAR |
| FOLDER MISSING | FALTA A PASTA |
| FUNCTIONS | FUNÇÕES |
| GENERATE | GERAR |
| GeometryCanvas | Figura geométrica |
| GO TO THE NEXT PAGE | IR PARA A PÁGINA SEGUINTE |
| GpsInput | Entrada GPS |
| GraphCanvas | Grafo |
| I ACCEPT | ACEITO |
| IMPORT A PROGRAM | IMPORTAR UM PROGRAMA |
| Light blue | Azul claro |
| Light mode | Modo claro |
| MAKE SOMETHING ELSE HERE | FAZER OUTRA COISA AQUI |
| Maps | Mapas |
| NEW MODEL | NOVO MODELO |
| CARD | FICHA |
| PUT IT IN THE FIELD | PÔR NO CAMPO |
| SensorGauge | Indicador de sensor |
| SerialConnection | Conexão serial |
| SerialMonitor | Monitor serial |
| Show the links | Ver as ligações |
| TRAIN AGAIN OR CHANGE | TREINAR DE NOVO OU MUDAR |
| PLUG IT IN A SCREEN | PÔR NUM ECRÃ |
| TOOL OF THE AGENTS | FERRAMENTA DOS AGENTES |
| OPEN ITS PAGE | ABRIR A PÁGINA |
| OPEN IT IN OLLAMA | VER NO OLLAMA |
| VOTE | VOTO |
| Run the tests of the program first | Executar primeiro os testes do programa |
| IMPORT A PROJECT | IMPORTAR UM PROJETO |
| IMPORT THIS EXAMPLE | IMPORTAR ESTE EXEMPLO |
| IMPORT | IMPORTAR |
| IN PROGRESS | EM CURSO |
| INSTALL | INSTALAR |
| InstrumentDial | Mostrador |
| LAUNCH | INICIAR |
| LEAVE FOR THE AGENT | DEIXAR AO AGENTE |
| LINKS | LIGAÇÕES |
| LIST INSTALLED | VER INSTALADOS |
| LIVE PREVIEW | PRÉ-VISUALIZAÇÃO AO VIVO |
| LOCK | BLOQUEAR |
| LOCKED | BLOQUEADO |
| Mathematics | Matemática |
| MessageBox | Caixa de mensagem |
| MessageList | Lista de mensagens |
| MicroscopeView | Vista de microscópio |
| MODELS | MODELOS |
| NEW DATABASE | NOVA BASE |
| NEW FIELD | NOVO CAMPO |
| NEW FUNCTION | NOVA FUNÇÃO |
| NEW INDEX | NOVO ÍNDICE |
| NEW PROJECT | NOVO PROJETO |
| NEW TABLE | NOVA TABELA |
| NEW VERSION | NOVA VERSÃO |
| NEXT | SEGUINTE |
| NO | NÃO |
| NumberInput | Campo de número |
| OPEN EDITOR | ABRIR EDITOR |
| OPEN IN BROWSER | ABRIR NAVEGADOR |
| OPEN WORKSPACE | ABRIR PROJETO |
| OPEN | ABRIR |
| OpticsBench | Banco ótico |
| OscilloscopeView | Osciloscópio |
| PACKAGE | PACOTE |
| PALETTE | PALETA |
| Physics | Física |
| PlateGrid | Placa de poços |
| PopulationPlot | Curva de população |
| PresenceLight | Luz de presença |
| PROJECT | PROJETO |
| PROJECTS | PROJETOS |
| PROPERTIES | PROPRIEDADES |
| QuantityInput | Campo de grandeza |
| QUICK CREATION | CRIAÇÃO RÁPIDA |
| READ THE FILE | LER O FICHEIRO |
| REFRESH | ATUALIZAR |
| REMOVE | REMOVER |
| RENAME | RENOMEAR |
| ResultBox | Resultado |
| RUN | EXECUTAR |
| RUNNING | ATIVA |
| SAVE | GUARDAR |
| SequenceAlignment | Alinhamento |
| SequenceEditor | Editor de sequências |
| SIMPLE | SIMPLES |
| SOURCE FOLDER | PASTA FONTE |
| SpeciesTree | Árvore das espécies |
| SQL OF THE DESIGN | SQL DO DESENHO |
| SQL | SQL |
| START AGAIN | RECOMEÇAR |
| START TRAINING | INICIAR TREINO |
| START WITH THIS SCREEN | COMEÇAR COM ESTE ECRÃ |
| STOP | PARAR |
| STRUCTURE | ESTRUTURA |
| SYNCHRONIZE | SINCRONIZAR |
| TEST | TESTAR |
| TrajectoryView | Trajetória |
| TRY THIS FUNCTION | EXPERIMENTAR ESTA FUNÇÃO |
| TRY THIS SCREEN | EXPERIMENTAR ESTE ECRÃ |
| TRY | TESTAR |
| UNLOCK | LIBERTAR |
| UPDATE THE FILE | ADAPTAR O FICHEIRO |
| VectorGrid | Grelha de vetores |
| VIEW PAGE | VER A PÁGINA |
| VIEW PROCESS | VER O PROCESSO |
| VIEW SCREEN | VER O ECRÃ |
| VIEW | VISTA |
| VIEWER | VISOR |
| WHOLE DESIGN | DESENHO TODO |
| WIDE VIEW | AMPLA |
| WORKING PROGRAM | PROGRAMA PRONTO |
| WRITE THE PROGRAM | ESCREVER O PROGRAMA |
| WRITE WITH AI | ESCREVER COM IA |
| YES | SIM |
| AiChat | Chat de IA |
| AiModel | Modelo de IA |
| AppBar | Barra da aplicação |
| ApprovalList | Aprovações |
| AudioMixer | Misturador de áudio |
| AuditLog | Registo de auditoria |
| BarcodeScanner | Leitor de códigos |
| BiometricLogin | Acesso biométrico |
| BottomTabs | Separadores em baixo |
| BudgetTable | Tabela do orçamento |
| Button | Botão |
| CalendarView | Calendário |
| CameraView | Câmara |
| Chart | Gráfico |
| CheckBox | Caixa de verificação |
| ColorPanel | Cores |
| ComboBox | Lista pendente |
| Condition | Condição |
| CurrencyConverter | Conversor de moedas |
| DataGrid | Tabela |
| DatePicker | Seletor de data |
| DialogueBox | Caixa de diálogo |
| DocumentList | Lista de documentos |
| Drawer | Menu lateral |
| EffectsPanel | Efeitos |
| EmployeeTable | Tabela de empregados |
| Equalizer | Equalizador |
| Event | Evento |
| ExportPanel | Painel de exportação |
| FileDialog | Diálogo de ficheiro |
| FileViewer | Visor de ficheiros |
| Finalize | Finalizar |
| FloatingButton | Botão flutuante |
| FormulaEditor | Editor de fórmulas |
| FunctionPlot | Gráfico de função |
| GameCanvas | Área de jogo |
| GameMenu | Menu do jogo |
| GitHub repository | Repositório GitHub |
| HealthBar | Barra de vida |
| Heatmap | Mapa de calor |
| Histogram | Histograma |
| Hud | Informação de jogo |
| Image | Imagem |
| Instruction | Instrução |
| Inventory | Inventário |
| InvoiceEditor | Editor de faturas |
| KpiTile | Indicador-chave |
| Label | Etiqueta |
| LedgerTable | Livro contabilístico |
| LevelMeter | Nível de som |
| LevelSelector | Seletor de nível |
| ListBox | Lista |
| LoanCalculator | Cálculo de empréstimo |
| LoginForm | Início de sessão |
| Loop | Ciclo |
| MCP server | Servidor MCP |
| MapView | Mapa |
| MatrixGrid | Matriz |
| MediaBin | Ficheiros importados |
| Menu | Menu |
| Minimap | Minimapa |
| MoleculeViewer | Visor de moléculas |
| MotionSensor | Sensor de movimento |
| Notification | Notificação |
| Objects of the project | Objetos do projeto |
| Opened by | Aberto por |
| Panel | Painel |
| PasswordBox | Palavra-passe |
| PortfolioTable | Tabela da carteira |
| PrintPreview | Pré-visualização |
| ProgressBar | Barra de progresso |
| RadioButton | Botão de opção |
| RecorderPanel | Gravador |
| RoleMatrix | Matriz de funções |
| ScatterPlot | Gráfico de dispersão |
| Scheduler | Agendador |
| ScoreBoard | Pontuações |
| SensorInput | Sensor |
| SettingsForm | Definições |
| ShareButton | Botão partilhar |
| SignatureBox | Assinatura |
| SimulationView | Vista de simulação |
| Slider | Cursor |
| SpectrumPlot | Espectro |
| SpriteView | Sprite |
| Start from | Partir de |
| StatisticsPanel | Estatísticas |
| StatusBar | Barra de estado |
| StockTable | Tabela de stock |
| SubtitleEditor | Editor de legendas |
| SurfacePlot | Superfície 3D |
| SwipeList | Lista deslizante |
| Tabs | Separadores |
| Text | Texto |
| TextArea | Texto longo |
| TextBox | Caixa de texto |
| TextViewer | Visor de texto |
| TileMap | Mapa de mosaicos |
| Timeline | Linha de tempo |
| TransitionsPanel | Transições |
| TreeView | Vista em árvore |
| UnitConverter | Conversor de unidades |
| UserTable | Tabela de utilizadores |
| VideoPlayer | Leitor de vídeo |
| VirtualJoystick | Joystick virtual |
| WaveformView | Forma de onda |
| WebRequest | Pedido web |
| What it does | O que faz |
| Working programs | Programas prontos |

## Anexo F. As propriedades

As propriedades de cada objeto, além do nome, do texto e do tamanho. Uma propriedade vazia deixa a escolha ao Claude Code.

| Objeto | PROPERTIES |
| --- | --- |
| Ecrã de uma aplicação de computador | **Title** (Título), **Background color** (Cor do fundo), **Color theme** (Tema de cores), **First screen** (Primeiro ecrã), **Sign-in required** (Início de sessão obrigatório), **Role allowed** (Função permitida), **When it opens** (Quando se abre), **The user can resize it** (O utilizador pode mudar o tamanho), **Place at the opening** (Lugar na abertura), **Maximized at the opening** (Maximizado na abertura), **Close button** (Botão de fecho), **Icon** (Ícone), **Background image** (Imagem de fundo), **Smallest width** (Largura mínima), **Smallest height** (Altura mínima), **Scroll bars when needed** (Barras de deslocamento se necessário), **When it closes** (Ao fechar), **Ask before losing changes** (Perguntar antes de perder alterações), **Refresh every, in seconds** (Atualizar a cada, em segundos), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
| Ligação entre ecrãs | **How it opens** (Como se abre), **Close the first screen** (Fechar o primeiro ecrã), **The user can go back** (O utilizador pode voltar), **Transition** (Transição), **Values to pass, one per line** (Valores a passar, um por linha), **Only when** (Só quando), **Question before the action** (Pergunta antes da ação), **Keyboard shortcut** (Atalho de teclado), **Role allowed** (Função permitida), **Duration of the transition in milliseconds** (Duração da transição em milissegundos), **Values to bring back, one per line** (Valores a devolver, um por linha), **Load the second screen in advance** (Carregar o segundo ecrã antecipadamente), **Message when it is refused** (Mensagem quando é recusado), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
| Todos os plugs | **Font size** (Tamanho do texto), **Bold** (Negrito), **Alignment** (Alinhamento), **Text color** (Cor do texto), **Background color** (Cor do fundo), **When the window grows** (Quando a janela cresce), **Visible** (Visível), **Enabled** (Ativado), **Tooltip** (Dica), **Tab order** (Ordem de tabulação), **Font** (Tipo de letra), **Italic** (Itálico), **Border color** (Cor da borda), **Border thickness** (Espessura da borda), **Rounded corners** (Cantos arredondados), **Opacity in percent** (Opacidade em percentagem), **Inner margin** (Margem interior), **Pointer** (Ponteiro), **Visible only when** (Visível só quando), **Enabled only when** (Ativo só quando), **Message when the value is refused** (Mensagem quando o valor é recusado), **Keep the value for the next start** (Guardar o valor para o próximo arranque), **Name for screen readers** (Nome para leitores de ecrã), **Identifier for the tests** (Identificador para os testes), **Remarks for the developer** (Observações para o programador) |
| Label<br>Etiqueta | **Data shown** (Dado mostrado), **On several lines** (Em várias linhas) |
| Button<br>Botão | **Question before the action** (Pergunta antes da ação), **Keyboard shortcut** (Atalho de teclado), **Started by Enter** (Iniciado por Enter), **Role allowed** (Função permitida) |
| TextBox<br>Caixa de texto | **Data shown** (Dado mostrado), **Value at the start** (Valor inicial), **Hint in the empty field** (Ajuda no campo vazio), **Required** (Obrigatório), **Read only** (Só leitura), **Maximum length** (Comprimento máximo), **Format to check** (Formato a verificar) |
| PasswordBox<br>Palavra-passe | **Hint in the empty field** (Ajuda no campo vazio), **Required** (Obrigatório), **Minimum length** (Comprimento mínimo) |
| TextArea<br>Texto longo | **Data shown** (Dado mostrado), **Value at the start** (Valor inicial), **Hint in the empty field** (Ajuda no campo vazio), **Required** (Obrigatório), **Read only** (Só leitura), **Maximum length** (Comprimento máximo) |
| CheckBox<br>Caixa de verificação | **Data shown** (Dado mostrado), **Checked at the start** (Marcado no início) |
| RadioButton<br>Botão de opção | **Data shown** (Dado mostrado), **Checked at the start** (Marcado no início), **Group** (Grupo) |
| ComboBox<br>Lista pendente | **Data shown** (Dado mostrado), **Table** (Tabela), **Items, one per line** (Itens, um por linha), **Value at the start** (Valor inicial), **Required** (Obrigatório), **Other values allowed** (Outros valores permitidos) |
| ListBox<br>Lista | **Table** (Tabela), **Items, one per line** (Itens, um por linha), **Several choices** (Várias escolhas) |
| DataGrid<br>Tabela | **Table** (Tabela), **Columns, one per line** (Colunas, uma por linha), **Sort by column** (Ordenar por coluna), **Filter** (Filtro), **Read only** (Só leitura), **Several choices** (Várias escolhas), **Rows per page** (Linhas por página) |
| TreeView<br>Vista em árvore | **Table** (Tabela), **Items, one per line** (Itens, um por linha), **Several choices** (Várias escolhas) |
| DatePicker<br>Seletor de data | **Data shown** (Dado mostrado), **Required** (Obrigatório), **First date** (Primeira data), **Last date** (Última data) |
| Slider<br>Cursor | **Data shown** (Dado mostrado), **Minimum** (Mínimo), **Maximum** (Máximo), **Value at the start** (Valor inicial), **Step size** (Incremento) |
| ProgressBar<br>Barra de progresso | **Data shown** (Dado mostrado), **Minimum** (Mínimo), **Maximum** (Máximo), **Value at the start** (Valor inicial) |
| Image<br>Imagem | **File** (Ficheiro), **Size of the image** (Tamanho da imagem), **Description for screen readers** (Descrição para leitores de ecrã) |
| Chart<br>Gráfico | **Table** (Tabela), **Kind of chart** (Tipo de gráfico), **Horizontal axis** (Eixo horizontal), **Vertical axis** (Eixo vertical), **Legend** (Legenda), **Refresh every, in seconds** (Atualizar a cada, em segundos) |
| TextViewer<br>Visor de texto | **Data shown** (Dado mostrado), **Copy button** (Botão de cópia) |
| Tabs<br>Separadores | **Items, one per line** (Itens, um por linha) |
| FileViewer<br>Visor de ficheiros | **File extensions allowed** (Extensões de ficheiro permitidas) |
| Scheduler<br>Agendador | **Repeat every, in seconds** (Repetir a cada, em segundos), **Start with the program** (Iniciar com o programa) |
| WebRequest<br>Pedido web | **Method** (Método), **Address** (Endereço), **Headers, one per line** (Cabeçalhos, um por linha), **Time limit in seconds** (Limite de tempo em segundos) |
| AiModel<br>Modelo de IA | **Model** (Modelo), **Instructions** (Instruções), **Time limit in seconds** (Limite de tempo em segundos) |
| AiChat<br>Chat de IA | **Model** (Modelo), **Instructions** (Instruções), **Keep the conversation** (Guardar a conversa) |
| Finance<br>Finanças | **Table** (Tabela), **Read only** (Só leitura), **Currency** (Moeda), **Decimals** (Casas decimais) |
| Science<br>Ciência | **Table** (Tabela), **Unit** (Unidade), **Decimals** (Casas decimais), **Horizontal axis** (Eixo horizontal), **Vertical axis** (Eixo vertical), **Refresh every, in seconds** (Atualizar a cada, em segundos) |
| Administration<br>Administração | **Table** (Tabela), **Read only** (Só leitura), **Role allowed** (Função permitida), **Refresh every, in seconds** (Atualizar a cada, em segundos) |
| Video and audio<br>Vídeo e áudio | **File** (Ficheiro), **Start with the program** (Iniciar com o programa), **Repeat** (Repetir), **Volume in percent** (Volume em percentagem) |
| Games<br>Jogos | **File** (Ficheiro), **Frames per second** (Imagens por segundo) |
| SensorGauge<br>Indicador de sensor | **Data shown** (Dado mostrado), **Minimum** (Mínimo), **Maximum** (Máximo), **Value at the start** (Valor inicial) |
| DeviceSwitch<br>Interruptor do dispositivo | **Data shown** (Dado mostrado), **Checked at the start** (Marcado no início) |
| DeviceTable<br>Tabela de dispositivos | **Table** (Tabela), **Columns, one per line** (Colunas, uma por linha), **Sort by column** (Ordenar por coluna), **Filter** (Filtro), **Read only** (Só leitura), **Several choices** (Várias escolhas), **Rows per page** (Linhas por página) |
| SerialConnection<br>Conexão serial | **Speed in bauds** (Velocidade em bauds), **Role allowed** (Função permitida) |
| MapView<br>Mapa | **Table** (Tabela), **Latitude field** (Campo da latitude), **Longitude field** (Campo da longitude), **Name field** (Campo do nome), **Position at the start** (Posição no início), **Line between the points** (Linha entre os pontos), **Map background** (Fundo do mapa), **Address of another background** (Endereço de outro fundo) |
| GpsInput<br>Entrada GPS | **Data shown** (Dado mostrado), **Value at the start** (Valor inicial), **Hint in the empty field** (Ajuda no campo vazio), **Required** (Obrigatório), **Read only** (Só leitura) |
| Menu | **Items, one per line** (Itens, um por linha) |
| FileDialog<br>Diálogo de ficheiro | **File extensions allowed** (Extensões de ficheiro permitidas), **Several files** (Vários ficheiros) |
| Link<br>Ligação | **Address** (Endereço), **Open in a new tab** (Abrir num novo separador) |
| NavBar<br>Barra de navegação | **Items, one per line** (Itens, um por linha) |
| Form<br>Formulário | **Table** (Tabela), **Question before the action** (Pergunta antes da ação) |
| FileUpload<br>Envio de ficheiro | **File extensions allowed** (Extensões de ficheiro permitidas), **Several files** (Vários ficheiros), **Maximum size in MB** (Tamanho máximo em MB), **Required** (Obrigatório) |
| Mobile<br>Telemóvel | **Message when the permission is asked** (Mensagem ao pedir a autorização) |
| Pedido de uma API web | **Sign-in required** (Início de sessão obrigatório), **Role allowed** (Função permitida), **Request body** (Corpo do pedido), **Response** (Resposta), **Success code** (Código de sucesso), **Requests per minute** (Pedidos por minuto), **Keep the answer, in seconds** (Guardar a resposta, em segundos), **Time limit in seconds** (Limite de tempo em segundos), **Format of the answer** (Formato da resposta), **Error answers** (Respostas de erro), **Query parameters, one per line** (Parâmetros de consulta, um por linha), **Maximum size in MB** (Tamanho máximo em MB), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
| Função | **When it runs** (Quando é executada), **Repeat every, in seconds** (Repetir a cada, em segundos), **In the background** (Em segundo plano), **Parameters, one per line** (Parâmetros, um por linha), **Result** (Resultado), **Message when it fails** (Mensagem se falhar), **Time limit in seconds** (Limite de tempo em segundos), **Role allowed** (Função permitida), **Only one at a time** (Só uma de cada vez), **The user can stop it** (O utilizador pode pará-la), **Undo everything when it fails** (Anular tudo quando falha), **Example of a call and its result** (Exemplo de uma chamada e o seu resultado), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
| Todos os passos | **Keep the result as** (Guardar o resultado como), **If it fails** (Se falhar), **Number of tries** (Número de tentativas), **Active** (Ativo), **Only when** (Só quando), **Wait before, in milliseconds** (Esperar antes, em milissegundos), **Message when it fails** (Mensagem se falhar), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
| Read value<br>Ler valor | **Required** (Obrigatório) |
| Set value<br>Definir valor | **Value** (Valor) |
| Open screen<br>Abrir ecrã | **Values to pass, one per line** (Valores a passar, um por linha) |
| Read data<br>Ler dados | **Table** (Tabela), **Condition** (Condição), **Sort by** (Ordenar por), **Maximum number of rows** (Número máximo de linhas) |
| Write data<br>Escrever dados | **Table** (Tabela), **What to write** (O que escrever), **Values to pass, one per line** (Valores a passar, um por linha) |
| Delete data<br>Eliminar dados | **Table** (Tabela), **Condition** (Condição), **Question before the action** (Pergunta antes da ação) |
| Condition<br>Condição | **Condition** (Condição) |
| Loop<br>Ciclo | **For each** (Para cada), **Number of times** (Número de vezes), **Stop when** (Parar quando) |
| Calculate<br>Calcular | **Formula** (Fórmula), **Decimals** (Casas decimais) |
| Call API<br>Chamar API | **Method** (Método), **Address** (Endereço), **Headers, one per line** (Cabeçalhos, um por linha), **Request body** (Corpo do pedido), **Time limit in seconds** (Limite de tempo em segundos) |
| Ask model<br>Perguntar ao modelo | **Question** (Pergunta), **Time limit in seconds** (Limite de tempo em segundos) |
| Run agent<br>Executar agente | **Question** (Pergunta), **Time limit in seconds** (Limite de tempo em segundos) |
| Check permission<br>Verificar permissão | **Role allowed** (Função permitida) |
| Send email<br>Enviar e-mail | **To** (Para), **Subject** (Assunto), **Question before the action** (Pergunta antes da ação) |
| Schedule task<br>Agendar tarefa | **Repeat every, in seconds** (Repetir a cada, em segundos) |
| Compose email | **To** (Para), **Subject** (Assunto) |
| Open serial port<br>Abrir porta serial | **Port name** (Nome da porta), **Speed in bauds** (Velocidade em bauds) |
| Send over serial<br>Enviar pela serial | **Text to send** (Texto a enviar) |
| Read serial line<br>Ler linha serial | **Time limit in seconds** (Limite de tempo em segundos) |
| Read sensor value<br>Ler valor do sensor | **Name of the value** (Nome do valor), **Time limit in seconds** (Limite de tempo em segundos) |
| Send over MQTT<br>Enviar por MQTT | **Address** (Endereço), **Topic** (Tópico), **Text to send** (Texto a enviar), **User name** (Nome de utilizador), **Environment variable of the password** (Variável de ambiente da palavra-passe), **Time limit in seconds** (Limite de tempo em segundos) |
| Read from MQTT<br>Ler do MQTT | **Address** (Endereço), **Topic** (Tópico), **User name** (Nome de utilizador), **Environment variable of the password** (Variável de ambiente da palavra-passe), **Time limit in seconds** (Limite de tempo em segundos) |
| Read GPS position<br>Ler posição GPS | **Time limit in seconds** (Limite de tempo em segundos) |
| Distance between points<br>Distância entre pontos | **From** (De), **To** (Para) |
| Show on map<br>Mostrar no mapa | **Position** (Posição) |
| Show message<br>Mostrar mensagem | **Message** (Mensagem), **Kind of message** (Tipo de mensagem) |
| Ligação entre passos | **Followed when** (Seguida quando), **Condition** (Condição), **Priority** (Prioridade), **Wait in milliseconds** (Espera em milissegundos), **Values to pass, one per line** (Valores a passar, um por linha), **Active** (Ativo), **Remarks for the developer** (Observações para o programador) |
| Ficheiro | **Back up** (Cópia de segurança), **Copies to keep** (Cópias a guardar), **Separator** (Separador), **Read only** (Só leitura), **Create the tables** (Criar as tabelas), **First rows to add** (Primeiras linhas a adicionar), **Text encoding** (Codificação do texto), **Encrypted file** (Ficheiro cifrado), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
| Servidor de base de dados | **Port** (Porta), **Schema** (Esquema), **User name** (Nome de utilizador), **Environment variable of the password** (Variável de ambiente da palavra-passe), **Encrypted connection** (Ligação cifrada), **Maximum number of connections** (Número máximo de ligações), **Time limit in seconds** (Limite de tempo em segundos), **Read only** (Só leitura), **Create the tables** (Criar as tabelas), **First rows to add** (Primeiras linhas a adicionar), **Text encoding** (Codificação do texto), **Encrypted file** (Ficheiro cifrado), **Write in the log** (Escrever no registo), **Remarks for the developer** (Observações para o programador) |
