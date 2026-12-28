# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | [Español](../es/README.md) | [Português](../pt/README.md) | **中文** | [日本語](../ja/README.md) | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> 以英文界面和英文文档为准：译文由 Claude 撰写，未经母语人士审核。

MCPSoftMaker 是一个图形化程序，也是 Claude Code 的 MCP 服务器。您用可视化屏幕绘制程序，Claude Code 则在您磁盘上的真实项目中编写源代码。它可在 Windows、Linux 和 macOS 上运行。

![在 MCPSoftMaker 中绘制的商店：设计、工具板和属性](design.png)

| 文档 | 内容 |
| --- | --- |
| [安装指南](Installation.md) ([PDF](Installation.pdf)) | 如何下载并安装程序，以及将其连接到 Claude |
| [用户指南](UserGuide.md) ([PDF](UserGuide.pdf)) | 如何安装和使用本程序，逐步说明 |
| [参考指南](Guide.md) ([PDF](Guide.pdf)) | 每个页面、选项、格式和限制 |
| [示例](../../Examples/README.md) | 77 个可导入的项目（英文） |
| [所有语言](../README.md) | 十一种语言的文档 |

**演示版。** 这些安装程序包含 MCPSoftMaker 的演示版：所有功能，可用 10 分钟。之后需等待 10 分钟才能再次启动。关闭窗口后 10 分钟继续计时，MCP 服务器也共用这段时间。您的项目会被保存，您制作的程序没有时间限制。

## 几分钟内创建程序，有没有 Claude Code 都可以

写出程序管理的内容，边写边看它的屏幕，试用它们，然后单击 RUN。对于 C# 框架和 Python（Tkinter, Flask, Bottle, FastAPI），MCPSoftMaker 自行编写源代码；其余部分或更进一步的工作可由 Claude Code 或您完成。

- **QUICK CREATION**：每个要管理的内容写一行，例如 `Customers: Name, Email`。表、表之间的链接、屏幕或路由以及功能会立即创建。
- **预览**：右下角的 VIEW SCREEN、VIEW PAGE 或 VIEW PROCESS 在代码存在之前用示例行运行设计。
- **WRITE THE PROGRAM**：设计变成真正的 C# 或 Python 代码，无需任何 AI。您自己的代码永远不会被更改。
- **另一种语言**：在 RUN 中，同一个设计也能用同类程序的其他语言启动，例如 C# 窗口可用 Python。
- **PACKAGE**：为 Windows、Linux 和 macOS 制作安装程序，可按需签名，页面与 MCPSoftMaker 的相同。
- **第一个屏幕**：选择首先打开的屏幕，RUN 时也是如此。VIEW 从该屏幕开始重新绘制项目树。
- **DEFINITION**：双击或右键单击对象，可查看它是什么、它的链接、全部属性和操作。
- **多个数据库**：表之间的链接、加快读取的索引，以及绘制所有数据库的查看器 VIEWER。
- **现成屏幕**：十二个领域的 127 套屏幕，包括金融、系统、网络、操作系统和通信。指针会显示每一套的图片。十二个领域中，每个领域至少有十套。
- **科学和消息**：用于数学、物理、生物和通信的插件、步骤和现成屏幕，公式会真正计算。
- **四个主题**：浅色、深色、浅蓝和深蓝，使用右上角的小图案选择。
- **设备与地图**：通过 USB、串口或 MQTT 读取传感器或控制电路板，可先用模拟设备开始；在地图上显示 GPS 点并测量距离。
- **DELETE**：确认后，删除项目、其文件夹及其 GitHub 仓库。

![VIEW SCREEN](../images/preview.png)

![VIEW SCREEN](../images/devices-preview.png)

*预览中的示例 SensorStation，使用模拟设备。地图：© OpenStreetMap contributors。*

## 图片导览

**1. 从示例开始，或从新项目开始。** 其中 30 个示例是带测试的完整程序，47 个是可供修改并交由其编写的设计。

![EXAMPLES 页面](../images/examples.png)

**2. 绘制屏幕并说明会发生什么。** 函数是一串步骤；条件有两条路径。

![FUNCTIONS 页面](../images/functions.png)

**3. 让 Claude Code 编写程序。** 它读取设计、编写代码、进行构建和测试。

![CODE AGENT 页面](../images/claude-code.png)

**4. 运行、测试并定稿。** 从项目的第一分钟起，随时都可以。

![RUN 页面](../images/run.png)

**5. 交给其他人。** PACKAGE 制作安装程序，可按需签名。

![PACKAGE](../images/package.png)

**6. 使用完成的程序。** 单击即可启动，网页程序会显示其输出。

![APPLICATIONS 页面](../images/applications.png)

**7. 管理所有项目。** 复制、重命名、导出为一个文件、导入和移除。

![PROJECTS 页面](../images/projects.png)

## 功能

- **新建项目**：使用 C#、Python、TypeScript、JavaScript、Java、Rust 或 C++ 的桌面应用、Web 服务器、Web API 或移动应用。每个框架都会显示其许可证，付费组件会被标记。测试、GitHub Actions、Dockerfile、许可证和 README 为可选项或已包含在内。
- **导入程序**：引入在 MCPSoftMaker 之外编写的程序。它会识别语言和框架，检查 MCPSoftMaker 是否能够构建它，显示一个验证窗口，并在你确认后将其复制到新项目中，创建一个 Git 仓库，并可推送到 GitHub。构建输出、缓存以及可能包含机密的文件会被排除在外。它的屏幕、链接、函数、数据和模型会从代码中读取，并绘制在 MCPSoftMaker 中。
- **有无 Claude Code 皆可**：设计、生成脚手架、在你自己的编辑器中编辑、运行、导出和导入全部无需 Claude Code 即可工作。只有在从 CODE AGENT 页面让 MCPSoftMaker 为你编写程序时才需要它。
- **本地优先**：项目位于带有 Git 仓库的本地文件夹中。可以连接并同步已有的 GitHub 仓库。
- **编辑器**：查找 Visual Studio Code、Cursor、Visual Studio 和 Rider，并在 Visual Studio Code 和 Cursor 中安装该语言的扩展。
- **工作区**：每个项目一个工作区，按组排列。树形图显示整个项目。工作区可以锁定。
- **EASY、SIMPLE 和 EXPERT**：右上角的三个按钮用于选择视图。EASY 适合从未做过程序的人：每个页面都会自我说明，**EASY ASSISTANCE** 与您一起创建，每次一个问题，附有示例，有 AI 时还可得到 AI 的帮助。SIMPLE 是首次启动时的视图，只显示小程序所需的内容。EXPERT 显示所有页面和选项。
- **DESIGN**：把插件（控件或端点）拖到屏幕上，移动并调整大小，然后从橙色圆点拖到另一个插件以建立链接。
- **LINKS**：窗口、MDI 子窗口、工作区、对话框、页面或资源及其相互链接的地图。
- **FUNCTIONS**：彼此相连并与项目对象相连的步骤。
- **属性和操作**：屏幕、插件、链接、函数、步骤和数据都有自己的属性，可在 Claude Code 编写代码之前设置。ACTIONS 菜单可立即完成常见工作：复制、对齐、反转链接、插入步骤、整理。
- **DATA**：SQLite、PostgreSQL、SQL Server、MySQL、JSON、CSV 或 XML，带有表。SQLite 和文件存储可以在项目文件夹中创建。编辑器可以建立表、显示和修改文件中的行，并运行 SQL 命令。
- **MODELS**：一个向导（Scenario、Data、Train、Evaluate、Use），在您的电脑上训练小模型：文本生成、文本分类、问答、数字预测或文本分组。它还可以使用 Ollama 的模型以及微软和其他公司的 24 个微型模型，重新训练模型，并把多个模型合并为一个。
- **AGENTS**：供您的程序使用的简单或递归 AI 代理，使用 Claude 或 Ollama。
- **CLAUDE TOOLS**：供 Claude Code 使用的技能、子代理、钩子和 MCP 服务器。
- **CODE AGENT**：把设计和您的请求发送给 Claude Code。
- **选择智能体**：随时可以在左侧列表中选择由谁编写代码：Claude Code、Codex (ChatGPT)、Mistral Vibe、GitHub Copilot、Gemini CLI、Cursor 以及另外 16 个，您自己的命令，或 ChatGPT、Le Chat 等网页。
- **COLORS**（颜色）：现成的主题，或由您自选背景、文字和按钮的颜色，可用于一个插件、一个屏幕或整个程序，适用于窗口和网页。
- **RUN**：随时启动和测试程序，安装 Python 和 Node.js 项目的软件包，并在浏览器中打开网页程序。失败后，单击一下即可准备请 Claude Code 修正的请求。
- **APPLICATIONS**：已定稿的程序及其版本和说明，可以启动、停止、更新或移除。
- **PROJECTS**：复制、重命名、导出、导入或移除数据库中的项目。导出的项目是一个 `.softmaker` 文件，可包含或不包含源代码。机密信息和 Git 忽略的文件不会放入其中。
- **十一种语言**：界面默认为英文。右上角的列表可将其切换为法语、德语、意大利语、西班牙语、葡萄牙语、中文、日语、阿拉伯语、俄语或印地语，每个页面的布局保持不变。
- **EXAMPLES**：覆盖所有框架的 77 个项目，位于 [Examples](../../Examples/README.md) 文件夹中。

### 桌面应用

| 语言 | 框架 |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

WPF 和 Windows Forms 程序只能在 Windows 上启动，但 Linux 和 macOS 仍可以构建它们。.NET MAUI 项目还需要一项安装，要求管理员权限：`dotnet workload install maui-windows`。

### 网站和 Web API

| 语言 | 网站 | Web API |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django、使用 Jinja2 的 Flask、使用 Jinja2 的 FastAPI、Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React（TSX 或 JSX）、Vue（Vite）、使用 EJS 的 Express | Express, Fastify |
| Java | 使用 Thymeleaf 的 Spring Boot | Spring Boot REST, Javalin |
| Rust | Axum 与 Askama | Axum |
| C++ | 使用 CSP 页面的 Drogon（CMake） | Crow (CMake) |

- **Django** 自带管理站点和 SQLite。在真实服务器上，请设置 `DJANGO_SECRET_KEY`、`DJANGO_ALLOWED_HOSTS`，使用 HTTPS 时还要设置 `DJANGO_TRUSTED_ORIGINS`。
- **React** 使用 Vite。页面在浏览器中运行：其数据来自 Web API。Dockerfile 用 nginx 提供这些页面。

### 移动应用

| 框架 | 语言 | 运行于 |
| --- | --- | --- |
| Avalonia | C# | Android、iPhone 和电脑 |
| .NET MAUI | C# | Android 和 iPhone |
| Blazor PWA | C# | 任何手机的浏览器，无需应用商店 |
| Kivy | Python | Android 和 iPhone |
| Expo | TypeScript | Android 和 iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android、iPhone 和电脑 |

每个项目的 README 都给出了手机所用的命令。Android 需要 Android SDK 和 Java；iPhone 需要装有 Xcode 的 Mac。

### 按领域划分的插件和现成屏幕

DESIGN 和 FUNCTIONS 的工具板提供用于科学、行政、金融、视频和音频、游戏、电子邮件以及移动设备的插件和步骤。**ADD READY-MADE SCREENS** 会绘制整个领域的屏幕、链接和函数。它们只是设计：代码随后由 Claude Code 编写。

![DESIGN: Physics](../images/science.png)

![DESIGN: 颜色](../images/colors.png)

### 添加到项目中的 C# 代码

这些代码既不需要 MCPSoftMaker，也不需要 Windows。用其他语言编写的程序通过 REST 服务器调用它。

| 项目 | 内容 |
| --- | --- |
| `<Name>.Models` | 训练好的模型和 Ollama 客户端，不需要任何软件包 |
| `<Name>.Agents` | AI 代理及其限制（轮次、层级、代理、令牌、分钟）和审批 |
| `<Name>.Api` | 供模型和代理使用的 REST 服务器 |
| `<Name>.Security` | 自制的安全库：各种密码、TCP 以及后量子 ML-KEM，不依赖任何包 |

Claude 代理使用 Claude API，其费用与 Claude Code 分开计算：

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

其默认模型 Claude Opus 5.6 需要 30 天的数据保留。如果 Claude 拒绝某个请求，可能由备用模型回答。

### 安全、加密与通信

可以为项目加入一个自制的安全库，**不依赖外部包**，为 C# 和 Rust 编写。它会以 `<Name>.Security` 复制到项目中（Rust 中为 `security` 模块），并且 DESIGN 和 FUNCTIONS 调色板会获得安全步骤（加密、解密、哈希、签名、验证签名、交换密钥、由密码派生密钥，以及 TCP 服务器、连接、发送和接收）。

| 部分 | 内容 |
| --- | --- |
| 密码 | AES-256-GCM 和 ChaCha20-Poly1305（带认证）、PBKDF2 口令、SHA-2、HMAC；在 C# 中还有 RSA-OAEP、ECDH 和 ECDSA |
| 后量子 | ML-KEM-768（FIPS 203），在自制的 Keccak 上从零编写，并用一个信封将它与快速密码结合。C# 和 Rust 的构建逐字节一致 |
| 通信 | 同时在 IPv4 和 IPv6 上的 TCP 客户端与服务器，带可选的安全模式：C# 中用 TLS，Rust 中用以 ML-KEM 为密钥的通道 |

C# 中常见的密码使用平台内置的、经过验证的密码学；后量子 ML-KEM 和哈希是自制的，使程序不依赖任何外部之物。自制的密码学是为本产品提供的；在高风险使用之前请先审计它。

C# 项目在最终化时还可以被**混淆和保护**：

- **混淆**会隐藏程序的明文字符串。工作在一份副本上完成，因此你自己的源代码绝不会被改动，而字符串无法变成调用的地方（常量、特性、`case` 标签、插值字符串、逐字字符串和原始字符串）则保持不变。
- **防篡改**会构建一个加固的 Release 版本（无符号、无调试器支持），使完成的程序拒绝在调试器下运行，并用它自己的哈希封印它，从而使文件此后的更改被察觉。托管程序无法保守真正的秘密：因此这些只能阻止随意的篡改和普通的调试，而不能阻止有耐心的逆向工程师。

在创建项目时选择这些选项，或之后用 `add_security` 工具添加它们。

### 电子邮件

FUNCTIONS 工具板有一个 **Email** 组，让程序能够以客户端、服务器或两者的方式处理电子邮件：打开邮箱并通过 SMTP 发送，通过 IMAP 或 POP3 获取和读取，编写带附件的邮件，运行一个在 IPv4 和 IPv6 上通过 SMTP 接收的服务器，并通过解析和按规则过滤来处理收到的邮件。Claude Code 会用项目的邮件库来编写它们，例如用于 C# 的 MailKit；设计只记录意图和名称，绝不记录账户或密码。

## 开始

从 [Installation](../../Installation) 文件夹下载适合您系统的安装程序，然后按照[安装指南](Installation.md)操作。源代码位于私有仓库中。

## 从 Claude Code 中使用

Claude 可以打开界面、导入示例、创建、复制和导出项目，添加屏幕、控件、链接、数据源、函数、现成屏幕、模型、代理、REST 服务器和 Claude Code 工具，读取设计，并处理用 **LEAVE FOR THE AGENT** 保存的请求。打开的界面会在两秒内显示其更改。

## Claude Code 可以做什么

**GENERATE** 在项目文件夹中运行 Claude Code，使用您的账户及其使用限额。它可以编辑文件，并运行该语言的构建、测试和软件包命令。其他命令会被拒绝。发布代码前请先检查。

## 限制

- GitHub Actions 会在 Windows、Linux（Ubuntu）和 macOS 上构建、安装并测试 MCPSoftMaker。在 macOS 上，除了检查各语言下布局是否一致的那个测试（它取决于系统的文本测量）之外，其余所有测试都会运行。在 Linux 和 macOS 上，还没有人实际操作过它的窗口。FreeBSD 等其他 Unix 系统需要有对应的 .NET 11 版本，尚未试过。
- 在 Linux 和 macOS 上，**STOP** 会立即结束已定稿的窗口程序，不会询问是否保存。
- RUN 和 FINALIZE 已用 C#、Python 和 Rust 项目测试。Node.js 和 Java 的命令尚未从 RUN 中试过。手机应用无法定稿。
- MCPSoftMaker 自行编写的程序已用 C# 框架构建并试用。移动版本仅在计算机上试用过。
- Claude Code 从 47 个设计示例编写的程序尚未经过测试。
- 导入的项目包含可能由他人编写的代码：只有在您信任作者时才运行它。
- GitHub 仓库必须已经存在：MCPSoftMaker 不会创建它。
- 同步冲突绝不会被强制处理：同步会被取消，必须在编辑器中解决冲突。
- 导入程序时会从代码中读取设计。之后在代码中所做的更改不会显示在界面中。
- C#、Django、Flask、FastAPI、React、Express、Swing 和 Spring Boot 项目，以及 Tkinter、PySide6、Electron、Avalonia 移动版的桌面版本、PWA、Expo 和 Rust 项目都已构建或测试。Kivy 窗口和 Android Java 项目尚未运行过。
- Dockerfile 和 GitHub Actions 工作流尚未运行过。
- 尚未在手机上安装过任何应用。Android、iPhone 和移动版 MAUI 的代码可以编译，但尚未构建安装包。
- 用于电脑的 .NET MAUI 已在 Windows 上构建并启动，未在 Mac 上测试。
- 代理是用模拟的 Claude 和 Ollama 服务器测试的，未使用真实服务。
- 训练出的小模型会模仿您文本的风格：它不了解任何事实。多模态模型通过 Ollama 使用，而不是创建。
- REST 服务器只响应本机，并且没有登录功能。发布之前，请添加登录功能并使用 HTTPS。
- 服务器数据库在设计中描述；连接由 Claude Code 编写。
- MCPSoftMaker 编写的 Python 程序已在 Windows 上用 Python 3.13 试用。
- PACKAGE 的安装程序已在 Windows 上为三种系统制作。Windows 的安装程序已试用：安装和卸载。Linux 和 macOS 的尚未启动过，Rust 程序的尚未制作过，Apple 的签名尚未试用。

## 存储和安全

工作区存储在数据文件夹中的 `softmaker.db`（SQLite）：

| 系统 | 数据文件夹 |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux 和其他 Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

设置 `MCPSOFTMAKER_DB` 可使用其他文件。已定稿的 C# 和 Rust 程序位于其旁边的 `apps` 文件夹中。切勿在请求或数据源中写入密码：两者都未加密。设计也会写入项目中的 `.softmaker/DESIGN.md`，因此会被发送到项目的 GitHub 仓库。

## 结构

- `src/MCPSoftMaker.Core`：元数据、项目文件、软件包、运行、应用、模型、代理、Git、编辑器和 Claude Code。`Portable` 和 `Templates` 存放复制到项目中的代码。
- `src/MCPSoftMaker`：Avalonia 界面，以及使用 `--mcp` 的 MCP 服务器。
- `Examples`：每个示例一个文件夹，会复制到程序旁边。
- `Install`：适用于 Windows、Linux 和 macOS 的图形化向导安装程序。
- `Documents`：十一种语言的文档，每种译文一个文件夹。`python build.py` 生成它们的 PDF 文件。
- `tests/MCPSoftMaker.Tests`：核心、软件包、界面（模拟鼠标）、MCP 服务器、生成的代码和示例。`Screenshots.cs` 会重新绘制指南中的图片。

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

`GeneratedCodeTests` 和 `ExampleRunTests` 会构建并运行真实项目，需要几分钟。后者需要 Python 3，其中的 Rust 示例还需要 Rust。GitHub Actions 会在 Windows、Linux 和 macOS 上运行所有测试。如只运行快速测试，请添加 `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`。
