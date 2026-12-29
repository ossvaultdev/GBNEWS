# MCPSoftMaker: guia de instalação

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | **Português** | [中文](../zh/Installation.md) | [日本語](../ja/Installation.md) | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> A interface e os documentos em inglês são a referência: as traduções foram escritas pelo Claude e não foram verificadas por falantes nativos.

O MCPSoftMaker é um programa com uma janela e um servidor MCP para o Claude. Depois de instalado, o Claude Code pode criar e alterar os seus designs com as ferramentas dele. Um só programa instala tudo: não são precisos nem o .NET nem direitos de administrador.

**Demonstração e chave de licença.** Estes instaladores contêm a versão normal do MCPSoftMaker. Sem chave de licença é uma demonstração: todas as funções, durante 10 minutos. Depois espera 10 minutos antes de a iniciar de novo. Os 10 minutos continuam a contar com a janela fechada, e o servidor MCP partilha-os. Os seus projetos ficam guardados, e os programas que cria não têm limite de tempo. Com uma chave de licença, introduzida no arranque, não há limite de tempo. Se tem o programa anterior «MCPSoftMaker Demo», desinstale-o: os seus projetos ficam.

## 1. Transferir o instalador

| Sistema | Instalador |
| --- | --- |
| Windows 10 ou 11, 64 bits | [WINDOWS/MCPSoftMakerSetup.exe](../../Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| Linux com um ambiente gráfico, 64 bits (x64) | [LINUX/MCPSoftMakerSetup](../../Installation/LINUX/MCPSoftMakerSetup) |
| macOS, chip da Apple (M1 ou posterior) | [MACOS/MCPSoftMakerSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) |
| macOS, processador Intel | [MACOS/MCPSoftMakerSetup-Intel](../../Installation/MACOS/MCPSoftMakerSetup-Intel) |

Na página do ficheiro, clique em **Download raw file**.

Para verificar o ficheiro, compare o seu SHA-256 com o de [SHA256SUMS](../../Installation/SHA256SUMS).

## 2. Iniciar o instalador

### Windows

Faça duplo clique em `MCPSoftMakerSetup.exe`. O instalador não está assinado: se o Windows mostrar um aviso azul, clique em **Mais informações** e depois em **Executar mesmo assim**.

### Linux

Num terminal, na pasta da transferência:

```
chmod +x MCPSoftMakerSetup
./MCPSoftMakerSetup
```

Se a janela não abrir no Debian ou no Ubuntu, instale as suas bibliotecas:

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

Num terminal, na pasta da transferência. O segundo comando é necessário porque a Apple não verificou o instalador. Num Mac com Intel, substitua `AppleSilicon` por `Intel`.

```
chmod +x MCPSoftMakerSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerSetup-AppleSilicon
./MCPSoftMakerSetup-AppleSilicon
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
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. Atualizar, reparar ou desinstalar

Para atualizar, feche o MCPSoftMaker e as sessões do Claude Code que o usam, transfira o novo instalador e clique em **Reparar**. O mesmo botão repara uma instalação danificada.

Para remover o MCPSoftMaker, inicie o instalador e clique em **Desinstalar**. Também remove o servidor MCP do Claude e dos editores.

Os seus projetos e a lista deles são conservados em todos os casos.
