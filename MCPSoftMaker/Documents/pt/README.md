# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | [Español](../es/README.md) | **Português** | [中文](../zh/README.md) | [日本語](../ja/README.md) | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> A interface e os documentos em inglês são a referência: as traduções foram escritas pelo Claude e não foram verificadas por falantes nativos.

O MCPSoftMaker é um programa gráfico e um servidor MCP para o Claude Code. Desenha um programa com um ecrã visual, e o Claude Code escreve o seu código-fonte num projeto real no seu disco. Funciona no Windows, no Linux e no macOS.

![Uma loja desenhada no MCPSoftMaker: o design, a paleta e as propriedades](design.png)

| Documento | Conteúdo |
| --- | --- |
| [Guia de instalação](Installation.md) ([PDF](Installation.pdf)) | Como transferir e instalar o programa, e ligá-lo ao Claude |
| [Guia do utilizador](UserGuide.md) ([PDF](UserGuide.pdf)) | Como instalar e usar o programa, passo a passo |
| [Guia de referência](Guide.md) ([PDF](Guide.pdf)) | Cada página, opção, formato e limite |
| [Exemplos](../../Examples/README.md) | 77 projetos para importar (em inglês) |
| [Todas as línguas](../README.md) | Os documentos em onze línguas |

**Versão de demonstração.** Estes instaladores contêm a versão de demonstração do MCPSoftMaker: todas as funções, durante 10 minutos. Depois espera 10 minutos antes de a iniciar de novo. Os 10 minutos continuam a contar com a janela fechada, e o servidor MCP partilha-os. Os seus projetos ficam guardados, e os programas que cria não têm limite de tempo.

## Criar um programa em minutos, com ou sem o Claude Code

Escreva o que o programa gere, veja os seus ecrãs enquanto escreve, experimente-os e clique em RUN. O MCPSoftMaker escreve sozinho o código-fonte para os frameworks C# e para Python (Tkinter, Flask, Bottle, FastAPI); o Claude Code, ou você, podem escrever o resto ou ir mais longe.

- **QUICK CREATION**: uma linha para cada coisa a gerir, como `Customers: Name, Email`. As tabelas, as suas ligações, os ecrãs ou as rotas, e as funções são criados logo.
- **Pré-visualização**: VIEW SCREEN, VIEW PAGE ou VIEW PROCESS, em baixo à direita, executa o desenho com linhas de exemplo antes de existir código.
- **WRITE THE PROGRAM**: o desenho torna-se código C# ou Python real, sem nenhuma IA. O seu próprio código nunca é alterado.
- **Outra linguagem**: em RUN, o mesmo desenho também arranca nas outras linguagens do seu tipo de programa, como Python para uma janela C#.
- **PACKAGE**: cria instaladores para Windows, Linux e macOS, assinados se quiser, com as mesmas páginas que o do MCPSoftMaker.
- **Primeiro ecrã**: escolha o ecrã que abre primeiro, também com RUN. VIEW redesenha a árvore do projeto a partir dele.
- **DEFINITION**: um duplo clique ou um clique direito num objeto mostra o que é, as suas ligações, todas as propriedades e ações.
- **Várias bases de dados**: ligações entre as suas tabelas, índices para uma leitura mais rápida, e um visualizador, VIEWER, que as desenha todas.
- **Ecrãs prontos**: 127 conjuntos em doze áreas, entre elas finanças, sistema, rede, OS e comunicação. O ponteiro mostra uma imagem de cada um. Cada uma das doze áreas tem pelo menos dez conjuntos.
- **Ciências e mensagens**: plugs, passos e ecrãs prontos para matemática, física, biologia e comunicação, com fórmulas que calculam mesmo.
- **Quatro temas**: claro, escuro, azul claro e azul escuro, com o pequeno desenho em cima à direita.
- **Dispositivos e mapas**: leia um sensor ou comande uma placa por USB, porta série ou MQTT, com um dispositivo simulado para começar; mostre pontos GPS num mapa e meça distâncias.
- **DELETE**: elimina um projeto, a sua pasta e o seu repositório do GitHub, depois de uma confirmação.

![VIEW SCREEN](../images/preview.png)

![VIEW SCREEN](../images/devices-preview.png)

*O exemplo SensorStation na pré-visualização, com um dispositivo simulado. Mapa: © OpenStreetMap contributors.*

## Uma visita em imagens

**1. Comece por um exemplo ou por um novo projeto.** 30 exemplos são programas completos com os seus testes e 47 são modelos para alterar e mandar escrever.

![A página EXAMPLES](../images/examples.png)

**2. Desenhe os ecrãs e diga o que acontece.** Uma função é uma cadeia de passos; uma condição tem dois caminhos.

![A página FUNCTIONS](../images/functions.png)

**3. Peça ao Claude Code que escreva o programa.** Ele lê o design, escreve o código, compila-o e testa-o.

![A página CODE AGENT](../images/claude-code.png)

**4. Execute-o, teste-o e finalize-o.** Em qualquer momento, desde o primeiro minuto do projeto.

![A página RUN](../images/run.png)

**5. Dá-lo a outras pessoas.** PACKAGE cria os instaladores, com uma assinatura se a quiser.

![PACKAGE](../images/package.png)

**6. Use os programas terminados.** Um clique inicia-os, e os programas web mostram a sua saída.

![A página APPLICATIONS](../images/applications.png)

**7. Faça a gestão de todos os projetos.** Duplique, mude o nome, exporte para um só ficheiro, importe e retire.

![A página PROJECTS](../images/projects.png)

## Funcionalidades

- **Novo projeto**: aplicação de ambiente de trabalho, servidor web, API web ou aplicação móvel em C#, Python, TypeScript, JavaScript, Java, Rust ou C++. Cada framework mostra a sua licença e os componentes pagos estão assinalados. Testes, GitHub Actions, Dockerfile, licença e README são opcionais ou incluídos.
- **Importar um programa**: traga um programa escrito fora do MCPSoftMaker. Reconhece a linguagem e o framework, verifica se o MCPSoftMaker consegue compilá-lo, mostra uma janela de validação e, após a sua confirmação, copia-o para um novo projeto, inicia um repositório Git e pode enviá-lo para o GitHub. As saídas de compilação, as caches e os ficheiros que podem conter segredos ficam de fora. Os seus ecrãs, ligações, funções, dados e modelos são lidos do código e desenhados no MCPSoftMaker.
- **Com ou sem Claude Code**: a conceção, a geração da estrutura, a edição no seu próprio editor, a execução, a exportação e a importação funcionam todas sem Claude Code. Só é necessário para fazer o MCPSoftMaker escrever um programa para si a partir da página CODE AGENT.
- **Primeiro local**: o projeto fica numa pasta local com um repositório Git. Um repositório GitHub existente pode ser ligado e sincronizado.
- **Editor**: encontra o Visual Studio Code, o Cursor, o Visual Studio e o Rider, e instala as extensões da linguagem no Visual Studio Code e no Cursor.
- **Espaços de trabalho**: um por projeto, em grupos. Uma árvore mostra todo o projeto. Um espaço de trabalho pode ser bloqueado.
- **EASY, SIMPLE e EXPERT**: três botões em cima à direita escolhem a vista. EASY é para quem nunca fez um programa: cada página explica-se sozinha, e **EASY ASSISTANCE** cria consigo, uma pergunta de cada vez, com exemplos e a ajuda de uma IA quando existe uma. SIMPLE, a vista do primeiro arranque, mostra só o que um programa pequeno precisa. EXPERT mostra todas as páginas e opções.
- **DESIGN**: arraste plugs (controlos ou pontos de acesso) para um ecrã, mova-os e mude o seu tamanho, e depois arraste de um ponto laranja até outro plug para os ligar.
- **LINKS**: mapa das janelas, janelas filhas MDI, espaços de trabalho, diálogos, páginas ou recursos, e das ligações entre eles.
- **FUNCTIONS**: passos ligados entre si e aos objetos do projeto.
- **Propriedades e ações**: ecrãs, plugs, ligações, funções, passos e dados têm as suas próprias propriedades, definidas antes de o Claude Code escrever o código. O menu ACTIONS faz logo os trabalhos habituais: duplicar, alinhar, inverter uma ligação, inserir um passo, ordenar.
- **DATA**: SQLite, PostgreSQL, SQL Server, MySQL, JSON, CSV ou XML, com tabelas. O SQLite e o armazenamento em ficheiros podem ser criados na pasta do projeto. Um editor constrói as tabelas, mostra e altera as linhas do ficheiro, e executa comandos SQL.
- **MODELS**: um assistente (Scenario, Data, Train, Evaluate, Use) que treina um pequeno modelo no seu computador: geração de texto, classificação de textos, perguntas e respostas, previsão de um número ou grupos de textos. Também usa os modelos do Ollama e 24 micromodelos da Microsoft e de outras empresas, volta a treinar um modelo e combina vários modelos num só.
- **AGENTS**: agentes de IA simples ou recursivos para o seu programa, com Claude ou Ollama.
- **CLAUDE TOOLS**: skills, subagentes, hooks e servidores MCP para o Claude Code.
- **CODE AGENT**: um pedido que envia o design e o seu texto ao Claude Code.
- **Escolha do agente**: a qualquer momento, a lista da esquerda escolhe quem escreve o código: Claude Code, Codex (ChatGPT), Mistral Vibe, GitHub Copilot, Gemini CLI, Cursor e outros 16, o seu próprio comando, ou uma página web como o ChatGPT ou o Le Chat.
- **COLORS** (CORES): temas já prontos, ou as suas próprias cores para o fundo, os textos e os botões, para um plug, um ecrã ou todo o programa, em janelas e páginas web.
- **RUN**: inicia e testa o programa em qualquer momento, instala os pacotes dos projetos Python e Node.js, e abre um programa web no navegador. Depois de uma falha, um clique prepara o pedido para o Claude Code a corrigir.
- **APPLICATIONS**: os programas finalizados, com a sua versão e as suas notas, para iniciar, parar, atualizar ou retirar.
- **PROJECTS**: duplique, mude o nome, exporte, importe ou retire os projetos da base de dados. Um projeto exportado é um só ficheiro `.softmaker`, com ou sem o seu código-fonte. Os segredos e os ficheiros ignorados pelo Git ficam de fora.
- **Onze línguas**: a interface começa em inglês. A lista em cima à direita muda-a para francês, alemão, italiano, espanhol, português, chinês, japonês, árabe, russo ou hindi, e cada página mantém a mesma disposição.
- **EXAMPLES**: 77 projetos para todos os frameworks, na pasta [Examples](../../Examples/README.md).

### Aplicações de secretária

| Linguagem | Frameworks |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

Os programas WPF e Windows Forms só iniciam no Windows. O Linux e o macOS podem compilá-los mesmo assim. Um projeto .NET MAUI precisa de mais uma instalação, que pede direitos de administrador: `dotnet workload install maui-windows`.

### Sites web e API web

| Linguagem | Site web | API web |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django, Flask com Jinja2, FastAPI com Jinja2, Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React (TSX ou JSX), Vue (Vite), Express com EJS | Express, Fastify |
| Java | Spring Boot com Thymeleaf | Spring Boot REST, Javalin |
| Rust | Axum com Askama | Axum |
| C++ | Drogon com páginas CSP (CMake) | Crow (CMake) |

- O **Django** traz o seu site de administração e o SQLite. Num servidor real, defina `DJANGO_SECRET_KEY`, `DJANGO_ALLOWED_HOSTS` e, atrás de HTTPS, `DJANGO_TRUSTED_ORIGINS`.
- O **React** usa o Vite. As páginas são executadas no navegador: os seus dados vêm de uma API web. O Dockerfile serve-as com o nginx.

### Aplicações móveis

| Framework | Linguagem | Funciona em |
| --- | --- | --- |
| Avalonia | C# | Android, iPhone e computador |
| .NET MAUI | C# | Android e iPhone |
| Blazor PWA | C# | O navegador de qualquer telefone, sem loja de aplicações |
| Kivy | Python | Android e iPhone |
| Expo | TypeScript | Android e iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android, iPhone e computador |

O README de cada projeto dá os comandos para um telefone. O Android precisa do SDK Android e de Java; um iPhone precisa de um Mac com Xcode.

### Plugs por área e ecrãs já preparados

As paletas de DESIGN e FUNCTIONS têm plugs e passos para ciência, administração, finanças, vídeo e áudio, jogos, e-mail e telemóvel. **ADD READY-MADE SCREENS** desenha os ecrãs, as ligações e as funções de toda uma área. São um design: o Claude Code escreve depois o código.

![DESIGN: Physics](../images/science.png)

![DESIGN: Cores](../images/colors.png)

### Código C# adicionado ao projeto

Este código não precisa nem do MCPSoftMaker nem do Windows. Um programa noutra linguagem chama-o através do servidor REST.

| Projeto | Conteúdo |
| --- | --- |
| `<Name>.Models` | Os modelos treinados e os clientes Ollama, sem qualquer pacote |
| `<Name>.Agents` | Os agentes de IA, com os seus limites (turnos, níveis, agentes, tokens, minutos) e aprovações |
| `<Name>.Api` | Servidor REST para os modelos e os agentes |
| `<Name>.Security` | A biblioteca de segurança própria: cifras, TCP e o ML-KEM pós-quântico, sem nenhum pacote |

Um agente Claude usa a API Claude, que é faturada separadamente do Claude Code:

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

O seu modelo predefinido, Claude Opus 5.6, precisa de uma retenção de dados de 30 dias. Se o Claude recusar um pedido, um modelo de reserva pode responder.

### Segurança, cifragem e comunicação

A um projeto pode ser dada uma biblioteca de segurança própria, **sem pacote externo**, escrita para C# e para Rust. É copiada para o projeto como `<Name>.Security` (um módulo Rust `security`), e as paletas DESIGN e FUNCTIONS ganham passos de segurança (cifrar, decifrar, calcular uma impressão, assinar, verificar uma assinatura, trocar uma chave, derivar uma chave de uma senha, além do servidor TCP, conectar, enviar e receber).

| Parte | Conteúdo |
| --- | --- |
| Cifras | AES-256-GCM e ChaCha20-Poly1305 (autenticados), senhas PBKDF2, SHA-2, HMAC; em C# também RSA-OAEP, ECDH e ECDSA |
| Pós-quântico | ML-KEM-768 (FIPS 203), escrito do zero sobre um Keccak próprio, com um envelope que o une a uma cifra rápida. As versões C# e Rust concordam byte a byte |
| Comunicação | Um cliente e um servidor TCP sobre IPv4 e IPv6 ao mesmo tempo, com um modo seguro opcional: TLS em C#, um canal cifrado com ML-KEM em Rust |

As cifras comuns em C# usam a criptografia integrada na plataforma, que é testada; o ML-KEM pós-quântico e os hashes são próprios, para que um programa não dependa de nada externo. A criptografia própria é fornecida para este produto; audite-a antes de um uso de alto risco.

Um projeto C# também pode ser **ofuscado e protegido** na finalização:

- **Ofuscar** esconde as cadeias de texto em claro do programa. O trabalho é feito numa cópia, por isso o seu próprio código-fonte nunca é alterado, e os lugares onde uma cadeia não pode tornar-se uma chamada (constantes, atributos, rótulos `case`, cadeias interpoladas, literais e em bruto) são deixados intactos.
- **Anti-adulteração** constrói uma versão Release reforçada (sem símbolos, sem suporte a depurador), faz o programa acabado recusar ser executado sob um depurador, e sela-o com o seu próprio hash para que uma alteração posterior do ficheiro seja notada. Um programa gerido não pode guardar um verdadeiro segredo: isto trava portanto a adulteração ocasional e a depuração comum, não um engenheiro reverso paciente.

Escolha as opções ao criar um projeto, ou acrescente-as mais tarde com a ferramenta `add_security`.

### E-mail

A paleta FUNCTIONS tem um grupo **Email** para que um programa use o correio como cliente, como servidor ou ambos: abrir uma caixa de correio e enviar com SMTP, obter e ler com IMAP ou POP3, compor uma mensagem com os seus anexos, executar um servidor que recebe por SMTP em IPv4 e IPv6, e tratar o correio recebido analisando-o e filtrando-o por regras. O Claude Code escreve-os com a biblioteca de correio do projeto, como o MailKit para C#; o design só regista a intenção e os nomes, nunca uma conta nem uma palavra-passe.

## Começar

Transfira o instalador do seu sistema da pasta [Installation](../../Installation) e siga o [guia de instalação](Installation.md). O código-fonte está num repositório privado.

## Usar a partir do Claude Code

O Claude pode abrir a interface, importar um exemplo, criar, duplicar e exportar projetos, adicionar ecrãs, controlos, ligações, fontes de dados, funções, ecrãs já preparados, modelos, agentes, um servidor REST e ferramentas do Claude Code, ler um design e tratar os pedidos guardados com **LEAVE FOR THE AGENT**. A interface aberta mostra as alterações em menos de dois segundos.

## O que o Claude Code pode fazer

**GENERATE** executa o Claude Code na pasta do projeto, com a sua conta e os seus limites de utilização. Pode alterar ficheiros e executar os comandos de compilação, de teste e de pacotes da linguagem. Os outros comandos são recusados. Reveja o código antes de o publicar.

## Limites

- O MCPSoftMaker é compilado, instalado e testado no Windows, no Linux (Ubuntu) e no macOS pelo GitHub Actions. No macOS são executados todos os testes exceto o que verifica se a disposição é a mesma em todos os idiomas, que depende da medição do texto do sistema. No Linux e no macOS, ninguém usou ainda a sua janela à mão. Outro sistema Unix, como o FreeBSD, precisa de uma versão do .NET 11 para ele, e não foi experimentado.
- No Linux e no macOS, **STOP** termina logo um programa finalizado que tem uma janela, sem perguntar se quer guardar.
- RUN e FINALIZE foram testados com projetos C#, Python e Rust. Os comandos para Node.js e Java não foram experimentados a partir de RUN. Uma aplicação para telefone não pode ser finalizada.
- Os programas que o MCPSoftMaker escreve sozinho foram construídos e experimentados com os frameworks C#. A versão móvel só foi experimentada num computador.
- Os programas que o Claude Code escreve a partir dos 47 exemplos de modelo não foram testados.
- Um projeto importado contém código que outra pessoa pode ter escrito: execute-o só se confiar no seu autor.
- O repositório GitHub já tem de existir: o MCPSoftMaker não o cria.
- Um conflito de sincronização nunca é forçado: a troca é cancelada e o conflito tem de ser resolvido num editor.
- O desenho é lido do código quando se importa um programa. As alterações feitas depois no código não aparecem na interface.
- Os projetos C#, Django, Flask, FastAPI, React, Express, Swing e Spring Boot, Tkinter, PySide6, Electron, a versão de secretária do Avalonia móvel, a PWA, o Expo e os projetos Rust foram compilados ou testados. A janela Kivy e o projeto Android Java ainda não foram executados.
- Os Dockerfiles e os fluxos do GitHub Actions ainda não foram executados.
- Ainda não foi instalada nenhuma aplicação num telefone. O código Android, iPhone e MAUI móvel compila, mas os pacotes a instalar não foram criados.
- O .NET MAUI para computador foi compilado e iniciado no Windows, não num Mac.
- Os agentes foram testados com servidores Claude e Ollama simulados, não com os serviços reais.
- Um pequeno modelo treinado imita o estilo dos seus textos: não conhece factos. Os modelos multimodais são usados através do Ollama, não são criados.
- O servidor REST só responde ao computador local e não tem início de sessão. Adicione um, com HTTPS, antes de o publicar.
- As bases de dados em servidor são descritas no design; o Claude Code escreve a ligação.
- Os programas Python que o MCPSoftMaker escreve foram experimentados no Windows, com Python 3.13.
- Os instaladores de PACKAGE foram criados no Windows para os três sistemas. Os de Windows foram experimentados: instalar e desinstalar. Os de Linux e macOS não foram iniciados, os de programas Rust não foram criados, e a assinatura da Apple não foi experimentada.

## Armazenamento e segurança

Os espaços de trabalho são guardados em `softmaker.db` (SQLite), na pasta de dados:

| Sistema | Pasta de dados |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux e outros Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

Defina `MCPSOFTMAKER_DB` para usar outro ficheiro. Os programas C# e Rust finalizados estão ao lado, na pasta `apps`. Nunca escreva uma palavra-passe num pedido ou numa fonte de dados: nenhum dos dois é cifrado. O design também é escrito em `.softmaker/DESIGN.md`, no projeto, por isso é enviado para o seu repositório GitHub.

## Estrutura

- `src/MCPSoftMaker.Core`: metadados, ficheiros de projeto, pacotes, execução, aplicações, modelos, agentes, Git, editores e Claude Code. `Portable` e `Templates` contêm o código copiado para os projetos.
- `src/MCPSoftMaker`: interface Avalonia, e servidor MCP com `--mcp`.
- `Examples`: uma pasta para cada exemplo, copiada para junto do programa.
- `Install`: o instalador gráfico do tipo assistente para Windows, Linux e macOS.
- `Documents`: os documentos em onze línguas, uma pasta para cada tradução. `python build.py` escreve os seus ficheiros PDF.
- `tests/MCPSoftMaker.Tests`: núcleo, pacotes, interface (rato simulado), servidor MCP, código gerado e exemplos. `Screenshots.cs` volta a desenhar as imagens dos guias.

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

Os `GeneratedCodeTests` e os `ExampleRunTests` compilam e executam projetos reais, e demoram vários minutos. Os segundos precisam do Python 3, e do Rust para os seus exemplos. O GitHub Actions executa todos os testes no Windows, no Linux e no macOS. Só para os testes rápidos, adicione `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`.
