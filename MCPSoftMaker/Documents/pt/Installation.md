# MCPSoftMaker: guia de instalação

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | **Português** | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> A interface e os documentos em inglês são a referência: as traduções foram escritas pelo Claude e não foram verificadas por falantes nativos.

O MCPSoftMaker é um programa com uma janela e um servidor MCP para o Claude. Depois de instalado, o Claude Code pode criar e alterar os seus designs com as ferramentas dele. Um só programa instala tudo: não são precisos nem o .NET nem direitos de administrador.

**Versão de demonstração.** Estes instaladores contêm a versão de demonstração do MCPSoftMaker: todas as funções, durante 10 minutos. Depois espera 10 minutos antes de a iniciar de novo. Os 10 minutos continuam a contar com a janela fechada, e o servidor MCP partilha-os. Os seus projetos ficam guardados, e os programas que cria não têm limite de tempo.

## 1. Transferir o instalador

| Sistema | Instalador |
| --- | --- |
| Windows 10 ou 11, 64 bits | [WINDOWS/MCPSoftMakerDemoSetup.exe](../../Installation/WINDOWS/MCPSoftMakerDemoSetup.exe) |
| Linux com um ambiente gráfico, 64 bits (x64) | [LINUX/MCPSoftMakerDemoSetup](../../Installation/LINUX/MCPSoftMakerDemoSetup) |
| macOS, chip da Apple (M1 ou posterior) | [MACOS/MCPSoftMakerDemoSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerDemoSetup-AppleSilicon) |
| macOS, processador Intel | [MACOS/MCPSoftMakerDemoSetup-Intel](../../Installation/MACOS/MCPSoftMakerDemoSetup-Intel) |

Na página do ficheiro, clique em **Download raw file**.

Para verificar o ficheiro, compare o seu SHA-256 com o de [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Iniciar o instalador

### Windows

Faça duplo clique em `MCPSoftMakerDemoSetup.exe`. O instalador não está assinado: se o Windows mostrar um aviso azul, clique em **Mais informações** e depois em **Executar mesmo assim**.

### Linux

Num terminal, na pasta da transferência:

```
chmod +x MCPSoftMakerDemoSetup
./MCPSoftMakerDemoSetup
```

Se a janela não abrir no Debian ou no Ubuntu, instale as suas bibliotecas:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

Num terminal, na pasta da transferência. O segundo comando é necessário porque a Apple não verificou o instalador. Num Mac com Intel, substitua `AppleSilicon` por `Intel`.

```
chmod +x MCPSoftMakerDemoSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerDemoSetup-AppleSilicon
./MCPSoftMakerDemoSetup-AppleSilicon
```

## 3. Seguir os passos

1. Escolha o seu idioma no canto superior direito.
2. Clique em **Instalar**.
3. Leia o aviso legal, aceite-o e clique em **Seguinte**.
4. Deixe **Claude Code** marcado para adicionar o servidor MCP. Também pode adicionar o **Claude Desktop**, o **Visual Studio Code** e o **Visual Studio**.
5. Desmarque os programas que não tem: sem o Claude Code, por exemplo, o instalador indica um erro no fim, mas o MCPSoftMaker fica instalado.
6. Clique em **Instalar** em baixo e depois em **Fechar**.

## 4. Usá-lo a partir do Claude

1. Reinicie o Claude Code, ou o outro programa que escolheu.
2. Num terminal, `claude mcp list` tem de mostrar `softmaker`.
3. Peça ao Claude: «abre o MCPSoftMaker».

Para adicionar mais tarde o servidor MCP ao Claude Code, sem o instalador:

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Atualizar, reparar ou desinstalar

Para atualizar, feche o MCPSoftMaker e as sessões do Claude Code que o usam, transfira o novo instalador e clique em **Reparar**. O mesmo botão repara uma instalação danificada.

Para remover o MCPSoftMaker, inicie o instalador e clique em **Desinstalar**. Também remove o servidor MCP do Claude e dos editores.

Os seus projetos e a lista deles são conservados em todos os casos.

O instalador do Windows foi aberto e o seu conteúdo verificado. Os instaladores do Linux e do macOS ainda não foram experimentados num computador real.
