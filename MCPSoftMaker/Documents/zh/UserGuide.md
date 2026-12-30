# MCPSoftMaker：用户指南

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | [Deutsch](../de/UserGuide.md) | [Italiano](../it/UserGuide.md) | [Español](../es/UserGuide.md) | [Português](../pt/UserGuide.md) | **中文** | [日本語](../ja/UserGuide.md) | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> 以英文界面和英文文档为准：译文由 Claude 撰写，未经母语人士审核。

逐步说明如何安装 MCPSoftMaker，然后创建、运行、分享和使用您的程序。有关每个页面、选项和格式的说明，请阅读[参考指南](Guide.md)。

![项目的 DESIGN 页面](design.png)

*工作区：项目、设计树、工具板、绘制的屏幕和属性。*

## 1. 它能做什么

MCPSoftMaker 无需您自己编写代码即可制作程序。您用可视化屏幕绘制屏幕、链接和函数。随后 Claude Code 在您磁盘上的真实项目中编写源代码，您可以运行、测试、修改和发布它。

写出程序管理的内容，边写边看它的屏幕，试用它们，然后单击 RUN。对于 C# 框架，MCPSoftMaker 自行编写源代码；其余部分或更进一步的工作可由 Claude Code 或您完成。

| 您想要 | 请阅读 |
| --- | --- |
| 安装程序 | 第 2 章 |
| 在五分钟内看到一个程序运行 | 第 3 章 |
| 制作自己的程序 | 第 4 至 7 章 |
| 保存、复制或分享项目 | 第 8 章 |
| 每天使用您完成的程序 | 第 9 章 |
| 在与 Claude 的对话中工作 | 第 10 章 |
| 解决问题 | 第 12 章 |

## 2. 安装

### 2.1 您需要什么

| 工具 | 用途 | 在终端中检查 |
| --- | --- | --- |
| Windows 10 或 11、带图形桌面的 Linux，或 macOS | MCPSoftMaker |  |
| .NET 11 SDK，https://dotnet.microsoft.com | C# 项目 | `dotnet --version` |
| Git，https://git-scm.com | 每个项目的历史记录 | `git --version` |
| 已登录的 Claude Code 或其 Visual Studio Code 扩展 | 编写程序。完整示例不需要它 | `claude --version` |

每种语言都需要自己的工具。只安装您要用的：

| 语言 | 安装 |
| --- | --- |
| C# | 无需其他安装。在电脑上使用 .NET MAUI 时，请以管理员身份运行一次：`dotnet workload install maui-windows` |
| Python | Python 3，来自 https://www.python.org |
| TypeScript 或 JavaScript | Node.js，来自 https://nodejs.org |
| Java | Java JDK 和 Maven，https://maven.apache.org |
| Rust | 从 https://rustup.rs 安装 Rust。在 Windows 上，其安装程序还会提供 Visual Studio 的 C++ 工具：请接受 |
| Android application | Android Studio，其中包含 Java 和 Android SDK |
| Local language models | Ollama，https://ollama.com |

**您不必自己安装它们。** 当您在 **NEW PROJECT** 或 **RUN** 的列表中选择缺少的语言时，会出现一个窗口，显示缺少什么、由谁发布、大约需要下载多少以及确切的命令。单击 **INSTALL NOW** 进行安装，或单击 **NOT NOW** 不安装并继续：**CREATE PROJECT** 和 **RUN** 照常工作，**RUN** 会再次提议。

![INSTALL NOW](../images/language-setup.png)

*在开始之前，窗口会显示将要安装的内容。*

MCPSoftMaker 在 Windows 上使用 winget，在 Mac 上使用 Homebrew，在 Linux 上使用系统的软件包管理器；您的系统可能会请求您的同意或密码。如果缺少该工具，**WEBSITE** 会打开发布者的页面。Microsoft 的 C++ 工具很大：约 2.5 GB。此窗口不安装 Android Studio。

告诉 Git 您是谁，每台电脑只需一次：

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 获取程序

从 [Installation](../../Installation) 文件夹下载适合您系统的安装程序，然后按照[安装指南](Installation.md)操作。源代码位于私有仓库中。

**演示与许可证密钥。** 这些安装程序包含 MCPSoftMaker 的正常版本。没有许可证密钥时，它是演示版：所有功能，可用 10 分钟。之后需等待 10 分钟才能再次启动。关闭窗口后 10 分钟继续计时，MCP 服务器也共用这段时间。您的项目会被保存，您制作的程序没有时间限制。在启动时输入许可证密钥后，就没有时间限制。如果您装有旧程序“MCPSoftMaker Demo”，请将其卸载：您的项目会保留。

### 2.3 安装并创建图标

安装 MCPSoftMaker 后，通过图标启动它：

| 系统 | 图标 | 程序文件夹 |
| --- | --- | --- |
| Windows | 在桌面上 | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux 和其他 Unix | 在应用程序菜单中。在终端中：`~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | 在个人文件夹的“应用程序”文件夹中 | `~/Applications/MCPSoftMaker.app` |

### 2.4 选择语言

打开窗口右上角的列表：英语、法语、德语、意大利语、西班牙语、葡萄牙语、中文、日语、阿拉伯语、俄语或印地语。整个界面立即切换，您的选择会保留到下次使用。

您编写的内容、示例和设计保持不变。文档中的界面词语为英文，与图片一致；每份译文[参考指南](Guide.md)的附录 E 给出对应语言的词语。

语言列表旁边带小图案（太阳、月亮、云或星星）的按钮可打开窗口的四个主题：**Light mode**（浅色）、**Dark mode**（深色）、**Light blue**（浅蓝）和 **Dark blue**（深蓝）。此选择也会保留。

![DESIGN](../images/design-sky.png)

*Light blue 主题。*

![DESIGN](../images/design-night.png)

*Dark blue 主题。*

### 2.5 连接到 Claude Code

这是可选的：它让您能在对话中创建和修改设计（第 10 章）。

勾选 **Claude Code** 时，安装程序会完成此操作。要自己操作：

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

重新启动 Claude Code，然后说：“打开 MCPSoftMaker”。

### 2.6 更新

关闭 MCPSoftMaker 和正在使用它的 Claude Code 会话，然后安装新版本。

您的项目会保留。旧版本的数据库会在首次启动时自动更新。

### 2.7 卸载

1. 启动安装程序并点击 **卸载**：它会删除程序、图标和 MCP 服务器。
2. 如果还要删除项目列表、项目的设计和已定稿的程序，请删除数据文件夹：Windows 上为 `%LOCALAPPDATA%\MCPSoftMaker`，Linux 上为 `~/.local/share/MCPSoftMaker`，macOS 上为 `~/Library/Application Support/MCPSoftMaker`。您的项目文件夹在别处，会保留。

## 3. 第一步：五分钟内运行一个示例

![EXAMPLES 页面](../images/examples.png)

*示例，以及每个示例的用法和内容。*

1. 单击左侧的 **EXAMPLES**。
2. 在第一个列表中选择 **Working programs**，然后选择 **ContactsApi**。右侧会说明该示例。
3. 保留名称或输入您自己的名称，选择本地文件夹（**local folder**），然后单击 **IMPORT THIS EXAMPLE**。项目会在其中获得自己的文件夹。
4. 项目的工作区会打开。单击黑色栏中的 **RUN**，然后单击 **RUN** 按钮。
5. 第一次构建时间稍长。服务器就绪后会出现 **OPEN IN BROWSER**：单击它。
6. 完成后单击 **STOP**。

共有 77 个示例：

- **WORKING PROGRAM**（30 个）：包含代码及其测试。不需要 Claude 账户。
- **DESIGN**（47 个）：屏幕、链接、函数和数据都已绘制，项目从一个空白的首屏开始。按您的意愿修改设计，然后让 Claude Code 编写程序（第 6 章）。

**DESIGN** 示例是一个结构，而不是完成的程序。导入后，打开 **CODE AGENT**，单击 **WHOLE DESIGN**，再单击 **GENERATE**，即可得到完成的程序。MCPSoftMaker 会提醒您。

![浏览器中的两个示例](../images/example-sites.png)

*两个完整示例：PollSite（C#、Blazor）和 QuizSite（Python、FastAPI）。*

适合入门的示例：

| 示例 | 您将学到 |
| --- | --- |
| Calculator, TaskList, TextEditor | 小型桌面程序的组织方式 |
| NotesSite, Guestbook | 保存数据的网站 |
| ContactsApi, WeatherStationApi | Web API 及其测试 |
| InventoryAdmin | 带管理页面的网站。请先创建您的账户：参见其说明 |
| PointOfSale | 完整的设计，其中的条件有两条路径 |
| DocumentAssistant, ResearchTeam | 程序中的 AI 代理 |

[示例列表](../../Examples/README.md)介绍了所有示例（英文）。

## 4. 创建自己的项目

![NEW PROJECT 页面](../images/new-project.png)

*NEW PROJECT：名称、位置、技术和选项。*

1. 单击 **NEW PROJECT**。
2. 输入名称（**name**）：2 至 50 个字母、数字、"-" 或 "_"，以字母开头。
3. 用一两句话写出说明（**description**）。Claude Code 会读取它：请说明谁使用该程序以及用途。
4. 选择本地文件夹（**local folder**）。MCPSoftMaker 会拒绝已有内容的项目文件夹，因此您的任何内容都不会被覆盖。
5. GitHub 仓库（**GitHub repository**）是可选的。它必须已经存在，最好是空的。
6. 选择语言（**language**）、项目类型（**type of project**）和框架（**framework**）。
7. 勾选您需要的选项，然后单击 **CREATE PROJECT**。

项目是一个已经可以启动的小程序。您可以立即检查：单击 **RUN**。

### EASY、SIMPLE 或 EXPERT

![SIMPLE 视图](../images/new-project-simple.png)

*SIMPLE 视图中的 NEW PROJECT。*

窗口右上角的三个按钮用于选择视图：

- **EASY**（轻松）：适合从未做过程序的人。NEW PROJECT 只询问名称、程序管理什么以及类型。之后每个页面都用简单的话说明自己的用途，并提供 **EASY ASSISTANCE** 按钮。
- **SIMPLE**：首次启动时的视图。只要求填写名称、说明、文件夹、语言、类型和存储，并有五个页面：DESIGN、LINKS、DATA、CODE AGENT 和 RUN。其余由 MCPSoftMaker 选择。
- **EXPERT**：所有选项和所有页面。本指南介绍的是此视图。

您可以随时切换：不会丢失任何内容，您的选择也会保留到下次。将指针在框架或组件上停留两秒，即可阅读它的用途。GitHub 选项起初未勾选：项目在 GitHub 上时再勾选。

### EASY ASSISTANCE

**EASY ASSISTANCE**（轻松助手）按钮会打开一个助手，在当前页面中与您一起创建，每次只问一个问题。九个页面都有它：DESIGN、LINKS、FUNCTIONS、DATA、MODELS、AGENTS、CLAUDE TOOLS、CODE AGENT 和 RUN。该按钮只在 EASY 视图中显示。

![EASY](../images/easy.png)

*EASY 视图：页面会自我说明。*

1. 单击 **EASY ASSISTANCE**，选择您想做的事。暂时不能选择的项目会说明还缺少什么。
2. 回答问题，或单击一个示例并加以修改，然后单击 **NEXT**。**BACK** 返回上一个问题。
3. 阅读摘要，然后单击右下角的按钮。在此次单击之前，项目不会有任何改变。
4. 单击 **GO TO THE NEXT PAGE** 继续到下一页，或单击 **MAKE SOMETHING ELSE HERE** 在此页继续创建。

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE：一个问题、它的示例和 AI 的帮助。*

右侧的 **Ask an AI for help** 会回答您关于此页面的问题。助手使用在这台电脑上找到的 AI：您的代码代理，或 Ollama 的模型。AI 会收到页面和程序的说明、您的屏幕和表的名称以及您的回答，它不会更改任何内容。**PUT IT IN THE FIELD**（放入输入框）把它的建议放入您的回答。如果这台电脑上没有 AI，问题会被复制，供您粘贴到浏览器中的 AI。没有任何 AI 时，助手同样可以使用。

### 快速创建

在 **What does the program manage?** 中，每行写一项，然后写它的字段，或从列表中选择示例。屏幕会立即显示在右侧：

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker 根据名称推断类型和链接：*Date* 是日期，*Orders* 中的 *Customer* 指向 *Customers*。名称后可以跟类型，例如 `Grade real`。它会创建表、菜单、每个表的列表和表单，以及搜索、保存和删除的功能；对于 Web API，则创建路由。在已有的项目中，请使用 **DESIGN** 中的 **QUICK CREATION**。

### 选择哪种类型和框架？

| 您想要 | 选择 |
| --- | --- |
| 适用于 Windows、Linux 和 Mac 的程序 | GUI application, C#, Avalonia |
| Windows 程序 | GUI application, C#, WPF or Windows Forms |
| 只有一个小文件的快速程序 | 用 Rust 编写的图形应用、Web 服务器或 Web API |
| 简单的 Python 程序 | GUI application, Python, Tkinter |
| 很少使用 JavaScript 的网站 | Web server, C# Razor Pages, or Python Django |
| 无需重新加载即可变化的页面 | Web server, Blazor or React |
| 供其他程序使用的服务 | Web API, ASP.NET Core Minimal API or FastAPI |
| 适用于任何手机的应用，无需应用商店 | Mobile application, C#, Blazor WebAssembly |
| 适用于 Android 和 iPhone 的应用 | Mobile application, Avalonia, .NET MAUI or Expo |

### 选项

| 选项 | 何时勾选 |
| --- | --- |
| Automated tests<br>自动化测试 | 尽可能总是勾选：RUN 和 FINALIZE 用它们检查程序 |
| Build on GitHub at each push<br>每次推送时在 GitHub 上构建 | 项目位于 GitHub 上 |
| Dockerfile | 您将在容器中发布 Web 服务器 |
| REST API server in C#<br>C# 编写的 REST API 服务器 | 其他程序或手机需要使用您的模型或代理 |
| Ready-made screens<br>现成屏幕 | 某个领域适合您：科学、行政、金融、视频和音频、游戏 |
| AI agents, Claude Code tools<br>AI 代理、Claude Code 工具 | 您已经知道想要哪些。两者都可以以后添加 |
| Security library<br>安全库 | 你的程序需要加密数据、通过 TCP 通信，或使用后量子密码学 |
| Obfuscate, Anti-tamper (C#)<br>混淆、防篡改（C#） | 完成的 C# 程序应隐藏其字符串并拒绝在调试器下运行 |

## 5. 绘制程序

工作时一切都会自动保存：没有保存按钮。

### 5.1 屏幕和插件：DESIGN

1. 在 **PROJECT** 树中选择一个屏幕。
2. 把插件（例如按钮或表格）从 **PALETTE** 拖到屏幕上。双击也可以添加。工具板上方的列表用于选择领域。
3. 用鼠标或方向键移动它。拖动右下角的方块可调整大小。**Delete** 可将其移除。
4. 在右侧给它一个清楚的名称（**name**）（用 `SaveButton`，不要用 `Button7`），并用一句话写出它的作用（**what it does**）。Claude Code 会按照这句话来编写。
5. **ADD READY-MADE SCREENS** 会绘制整个领域的屏幕，之后您可以修改。十二个领域中，每个领域至少有十套。

### 5.2 从一个屏幕到另一个屏幕：LINKS

![LINKS 页面](../images/links.png)

*LINKS：第一个屏幕打开另外三个屏幕。*

1. 从工具板拖出一种屏幕即可添加屏幕。
2. 把一个屏幕的橙色圆点拖到另一个屏幕上：链接就创建好了。
3. 单击链接为其命名，并选择打开它的按钮。

### 5.3 会发生什么：FUNCTIONS

![FUNCTIONS 页面](../images/functions.png)

*FUNCTIONS：先是事件，然后是步骤。条件有两条路径，“yes”和“no”。*

1. 单击 **NEW FUNCTION** 并命名，例如 `SaveCustomer`。
2. 从工具板拖出步骤，并从橙色圆点连接到下一个步骤。
3. 对每个步骤，在右侧选择它使用的对象，并写出详细内容。
4. 在 **Condition** 之后，把链接命名为 `yes` 和 `no`。
5. 没有合适的步骤时，使用 **Instruction** 并用您自己的话描述。

绘图上方的列表包含项目的所有函数，**DELETE FUNCTION** 会删除所选函数。DESIGN 和 LINKS 也有同样的列表，分别用于屏幕和链接。

### 5.4 数据：DATA

![DATA 页面](../images/data.png)

*DATA：SQLite 数据库及其表。*

把一种存储拖到区域中，然后每行描述一个表：

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

类型有 integer（整数）、real（小数）、text（文本）、boolean（真或假）和 date（日期）。**CREATE THE FILE** 会生成 SQLite 数据库，或 JSON、CSV、XML 文件。它绝不会替换已有文件。

表的编辑器位于页面中央：

| 按钮 | 作用 |
| --- | --- |
| STRUCTURE | 表及其字段。 |
| CONTENT | 文件中的行：读取、添加、修改、删除。 |
| SQL | 创建这些表的命令，以及您自己的命令。 |
| READ THE FILE | 把文件中的表带入设计。 |
| UPDATE THE FILE | 使数据库与设计一致。保留其中的行，并事先制作副本。 |
| WIDE VIEW | 隐藏或显示编辑器旁边的面板。 |

![行编辑器](../images/data-content.png)

*CONTENT：直接修改表中的行。*

在表的文本中，字段类型之后可以使用这些词：`key`（键）、`required`（必填）、`unique`（唯一）、`default` 加一个值，以及 `references` 加另一个表及其字段：

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

切勿在此处或请求中写入密码：这些文本未加密，而且设计会随项目发送到 GitHub。

一个项目可以有多个数据库：单击 **NEW DATABASE**。字段可以指向另一个数据库的表，以 `index` 开头的行可加快按这些字段的搜索：

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

同一文件内的链接由数据库自身保证。两个数据库之间的链接由程序检查。**VIEWER** 绘制所有数据库及其表、索引和链接。**CREATE ITS SCREENS** 为尚无屏幕的表创建列表、表单和功能。

![VIEWER](../images/viewer.png)

*VIEWER：各数据库的表以及它们之间的链接。*

### 5.5 模型或代理

- **MODELS**：一个向导（Scenario、Data、Train、Evaluate、Use），在您的电脑上训练小模型：文本生成、文本分类、问答、数字预测或文本分组。它还可以使用 Ollama 的模型以及微软和其他公司的 24 个微型模型，重新训练模型，并把多个模型合并为一个。
- **Micro models**：列表提供微软、谷歌、Meta、IBM 等公司的 24 个小模型，普通电脑即可用 Ollama 运行。**OPEN ITS PAGE** 和 **OPEN IT IN OLLAMA** 会打开它们的链接。给它一个角色和几个示例，它就成为专家。
- **TRAIN AGAIN OR CHANGE**：模型学习新数据，并保留已经学会的内容。结果会用相同的数据比较两个版本。
- **CARD**：每个模型都有标签、版本、测得的质量和使用说明。
- **PLUG IT IN A SCREEN** 和 **TOOL OF THE AGENTS**：模型成为带有自己屏幕的插件，或成为程序中代理可以调用的工具。
- **Combined model**：把模型放入绘图区并连接它们的方框。一个模型的回答传给下一个，链接上的词决定走哪条路，**VOTE** 保留出现最多的回答。结果是一个模型。
- **AGENTS** 用于添加 AI 代理。在 **Start from** 中选择 **Assistant** 或 **Researcher**，修改其指令和限制，然后添加。

![MODELS](../images/combine.png)

*MODELS：多个模型合并为一个。*

Claude 代理按每次使用计费，密钥放在变量 `ANTHROPIC_API_KEY` 中。Ollama 代理在您的电脑上运行，不产生任何费用。

### 5.6 属性和操作

属性在 Claude Code 编写代码之前做好准备，Claude Code 会遵守它们。属性上方的 **ACTIONS** 按钮可立即完成常见工作，无需 Claude Code。示例：

| 对象 | PROPERTIES | ACTIONS |
| --- | --- | --- |
| 屏幕 | **Title** (标题), **Color theme** (颜色主题), **First screen** (第一个屏幕), **Sign-in required** (需要登录) | **DUPLICATE** (复制), **ADD A SCREEN OPENED BY THIS ONE** (添加由此屏幕打开的屏幕), **WRITE THIS SCREEN WITH AI** (让 AI 编写此屏幕) |
| 插件 | **Data shown** (显示的数据), **Required** (必填), **Format to check** (要检查的格式), **Text color** (文字颜色), **Keyboard shortcut** (键盘快捷键) | **DUPLICATE** (复制), **CENTER** (居中), **FULL WIDTH** (全宽), **ADD ITS FUNCTION** (添加它的函数) |
| 链接 | **How it opens** (打开方式), **Transition** (过渡), **Only when** (仅当) | **REVERSE** (反向), **ADD THE LINK BACK** (添加返回链接), **ADD THE BUTTON THAT OPENS IT** (添加打开它的按钮) |
| 函数和步骤 | **When it runs** (何时运行), **Keep the result as** (将结果保存为), **If it fails** (如果失败), **Number of tries** (尝试次数) | **DUPLICATE** (复制), **ADD THE NEXT STEP** (添加下一步), **INSERT A STEP** (插入步骤), **ARRANGE THE STEPS** (整理步骤) |
| 数据 | **First rows to add** (要添加的首批行), **Back up** (备份), **Encrypted connection** (加密连接) | **DUPLICATE** (复制) |

### 5.7 试用与定义

- 右下角的 **VIEW SCREEN**、**VIEW PAGE** 或 **VIEW PROCESS** 打开实时预览：按钮、列表和功能使用内存中的示例行工作。不会向磁盘写入任何内容，预览会跟随您的更改。
- 底部的 **Start with** 选择程序的第一个屏幕。**RUN** 会首先打开它。
- 树上方的 **VIEW** 从第一个屏幕开始显示程序的层级：谁打开谁，以及每个部分的功能。
- 右下角的 **DEFINITION**，或双击、右键单击对象，会打开包含其全部属性、链接和操作的窗口。
- 在 **LINKS** 中，面板列出程序的操作：屏幕、启动操作的对象、操作以及打开的屏幕。每个链接上的小标签显示相同内容。
- 将指针在操作上停留两秒可阅读其作用，在一套现成屏幕上停留可查看其图片。
- 底部的一行会建议下一步，并附有执行它的按钮。

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*实时预览：程序在代码编写之前就能工作。*

### 5.8 颜色

DESIGN 中的 **COLORS**（颜色）按钮可更改屏幕和网页的颜色，SIMPLE 和 EXPERT 视图中都有：

- 选择一个主题：浅色、夜晚、海洋、森林、日落、玫瑰、紫罗兰、沙色、石板或高对比度。
- 或者自己选择背景、文字和按钮的颜色。**On every screen**（所有屏幕）一次更改整个程序。
- 插件的属性中有自己的文字颜色（**Text color**）和背景颜色（**Background color**）。**USE THESE COLORS EVERYWHERE** 把它们用于同类的其他插件。

![DESIGN](../images/colors.png)

*使用“海洋”颜色的 DESIGN。*

没有单独设置颜色的文字始终清晰可读：MCPSoftMaker 根据背景选择深色或浅色。预览和 MCPSoftMaker 编写的程序使用相同的颜色。

### 5.9 设备或地图

通过 USB 读取 Arduino 之类的电路板：

1. 在 DESIGN 中放置 **SerialConnection**、**SensorGauge** 和 **SerialMonitor**。或者单击 **ADD READY-MADE SCREENS**，在 Science 中选择**Sensor station** (传感器站)。
2. 在 FUNCTIONS 中，步骤 **Read sensor value** 取名称后面的数字：在 `temp=21.5` 这一行中取 `temp`。
3. 单击 **VIEW SCREEN**：预览使用模拟设备。在完成的程序中，选择您的电路板的端口，或选择 **Simulator**。

![VIEW SCREEN](../images/devices-preview.png)

*预览中的示例 SensorStation，使用模拟设备。地图：© OpenStreetMap contributors。*

要在地图上显示地点，请给 **MapView** 一个包含纬度、经度和名称的表。Administration 中的现成套装**Places on a map** (地图上的地点)会为您完成。

![VIEW SCREEN](../images/map-preview.png)

*示例 PlacesMap。地图：© OpenStreetMap contributors。*

## 6. 让 Claude Code 编写程序

![CODE AGENT 页面](../images/claude-code.png)

*CODE AGENT：先是您的请求，然后是回答。*

1. 打开 **CODE AGENT**。
2. 单击 **WHOLE DESIGN** 请求整个程序，或写一个较小的请求，例如：“编写函数 Checkout 及其测试”。
3. 单击 **GENERATE**。Claude Code 会读取设计、编写文件、构建并测试。
4. 阅读它的回答：其中说明了哪些已经可用，哪些还没完成。
5. 打开 **RUN** 试用程序（第 7 章）。

建议：

- 一次只请求一个函数。结果更容易检查，费用也更低。
- 说明您的期望：“空名称必须被拒绝并显示消息”。
- **STOP** 结束工作。已写好的文件会保留。
- 发布代码前请先阅读。

Claude Code 可以修改项目文件，并运行其构建、测试和软件包命令。任何其他命令都会被拒绝。它使用您的 Claude 账户及其限额。

### 选择智能体

每个页面左侧的列表 **Agent that writes the code**（编写代码的智能体）用于选择智能体。您可以随时更换：设计和代码保持不变，下一个智能体在此基础上继续。

有些智能体只有在可以不经询问运行任何命令时才能工作。在您勾选允许的复选框之前，MCPSoftMaker 不会启动它们。请只在可以用 Git 恢复的项目中这样做。

ChatGPT、Le Chat、Claude、Gemini、Copilot、DeepSeek、Grok、Perplexity、Qwen 和 Kimi 也可以作为网页使用。它们无法读取您的文件夹：MCPSoftMaker 复制请求和设计，您把它们粘贴到网页中，然后把回答中的文件放入源代码文件夹。

其他智能体按其开发商 2026 年 12 月的文档启动，今后可能有变化。

智能体列表及其安装方法见[参考指南](Guide.md)第 11 章。

### 不使用 Claude Code

对于 C# 项目，**RUN** 会在启动前根据设计编写程序，**WRITE THE PROGRAM** 则可随时编写。不需要任何 AI，也不需要帐户。适用于 Avalonia（计算机和移动设备）、WPF、Windows Forms、Razor Pages、MVC、Blazor Server、Minimal API、Controllers 和 FastEndpoints，以及 SQLite、JSON 和 CSV。

| 文件夹 | 内容 |
| --- | --- |
| `src/<Name>/Designed` | MCPSoftMaker 编写的内容：表、屏幕、链接、功能、路由。每次更改设计后都会重新编写。您在此更改的文件会保持原样 |
| `src/<Name>/Custom` | 属于您的内容：谁可以登录、特殊插件、特殊步骤。只写一次，之后永不更改 |
| `tests/<Name>.Tests/DesignTests.cs` | 设计的测试 |

按钮下方的列表说明还需完成什么以及在哪个文件中。条件或计算必须是公式，例如 `Stock > 0` 或 `Price * Quantity`：如果是句子，则会向用户提问。在您于 `AppRights.cs` 中写明谁有权限之前，所有需要登录或角色的内容都保持关闭。对于其他语言、.NET MAUI 和 Blazor WebAssembly，以及 XML 文件和数据库服务器，请使用 Claude Code 或您的编辑器。

**Python 也可以。** Tkinter、Flask、Bottle 和 FastAPI（页面或路由）同样适用，使用计算机上的 Python（3.10 或更高版本）。此时文件夹是 `app/designed` 和 `app/custom`，测试在 `tests/test_designed.py` 中。

程序也遵循这些属性：**First rows to add**、**Value at the start**、**Started by Enter** 和 **Keyboard shortcut**。

## 7. 运行、测试和定稿

![RUN 页面](../images/run.png)

*RUN：Web API 的测试已通过。*

从项目的第一分钟起，您可以随时打开 **RUN**。

| 按钮 | 作用 |
| --- | --- |
| RUN | 构建并启动程序。第一次运行时，还会在项目文件夹内安装 Python 或 Node.js 项目的软件包 |
| TEST | 运行自动化测试 |
| STOP | 结束程序。关闭其窗口效果相同 |
| PACKAGE | 为 Windows、Linux 和 macOS 制作程序的安装程序 |
| OPEN IN BROWSER | 网页程序就绪时出现 |
| ASK AI TO FIX | 失败后出现。它会用输出的末尾部分准备一个请求：阅读后单击 GENERATE |

如果项目有 REST API 服务器，**RUN** 左侧的列表用于选择要启动什么。

程序运行时，其工作区会保持打开：打开其他页面前请先停止程序。

### 定稿

程序准备好之后：

1. 输入版本（**version**），例如 `1.0`，以及其中的新内容。
2. 单击 **FINALIZE**。首先运行测试：只要有一个失败，就不会定稿。
3. 程序会出现在 **APPLICATIONS** 中（第 9 章）。

如果你请求了混淆或防篡改，C# 程序会在此处被加固：它的字符串在一份副本上被隐藏，因此你自己的源代码绝不会被改动，而完成的程序会拒绝在调试器下运行，并用它自己的哈希封印。

手机应用无法定稿，因为它在手机上运行。PWA 和 Avalonia 移动应用的电脑版本可以定稿。

### 用另一种语言运行同一个程序

**RUN** 的第一个列表包含制作同类程序的所有框架，项目自己的框架排在最前。例如，对于 C# 窗口，选择 **Python - Tkinter**，然后单击 **RUN**：程序会在 `versions/<framework>` 中编写、构建并启动。设计和数据相同，第一个程序不会改变。

![RUN](../images/run-language.png)

*RUN：同一个设计，准备用 Python 启动。*

MCPSoftMaker 用 C# 和 Python 编写整个程序，框架见第 6 章。对于其他框架，它编写首批文件，并由 **WRITE WITH AI** 准备请求。**FINALIZE** 只作用于项目自己的语言。

### 把程序交给其他人：PACKAGE

**STOP** 右侧的 **PACKAGE** 用于制作安装程序。它们与 MCPSoftMaker 的安装程序有相同的页面，支持十一种语言：安装、修复和卸载。

![PACKAGE](../images/package.png)

*PACKAGE：系统、安装程序的文字和签名。*

1. 选择 **WINDOWS**、**LINUX**、**MACOS** 或全部。
2. 检查名称、版本、发布者、需接受的声明和图标。
3. 如果您有证书，请选择签名，然后单击 **CREATE**。除非勾选 **Run the tests of the program first**，否则不会运行测试。安装过程中和程序启动时都不会出现控制台窗口。对于 C# 程序，勾选 **Encrypt the strings in the source code** 可加密程序中的文本（AES-256-GCM）。操作在副本上进行：您的源代码不会改变。常量、特性和插值文本（`$"…"`）仍可读。

| 程序 | 系统 | 其用户需要什么 |
| --- | --- | --- |
| C# | Windows、Linux、macOS（WPF 和 Windows Forms：仅 Windows） | 无 |
| Python | Windows、Linux、macOS | Python 3.10 或更高版本，首次启动时需要互联网下载软件包 |
| Rust | 您计算机的系统 | 无 |
| 其他语言、手机 | 无 | 在 RUN 中选择 C# 或 Python：设计相同 |

安装程序及其 `SHA256SUMS` 位于项目的 `dist/installers` 中，或您选择的文件夹中。您的数据、`.env` 文件和测试不会放入其中。已安装的程序把数据保存在其用户的文件夹中，卸载不会删除这些数据。制作安装程序需要 .NET SDK，Python 程序也一样。

**签名。** 在 Windows 上，计算机的证书（包括智能卡或 SimplySign 等在线服务的证书）或 PFX 文件会对程序及其安装程序签名，并加上时间戳。密码从不保存。对于 Linux，GnuPG 会在安装程序旁写入签名。对于 macOS，只能在 Mac 上签名。

## 8. 管理您的项目

![PROJECTS 页面](../images/projects.png)

*PROJECTS：数据库中的所有项目及其状态。*

单击 **PROJECTS**，然后选择一个项目。搜索框可以查找名称、组、框架或状态。

| 按钮 | 作用 | 不会做什么 |
| --- | --- | --- |
| OPEN | 打开工作区。双击也可以 |  |
| DUPLICATE | 把设计和文件复制到原项目旁边的新文件夹中 | 副本没有 GitHub 仓库 |
| RENAME | 更改 MCPSoftMaker 中的名称 | 文件夹和代码中的名称保持不变 |
| EXPORT | 生成一个包含设计和源代码的 `.softmaker` 文件 | 不包含机密信息和 Git 忽略的文件 |
| EXPORT DESIGN ONLY | 生成一个不含源代码的小文件 |  |
| REMOVE | 从数据库中删除项目及其已定稿的程序 | 不会触及项目文件和 GitHub |
| DELETE | 确认后，永久删除设计、项目文件夹及其 GitHub 仓库 | 无法恢复。要删除仓库，您的 GitHub 登录需要 `delete_repo` 权限；否则会打开仓库页面 |

| 状态 | 含义 |
| --- | --- |
| IN PROGRESS | 您正在处理它 |
| LOCKED | 其设计无法更改。UNLOCK 位于其工作区中 |
| FINALIZED 1.0 | 此版本位于 APPLICATIONS 中 |
| FOLDER MISSING | 其文件夹已被移动或删除。您仍可以导出其设计，或将其移除 |

### 把项目交给别人

1. 选择项目并单击 **EXPORT**。底部栏会列出因可能含有机密信息而未包含的文件。
2. 发送 `.softmaker` 文件。
3. 对方单击 **PROJECTS**、**IMPORT A PROJECT**，选择文件，然后选择名称。

项目包含会在您的电脑上运行的代码。只导入和运行您信任的人的项目；当底部栏提示项目包含钩子或 MCP 服务器时，请查看 **CLAUDE TOOLS**。

### 导入在 MCPSoftMaker 之外编写的程序

1. 在 **PROJECTS** 中，单击 **IMPORT A PROGRAM** 并选择其文件夹。
2. MCPSoftMaker 识别语言和框架，并说明该程序是否兼容。检查框架，然后确认。
3. 程序被复制到一个新项目中。它的代码只被读取，绝不运行，设计会自动填好：屏幕在 **DESIGN** 中，链接在 **LINKS** 中，函数在 **FUNCTIONS** 中，表在 **DATA** 中，模型在 **MODELS** 中。
4. 检查并修改设计。然后用 **CODE AGENT** 中的 **WHOLE DESIGN** 把它发送给代理。

未能识别的部分仍保留在代码中：请在 **DESIGN** 中绘制它，或询问代理。

### 进行备份

在进行重大更改或移除项目之前，请使用 **EXPORT**。要保存全部内容，还请在 MCPSoftMaker 关闭时复制数据文件夹（第 2.7 章）。

## 9. 使用您的应用

![APPLICATIONS 页面](../images/applications.png)

*APPLICATIONS：一个 Web API 正在运行。*

单击 **APPLICATIONS**。列表显示每个已定稿的程序、其版本、说明和上次启动时间。

| 按钮 | 作用 |
| --- | --- |
| LAUNCH | 启动程序。带窗口的程序会单独打开，MCPSoftMaker 关闭后仍保持打开 |
| STOP | 关闭它 |
| OPEN IN BROWSER | 打开网页程序的页面 |
| OPEN WORKSPACE | 转到其设计 |
| NEW VERSION | 打开 RUN，在那里用 FINALIZE 替换此版本 |
| REMOVE | 将其从列表中移除。项目会保留 |

- 关闭 MCPSoftMaker 时，网页程序会停止。
- 两个 C# 或 Rust 网页程序可以同时运行：第二个会自动获得另一个端口。
- 定稿新版本时，C# 或 Rust 程序写入自己文件夹的文件会保留。**REMOVE** 会删除它们。
- Python、Node.js 或 Java 程序从其项目文件夹启动：请勿移动该文件夹。

## 10. 在与 Claude 的对话中工作

MCPSoftMaker 连接到 Claude Code 后（第 2.5 章），用您自己的话提出要求即可。打开的窗口会在两秒内显示每次更改。

| 您说 | 会发生什么 |
| --- | --- |
| “打开 MCPSoftMaker” | 窗口打开 |
| “哪些 MCPSoftMaker 示例与金融有关？” | Claude 读取列表 |
| “把示例 BankApi 导入 C:\Projects，命名为 MyBank” | 项目创建完成 |
| “创建一个名为 Shop 的 WPF 项目，带一个销售工作区” | 项目及其屏幕创建完成 |
| “添加一个包含客户和订单的 SQLite 数据库” | 数据出现在 DATA 中 |
| “把 Shop 复制为 ShopTest”、“把 Shop 导出到 D:\Backup\shop.softmaker” | 项目被复制或导出 |
| “/softmaker work”，在 GBNEWS 仓库中 | Claude 处理您用 LEAVE FOR THE AGENT 留下的请求 |

## 11. 把项目发送到 GitHub

1. 在 GitHub 上创建一个空仓库。
2. 在 **NEW PROJECT** 中输入其地址。
3. 单击 **SYNCHRONIZE**：先记录您的更改，再接收 GitHub 上的更改，然后发送您的更改。没有仓库时，只记录本地版本。

如果两边更改了相同的行，同步会被取消，不会丢失任何内容。在编辑器中解决冲突，然后重新同步。

## 12. 解决问题

| 消息或情况 | 解决方法 |
| --- | --- |
| Close MCPSoftMaker... before installing<br>安装前请关闭 MCPSoftMaker... | 关闭窗口和使用它的 Claude Code 会话 |
| Claude Code was not found<br>找不到 Claude Code | 安装 Claude Code 或其 Visual Studio Code 扩展，然后登录 |
| Python, npm, Maven or Rust was not found<br>找不到 Python、npm、Maven 或 Rust | 安装该语言的工具（第 2.1 章），然后重新启动 MCPSoftMaker |
| No example was found<br>找不到任何示例 | 重新安装：示例会复制到程序旁边 |
| The project folder is not empty<br>项目文件夹不是空的 | 选择其他名称或其他文件夹 |
| A project is already named...<br>已有同名项目... | 选择其他名称，或在 PROJECTS 中重命名第一个项目 |
| The workspace is locked<br>工作区已锁定 | 单击其标题栏中的 UNLOCK |
| RUN: a port or an address is already in use<br>RUN：端口或地址已被占用 | 另一个程序正在使用它。请在 APPLICATIONS 或该程序自己的窗口中停止它 |
| RUN: the build fails<br>RUN：构建失败 | 单击 ASK AI TO FIX，或打开编辑器 |
| A test fails, the application was not finalized<br>测试失败，应用未定稿 | 修正程序，然后重新定稿 |
| The previous version is still running<br>上一个版本仍在运行 | 关闭程序，然后重新定稿 |
| The package is damaged, or was not exported by MCPSoftMaker<br>软件包已损坏，或不是由 MCPSoftMaker 导出的 | 重新导出项目：文件可能在传输过程中被截断 |
| This package was made by a newer version<br>此软件包由更新的版本制作 | 更新 MCPSoftMaker（第 2.6 章） |
| Git asks for a name and an e-mail<br>Git 要求提供姓名和电子邮件 | 参见第 2.1 章 |
| An Ollama model does not answer<br>Ollama 模型没有响应 | 启动 Ollama 并下载模型，例如 `ollama pull llama3.2` |
| A Claude agent does not start<br>Claude 代理无法启动 | 设置 `ANTHROPIC_API_KEY`，然后重新启动程序 |
| The build runs out of memory<br>构建时内存不足 | 关闭其他程序 |

## 13. 良好习惯

- 每次向 Claude Code 提出请求后，都在 **RUN** 中试用程序。
- 尝试重大更改之前，先对项目使用 **DUPLICATE**。
- 把机密信息保存在环境变量中，绝不要放在设计、请求或代码里。
- 为他人发布网页程序之前，请添加登录功能和 HTTPS。
- AI 可能出错：请核实重要的结果。
