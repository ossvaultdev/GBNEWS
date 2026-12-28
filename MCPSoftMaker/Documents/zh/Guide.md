# MCPSoftMaker：参考指南

[English](../Guide.md) | [Français](../fr/Guide.md) | [Deutsch](../de/Guide.md) | [Italiano](../it/Guide.md) | [Español](../es/Guide.md) | [Português](../pt/Guide.md) | **中文** | [日本語](../ja/Guide.md) | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> 以英文界面和英文文档为准：译文由 Claude 撰写，未经母语人士审核。

对 MCPSoftMaker 的说明：每个页面和选项、内部工作方式、文件、格式和限制。如需安装并逐步学习使用，请阅读[用户指南](UserGuide.md)。

![工作区](design.png)

*工作区：左侧是项目和页面，然后是树形图、工具板、绘图区和属性。*

## 1. 概述

MCPSoftMaker 是二合一的程序：

写出程序管理的内容，边写边看它的屏幕，试用它们，然后单击 RUN。对于 C# 框架，MCPSoftMaker 自行编写源代码；其余部分或更进一步的工作可由 Claude Code 或您完成。

- 一个**桌面应用**，您在其中用可视化屏幕绘制程序；
- 一个供 Claude Code 使用的 **MCP 服务器**，用 `--mcp` 启动，Claude 通过它读取和修改相同的设计。

两者使用同一个 SQLite 数据库。窗口会检查更改，并在两秒内显示 Claude 所做的工作。

### 从绘图到程序

1. **创建**或**导入**：MCPSoftMaker 在磁盘上写出真实的项目，包含一个可以启动的小程序和一个 Git 仓库。
2. **绘制**：屏幕、链接、函数和数据保存在数据库中。
3. **描述**：设计还会以文本形式写入项目内的 `.softmaker/DESIGN.md`。
4. **生成**：Claude Code 读取该文件并编写源代码。
5. **运行和测试**：随时可以从 RUN 页面启动程序。
6. **定稿**：程序经过测试和构建，并添加到 APPLICATIONS。
7. **导出**：项目变成一个文件，可以保存或分享。

项目绝不依赖 MCPSoftMaker：它是一个普通项目，有自己的 README 和命令。

### 页面

| 位置 | 页面 | 用途 |
| --- | --- | --- |
| 左侧 | NEW PROJECT | 创建项目 |
| 左侧 | PROJECTS | 打开、复制、重命名、导出、导入和移除项目 |
| 左侧 | EXAMPLES | 导入现成的项目 |
| 左侧 | APPLICATIONS | 启动和管理已定稿的程序 |
| 工作区 | DESIGN | 在屏幕上放置插件 |
| 工作区 | LINKS | 链接屏幕、页面或资源 |
| 工作区 | FUNCTIONS | 逐步描述会发生什么 |
| 工作区 | DATA | 描述数据库和文件 |
| 工作区 | MODELS | 创建小型语言模型或使用大型模型 |
| 工作区 | AGENTS | 向程序添加 AI 代理 |
| 工作区 | CLAUDE TOOLS | 为此项目向 Claude Code 提供工具 |
| 工作区 | CODE AGENT | 让 Claude Code 编写程序 |
| 工作区 | RUN | 启动、测试和定稿程序 |

正在工作的页面会保持原位：MCPSoftMaker 会要求您停止工作或等待，然后才打开其他页面。

## 2. 工作区

| 区域 | 用途 |
| --- | --- |
| 左侧列表 | 按组筛选的项目 |
| 黑色栏 | 选项卡 |
| 标题栏 | 编号、组、名称、框架和文件夹，然后是 OPEN EDITOR、SOURCE FOLDER、SYNCHRONIZE 和 LOCK |
| EASY、SIMPLE、EXPERT | 视图：为初学者提供引导，只显示小程序所需的内容，或显示全部。位于右上角 |
| EASY ASSISTANCE | 打开此页面的助手：每次一个问题，附有示例和 AI 的帮助(仅在 EASY 视图中) |
| 语言列表 | 界面语言，位于右上角 |
| PROJECT | 整个项目的树形图。单击会在相应的选项卡中打开对象 |
| PALETTE | 可以拖到绘图区的内容。顶部的列表用于选择领域。拖动其右边缘可以加宽，以便看清较长的名称。每个领域至少有八个插件或步骤 |
| 绘图上方的列表 | 在 DESIGN 中选择屏幕，在 LINKS 中选择链接，在 FUNCTIONS 中选择函数。旁边的 DELETE SCREEN、DELETE LINK 或 DELETE FUNCTION 会删除所选对象 |
| Show the links<br>显示链接 | 在 DESIGN 中显示或隐藏插件之间的连线 |
| PROPERTIES | 所选对象的设置。离开字段或按 Enter 键时会保存值。上方的列表用于选择屏幕的插件，ACTIONS 用于完成常见工作 |
| 属性上方的列表 | 当前页面的对象：屏幕的插件、链接的对象、函数的步骤、数据或模型。属性和操作随您的选择而变化。它位于 DESIGN、LINKS、FUNCTIONS、DATA 和 MODELS 中 |
| 底部栏 | 上次操作的结果，或被拒绝的原因 |

选择树顶部的项目名称，可以更改其组和说明、显示网格、在每次删除前要求确认，或在每次生成后同步。

**LOCK** 拒绝对设计的任何更改，包括来自 Claude 的更改。

### 界面语言

界面默认为英文。右上角的列表可立即将其切换为法语、德语、意大利语、西班牙语、葡萄牙语、中文、日语、阿拉伯语、俄语或印地语。选择会保留到下次使用。

译文占用其英文文本的位置，较长时字号略小：每个页面在所有语言中布局相同。

您编写的内容、示例的内容、数据库中的设计、MCP 服务器的回答以及程序的输出不会被翻译。

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| 字段 | 规则 |
| --- | --- |
| Name<br>名称 | 2 至 50 个字母、数字、"-" 或 "_"，以字母开头。某些名称（如 System）是保留的。它将成为文件夹和代码的名称 |
| Description<br>说明 | 自由文本，由 Claude Code 读取 |
| Workspace group<br>工作区组 | 对左侧列表进行排序 |
| Author, Project license<br>作者、项目许可证 | MIT、Proprietary（专有）或 None（无）。前两种会生成 LICENSE 文件 |
| Local folder<br>本地文件夹 | 项目会在其中获得自己的文件夹。已有内容的文件夹会被拒绝 |
| GitHub repository<br>GitHub 仓库 | 可选。它必须存在。如果其中已有程序，其文件会保留 |
| Screen system<br>屏幕系统 | 桌面应用可用独立窗口、MDI 或工作区；手机可用层叠屏幕或底部选项卡 |
| Main data storage<br>主要数据存储 | SQLite、PostgreSQL、SQL Server、MySQL、JSON、CSV 或 XML |
| Optional components<br>可选组件 | Claude Code 编写程序时添加的库。“Free only”会隐藏付费组件。将指针停在组件上，即可阅读它的用途 |
| Security<br>安全 | 自制的安全库，对 C# 还包括字符串的混淆和防篡改保护 |
| Editor<br>编辑器 | 在电脑上找到的 Visual Studio Code、Cursor、Visual Studio 或 Rider。前两者会安装该语言的扩展 |

### 快速创建

在 **What does the program manage?** 中，每行写一项，然后写它的字段，或从列表中选择示例。屏幕会立即显示在右侧：

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker 根据名称推断类型和链接：*Date* 是日期，*Orders* 中的 *Customer* 指向 *Customers*。名称后可以跟类型，例如 `Grade real`。它会创建表、菜单、每个表的列表和表单，以及搜索、保存和删除的功能；对于 Web API，则创建路由。在已有的项目中，请使用 **DESIGN** 中的 **QUICK CREATION**。

### 会写出什么

| 文件 | 内容 |
| --- | --- |
| `src/<Name>` | 源代码（Python 中为 `app`，TypeScript、Java 和 Rust 中为 `src`） |
| `tests` | 自动化测试（如已选择） |
| `README.md` | 启动和测试程序的命令 |
| `.gitignore`, `.gitattributes`, `.editorconfig` | Git 和编辑器的设置 |
| `.github/workflows` | 在 GitHub 上的构建（如已选择） |
| `Dockerfile` | 用于服务器（如已选择） |
| `.softmaker/DESIGN.md` | 文本形式的设计 |

第一个版本会立即记录到 Git 中。

### 添加到项目中的 C# 部分

| 项目 | 内容 |
| --- | --- |
| `<Name>.Models` | 训练好的模型和 Ollama 客户端，不需要任何软件包 |
| `<Name>.Agents`, `<Name>.AgentApp` | AI 代理，以及在终端中运行它们的程序 |
| `<Name>.Api` | 供其他两者使用的 REST 服务器 |
| `<Name>.Security` | 自制的安全库：各种密码、TCP 以及后量子 ML-KEM，不依赖任何包 |

C# 程序直接使用它们。Python、TypeScript、Java 或 Rust 程序通过 REST 服务器使用它们。安全库也为 Rust 编写，作为项目中的 `security` 模块。

## 4. DESIGN

![移动屏幕](../images/mobile.png)

*DESIGN：移动应用，带有手机插件。*

**插件**是屏幕的控件，或 Web API 的请求。

在调色板中，每个插件、步骤和种类都带有一个小图标来提示其作用；当图标会挤占标签时则不显示。

| 操作 | 方法 |
| --- | --- |
| 添加 | 从工具板拖出、双击，或在其上按 Enter 键 |
| 移动 | 鼠标或方向键。位置会对齐网格 |
| 调整大小 | 拖动右下角的方块 |
| 删除 | Delete 键，或 DELETE |
| 链接两个插件 | 把第一个插件的橙色圆点拖到第二个上。会创建包含两者的函数 |
| 添加整个领域 | ADD READY-MADE SCREENS：屏幕及其链接和函数。十二个领域中，每个领域至少有十套。 |

| 项目类型 | 屏幕种类 |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| Web API | Resource |
| Mobile application | Screen, Tab, Modal |

插件的名称（**name**）会成为代码中的名称：字母、数字和 "_"，以字母开头，在每个屏幕上只能出现一次。**Text** 是用户看到的内容：对于表格，是用 "|" 分隔的列；对于请求，是其路由。**What it does** 是给 Claude Code 的指令。

各领域的插件名称见附录 B。

### 属性和操作

属性在 Claude Code 编写代码之前做好准备，Claude Code 会遵守它们。属性上方的 **ACTIONS** 按钮可立即完成常见工作，无需 Claude Code。示例：

| 对象 | PROPERTIES | ACTIONS |
| --- | --- | --- |
| 屏幕 | **Title** (标题), **Color theme** (颜色主题), **First screen** (第一个屏幕), **Sign-in required** (需要登录) | **DUPLICATE** (复制), **ADD A SCREEN OPENED BY THIS ONE** (添加由此屏幕打开的屏幕), **WRITE THIS SCREEN WITH AI** (让 AI 编写此屏幕) |
| 插件 | **Data shown** (显示的数据), **Required** (必填), **Format to check** (要检查的格式), **Text color** (文字颜色), **Keyboard shortcut** (键盘快捷键) | **DUPLICATE** (复制), **CENTER** (居中), **FULL WIDTH** (全宽), **ADD ITS FUNCTION** (添加它的函数) |
| 链接 | **How it opens** (打开方式), **Transition** (过渡), **Only when** (仅当) | **REVERSE** (反向), **ADD THE LINK BACK** (添加返回链接), **ADD THE BUTTON THAT OPENS IT** (添加打开它的按钮) |
| 函数和步骤 | **When it runs** (何时运行), **Keep the result as** (将结果保存为), **If it fails** (如果失败), **Number of tries** (尝试次数) | **DUPLICATE** (复制), **ADD THE NEXT STEP** (添加下一步), **INSERT A STEP** (插入步骤), **ARRANGE THE STEPS** (整理步骤) |
| 数据 | **First rows to add** (要添加的首批行), **Back up** (备份), **Encrypted connection** (加密连接) | **DUPLICATE** (复制) |

### 试用与定义

- 右下角的 **VIEW SCREEN**、**VIEW PAGE** 或 **VIEW PROCESS** 打开实时预览：按钮、列表和功能使用内存中的示例行工作。不会向磁盘写入任何内容，预览会跟随您的更改。
- 底部的 **Start with** 选择程序的第一个屏幕。**RUN** 会首先打开它。
- 树上方的 **VIEW** 从第一个屏幕开始显示程序的层级：谁打开谁，以及每个部分的功能。
- 右下角的 **DEFINITION**，或双击、右键单击对象，会打开包含其全部属性、链接和操作的窗口。
- 在 **LINKS** 中，面板列出程序的操作：屏幕、启动操作的对象、操作以及打开的屏幕。每个链接上的小标签显示相同内容。
- 将指针在操作上停留两秒可阅读其作用，在一套现成屏幕上停留可查看其图片。
- 底部的一行会建议下一步，并附有执行它的按钮。

![VIEW SCREEN](../images/preview.png)

*实时预览：程序在代码编写之前就能工作。*

### 颜色

DESIGN 中的 **COLORS**（颜色）按钮可更改屏幕和网页的颜色，SIMPLE 和 EXPERT 视图中都有：

- 选择一个主题：浅色、夜晚、海洋、森林、日落、玫瑰、紫罗兰、沙色、石板或高对比度。
- 或者自己选择背景、文字和按钮的颜色。**On every screen**（所有屏幕）一次更改整个程序。
- 插件的属性中有自己的文字颜色（**Text color**）和背景颜色（**Background color**）。**USE THESE COLORS EVERYWHERE** 把它们用于同类的其他插件。

![DESIGN](../images/colors.png)

*使用“海洋”颜色的 DESIGN。*

没有单独设置颜色的文字始终清晰可读：MCPSoftMaker 根据背景选择深色或浅色。预览和 MCPSoftMaker 编写的程序使用相同的颜色。

## 5. LINKS

![LINKS](../images/links.png)

*LINKS：屏幕地图。*

每个方框是一个屏幕，带有其插件数量。链接表示“打开”。它有一个标签，并在 **Opened by** 中列出执行此操作的插件。按单击次数分列的地图易于阅读。

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS：Checkout 的步骤。*

函数从 **Event** 开始，沿着链接继续。每个步骤都有种类（**kind**）、项目中的对象（**object**）和详细内容（**detail**）。工具板的 **Objects of the project** 领域包含您的屏幕、插件、数据、模型和代理。

**Condition** 有两个链接，名为“yes”和“no”。循环（**Loop**）会重复后面的步骤。**Instruction** 接受任何句子。**WRITE WITH AI** 为当前显示的函数准备请求。所有步骤见附录 C。

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| 种类 | 位置 | CREATE THE FILE |
| --- | --- | --- |
| SQLite | 项目文件 | 创建数据库及其表 |
| JSON, CSV, XML | 项目文件 | 创建带有字段的空文件 |
| PostgreSQL, SQL Server, MySQL | 服务器 | 否：连接由 Claude Code 编写 |

一个表占一行：`Name: Field type, Field type`。类型有 integer、real、text、boolean 和 date。

在表的文本中，字段类型之后可以使用这些词：`key`（键）、`required`（必填）、`unique`（唯一）、`default` 加一个值，以及 `references` 加另一个表及其字段：

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

表的编辑器位于页面中央：

| 按钮 | 作用 |
| --- | --- |
| STRUCTURE | 表及其字段。 |
| CONTENT | 文件中的行：读取、添加、修改、删除。 |
| SQL | 创建这些表的命令，以及您自己的命令。 |
| READ THE FILE | 把文件中的表带入设计。 |
| UPDATE THE FILE | 使数据库与设计一致。保留其中的行，并事先制作副本。 |
| WIDE VIEW | 隐藏或显示编辑器旁边的面板。 |

一个项目可以有多个数据库：单击 **NEW DATABASE**。字段可以指向另一个数据库的表，以 `index` 开头的行可加快按这些字段的搜索：

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

同一文件内的链接由数据库自身保证。两个数据库之间的链接由程序检查。**VIEWER** 绘制所有数据库及其表、索引和链接。**CREATE ITS SCREENS** 为尚无屏幕的表创建列表、表单和功能。

![VIEWER](../images/viewer.png)

*VIEWER：各数据库的表以及它们之间的链接。*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS：向导的五个步骤。*

| 场景 | 结果 | 需要 |
| --- | --- | --- |
| Text generation<br>文本生成 | 按您文本的风格写作的小模型 | 文本文件 |
| Text classification<br>文本分类 | 把文本分到各类别的模型 | 包含文本和标签的 CSV 文件 |
| Ollama model<br>Ollama 模型 | 大型模型的客户端，该模型还可以读取图片 | Ollama，位于程序运行的地方 |
| Questions and answers（问答） | 在您的文件中找到最接近的回答的模型 | 含有问题和回答的 CSV 文件 |
| Number prediction（数字预测） | 估算数字（例如价格）的模型 | 含有数值列的 CSV 文件 |
| Text groups（文本分组） | 把相似的文本放在一起的模型 | 文本，不需要标签 |
| Combined model（合并模型） | 由多个模型组成的一个模型 | 项目中至少有一个模型 |

| 生成器的大小 | 参数数量 | 时间 |
| --- | --- | --- |
| Small（小） | 约 100,000 | 可快速试用 |
| Medium（中） | 约 360,000 | 10 分钟或更长 |
| Large（大） | 约 1.3 百万 | 一小时或更长 |

训练在您的电脑上进行。它会显示在预留文本上的误差，STOP 会保留最佳结果。模型会成为一个不需要任何软件包的 C# 类。

文本生成器只会模仿：它不了解事实，也不回答问题。如需回答问题，请选择 **Questions and answers**、微型模型或大模型。MCPSoftMaker 不创建多模态模型：它使用 Ollama 的模型。

- **Micro models**：列表提供微软、谷歌、Meta、IBM 等公司的 24 个小模型，普通电脑即可用 Ollama 运行。**OPEN ITS PAGE** 和 **OPEN IT IN OLLAMA** 会打开它们的链接。给它一个角色和几个示例，它就成为专家。
- **TRAIN AGAIN OR CHANGE**：模型学习新数据，并保留已经学会的内容。结果会用相同的数据比较两个版本。
- **CARD**：每个模型都有标签、版本、测得的质量和使用说明。
- **PLUG IT IN A SCREEN** 和 **TOOL OF THE AGENTS**：模型成为带有自己屏幕的插件，或成为程序中代理可以调用的工具。
- **Combined model**：把模型放入绘图区并连接它们的方框。一个模型的回答传给下一个，链接上的词决定走哪条路，**VOTE** 保留出现最多的回答。结果是一个模型。

![MODELS](../images/combine.png)

*MODELS：多个模型合并为一个。*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS：递归代理及其限制。*

代理接收任务、选择工具，并在多个轮次中工作。**递归**代理还会把部分工作交给其他代理。MCPSoftMaker 会编写其 C# 代码，如果您需要，还会编写其屏幕。

| 参数 | 用途 | 参数数量 |
| --- | --- | --- |
| Model runs with, Model, Effort<br>模型服务、模型、投入程度 | Claude（按每次使用计费），或您电脑上的 Ollama |  |
| Instructions<br>指令 | 做什么，以及怎么做 | 文本 |
| Read, Write files<br>读取、写入文件 | 访问一个工作文件夹。写入的每个文件都由人批准 |  |
| Its own tools<br>自己的工具 | 每行一个：`name(parameter:type): description`。冒号前的 "!" 表示需要批准。其代码由 Claude Code 编写 | string, int, number, bool |
| Levels<br>层级 | 递归深度 | 1 至 5 |
| Agents in all<br>代理总数 | 用于递归代理 | 2 至 100 |
| Turns<br>轮次 | 针对每个代理 | 1 至 200 |
| Tokens for the whole task<br>整个任务的令牌数 | 限制费用 | 1,000 至 100,000,000 |
| Tokens for one answer<br>一次回答的令牌数 |  | 256 至 32,000 |
| Minutes<br>分钟 |  | 1 至 240 |
| Questions at the same time<br>同时提出的问题数 |  | 1 至 16 |

代理在达到第一个限制时停止。它可以在终端中、从 C# 中或通过 REST 服务器运行；在 REST 服务器中，需要批准的工具会被拒绝，因为没有人可以回答。

Claude 代理需要 `ANTHROPIC_API_KEY`。不使用 Claude Code 订阅。

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

这些工具在 Claude Code 编写程序时提供帮助。上一章的代理则在程序内部工作。

| 工具 | 用途 | 文件 |
| --- | --- | --- |
| 技能（Skill） | Claude 在有用时或用 /name 调用时遵循的方法 | `.claude/skills` |
| 子代理（Sub-agent） | 独立的助手，有自己的指令和工具 | `.claude/agents` |
| 钩子（Hook） | 在选定时刻自动运行的命令 | `.claude/settings.json` |
| MCP 服务器 | 供 Claude 使用的新工具：新的 C# 服务器、一个程序或远程服务器 | `.mcp.json` |

钩子运行时不会询问：只添加您理解的命令。把机密信息写成 `${NAME}`，以便从环境变量中读取。

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| 按钮 | 作用 |
| --- | --- |
| GENERATE | 在项目文件夹中运行 Claude Code，附带设计和您的请求 |
| STOP | 结束它。已写好的文件会保留 |
| WHOLE DESIGN | 为整个程序准备请求 |
| LEAVE FOR THE AGENT | 为会话保留请求，会话用 `/softmaker work` 领取 |
| 以前的请求 | 历史记录，附每次结果 |

对话会从一个请求延续到下一个。Claude Code 可以编辑文件，并且只能运行以下命令：

| 语言 | 命令 |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`、`pip install`、`py_compile`；对于 Django，还有 `makemigrations`、`migrate` 和 `check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker 会在 PATH、其常用文件夹，或 Visual Studio Code 或 Cursor 的扩展中查找 Claude Code。设置 `MCPSOFTMAKER_CLAUDE` 可使用其他版本。

### 选择智能体

每个页面左侧的列表 **Agent that writes the code**（编写代码的智能体）用于选择智能体。您可以随时更换：设计和代码保持不变，下一个智能体在此基础上继续。

每个智能体都是其开发商的程序，有自己的账户、价格和限制。如果尚未安装，CODE AGENT 页面会显示安装方法：

| 智能体 | 开发商 | 安装 |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: 请见其网站 |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: 请见其网站 |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | 请见其网站 |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: 请见其网站 |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: 请见其网站 |

**Another agent**（其他智能体）启动您自己的命令：`{file}` 会被替换为请求文件，`{prompt}` 会被替换为指向该文件的一句话。

ChatGPT、Le Chat、Claude、Gemini、Copilot、DeepSeek、Grok、Perplexity、Qwen 和 Kimi 也可以作为网页使用。它们无法读取您的文件夹：MCPSoftMaker 复制请求和设计，您把它们粘贴到网页中，然后把回答中的文件放入源代码文件夹。

有些智能体只有在可以不经询问运行任何命令时才能工作。在您勾选允许的复选框之前，MCPSoftMaker 不会启动它们。请只在可以用 Git 恢复的项目中这样做。

只有 Claude Code 与 MCPSoftMaker 一起试用过。其他智能体按其开发商 2026 年 12 月的文档启动，今后可能有变化。

支持 MCP 服务器的智能体也可以使用 MCPSoftMaker 的工具：给它命令 `MCPSoftMaker --mcp`，并写出程序的完整路径。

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

## 12. RUN

![RUN](../images/run.png)

*RUN：测试的输出和 FINALIZE。*

### 单击 RUN 时会发生什么

1. Python：在项目中创建环境 `.venv` 并安装 `requirements.txt`。Node.js：运行 `npm install`。只有软件包列表更改时才会重新执行这两项。
2. Django：执行 `migrate`。
3. 启动 README 中的命令。其输出逐行显示；保留最后 200,000 个字符。
4. 网页程序写出其地址时，会出现 **OPEN IN BROWSER**。只接受本机的地址。
5. **STOP** 结束程序及其启动的一切。

命令见附录 A。项目有 REST 服务器时，可以用同样的方式启动 `<Name>.Api`。

### FINALIZE 的作用

1. 运行测试。一旦失败，全部停止。
2. C# 或 Rust 程序以 Release 方式构建到数据的 `apps` 文件夹（第 19 章），与项目分开：您可以在使用完成版本的同时继续修改代码。上一个版本写入其文件夹的文件会复制到新文件夹中。
3. Python、Node.js、Java 或 .NET MAUI 程序保留其命令，并从其项目启动。
4. 记录版本、说明和日期。

如果构建失败，上一个版本保持原样。用于手机的 .NET MAUI、Expo 和 Android views 无法定稿。

### 用另一种语言运行同一个程序

**RUN** 的第一个列表包含制作同类程序的所有框架，项目自己的框架排在最前。例如，对于 C# 窗口，选择 **Python - Tkinter**，然后单击 **RUN**：程序会在 `versions/<framework>` 中编写、构建并启动。设计和数据相同，第一个程序不会改变。

![RUN](../images/run-language.png)

*RUN：同一个设计，准备用 Python 启动。*

MCPSoftMaker 用 C# 和 Python 编写整个程序，框架见第 11 章。对于其他框架，它编写首批文件，并由 **WRITE WITH AI** 准备请求。**FINALIZE** 只作用于项目自己的语言。

### 把程序交给其他人：PACKAGE

**STOP** 右侧的 **PACKAGE** 用于制作安装程序。它们与 MCPSoftMaker 的安装程序有相同的页面，支持十一种语言：安装、修复和卸载。

![PACKAGE](../images/package.png)

*PACKAGE：系统、安装程序的文字和签名。*

1. 选择 **WINDOWS**、**LINUX**、**MACOS** 或全部。
2. 检查名称、版本、发布者、需接受的声明和图标。
3. 如果您有证书，请选择签名，然后单击 **CREATE**。除非勾选 **Run the tests of the program first**，否则不会运行测试。安装过程中和程序启动时都不会出现控制台窗口。

| 程序 | 系统 | 其用户需要什么 |
| --- | --- | --- |
| C# | Windows、Linux、macOS（WPF 和 Windows Forms：仅 Windows） | 无 |
| Python | Windows、Linux、macOS | Python 3.10 或更高版本，首次启动时需要互联网下载软件包 |
| Rust | 您计算机的系统 | 无 |
| 其他语言、手机 | 无 | 在 RUN 中选择 C# 或 Python：设计相同 |

安装程序及其 `SHA256SUMS` 位于项目的 `dist/installers` 中，或您选择的文件夹中。您的数据、`.env` 文件和测试不会放入其中。已安装的程序把数据保存在其用户的文件夹中，卸载不会删除这些数据。制作安装程序需要 .NET SDK，Python 程序也一样。

**签名。** 在 Windows 上，计算机的证书（包括智能卡或 SimplySign 等在线服务的证书）或 PFX 文件会对程序及其安装程序签名，并加上时间戳。密码从不保存。对于 Linux，GnuPG 会在安装程序旁写入签名。对于 macOS，只能在 Mac 上签名。

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### 复制和重命名

副本有自己的文件夹、自己的 Git 历史记录，没有 GitHub 地址。其源代码中的名称不会改变：MCPSoftMaker 会记住它们，其命令仍然使用它们。重命名的方式相同，并且不会移动文件夹。

### 导出

`.softmaker` 文件是一个 ZIP 压缩包：

| 内容 | 用途 |
| --- | --- |
| `project.json` | 设计：屏幕、插件、链接、函数、数据、模型和代理。对象通过名称相互引用 |
| `files/` | 源文件，除非您只导出了设计 |

以下文件不会包含在内：

- Git 忽略的文件：构建结果、软件包、本地数据库；
- `.env` 文件（`.env.example` 除外）；`secrets.json`；密钥和证书（`.pfx`、`.p12`、`.key`、`.pem`、`.jks`、`.keystore`）。MCPSoftMaker 会列出它们；
- 符号链接，因为它们可能带入来自别处的文件。

写在源文件中的机密信息无法识别：分享代码前请先检查。

### 导入

软件包可能来自任何人，因此在写入任何内容之前都会检查所有内容：

- 格式、框架，以及每种屏幕、插件、步骤和数据；
- 对象之间的链接；
- 每个文件的路径，必须位于项目内且在 `.git` 之外；
- 文件数量（50,000）和总大小（2 GB），在读取时测量。

文件夹必须是新的或空的。导入失败不会在数据库或磁盘上留下任何内容。单独导出的设计会获得新的起始代码。训练好的模型不属于单独导出的设计：请重新创建。

MCPSoftMaker 不会自动运行导入的程序。当项目包含 Claude Code 会启动的钩子或 MCP 服务器时，它会提醒您。

### 导入在 MCPSoftMaker 之外编写的程序

1. 在 **PROJECTS** 中，单击 **IMPORT A PROGRAM** 并选择其文件夹。
2. MCPSoftMaker 识别语言和框架，并说明该程序是否兼容。检查框架，然后确认。
3. 程序被复制到一个新项目中。它的代码只被读取，绝不运行，设计会自动填好：屏幕在 **DESIGN** 中，链接在 **LINKS** 中，函数在 **FUNCTIONS** 中，表在 **DATA** 中，模型在 **MODELS** 中。
4. 检查并修改设计。然后用 **CODE AGENT** 中的 **WHOLE DESIGN** 把它发送给代理。

未能识别的部分仍保留在代码中：请在 **DESIGN** 中绘制它，或询问代理。

### 移除

REMOVE 从数据库中删除项目及其请求和已定稿的程序。不会触及项目文件夹和 GitHub。

### DELETE

确认后，永久删除设计、项目文件夹及其 GitHub 仓库。无法恢复。要删除仓库，您的 GitHub 登录需要 `delete_repo` 权限；否则会打开仓库页面。

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 个示例覆盖所有框架和以下领域：入门、人工智能、商业、金融、游戏、媒体、移动应用、科学与教育、安全、Web API 和网站。30 个是带测试的完整程序；47 个是设计。完整列表见 `MCPSoftMaker/Examples/README.md`。

示例是一个文件夹，其内容与导出的项目相同。要添加您自己的示例：

1. 使用 **EXPORT DESIGN ONLY**，或使用 **EXPORT** 以包含代码。
2. 把压缩包解压到 `MCPSoftMaker/Examples` 的新文件夹中。
3. 在 `project.json` 中添加 `category`、`description` 和 `guide`。
4. 重新安装 MCPSoftMaker。

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| 程序种类 | 运行方式 |
| --- | --- |
| 带窗口 | 在自己的窗口中。MCPSoftMaker 关闭后仍保持打开 |
| 网站或 Web API | 在 MCPSoftMaker 内运行，由它显示输出，并在关闭时停止程序 |

当常用端口被占用时，C# 网页程序会获得一个空闲端口。每次启动都会计数。**NEW VERSION** 打开 RUN，在那里用 FINALIZE 替换版本。**REMOVE** 删除已构建的程序及其写入自己文件夹的数据；项目会保留。

## 16. REST API 服务器

与您的程序并存的小型 C# 程序，适用于任何语言和手机。

| 请求 | 回答 |
| --- | --- |
| `GET /api/status` | 服务器正常工作 |
| `GET /api/models` | 模型列表 |
| `POST /api/models/{name}/classify`、`/generate` 或 `/chat` | 模型的回答 |
| `POST /api/agents/{name}/run` | 代理的结果 |

它监听 `http://127.0.0.1:5080`，仅供本机使用。设置变量 `API_KEY` 后，每个请求都必须在标头 `X-Api-Key` 中发送它。发布之前，请添加真正的登录功能和 HTTPS。

## 17. MCP 服务器

| 安装 | 命令 |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| 工具 | 作用 |
| --- | --- |
| `open_interface` | 在用户的电脑上打开 MCPSoftMaker 图形界面。 |
| `list_projects` | 列出项目及其文件夹、类型和等待中的请求数量。 |
| `list_applications` | 列出用户从 APPLICATIONS 页面启动的已定稿程序。 |
| `list_examples` | 列出 import_project 可以导入的现成示例及其框架和内容。 |
| `import_project` | 从 list_examples 的示例或由 MCPSoftMaker 导出的 .softmaker 文件创建项目。绝不会覆盖已有文件夹。文件中的代码可能来自任何人：运行前请先阅读。 |
| `inspect_external_project` | 查看在 MCPSoftMaker 之外编写的代码文件夹，并说明能否导入。它绝不运行这些代码。 |
| `import_external_project` | 把该程序导入新项目，并根据代码填好其设计。 |
| `export_project` | 把项目写入一个 .softmaker 文件，以便保存或交给他人。不包含 Git 忽略的文件和含有机密信息的文件。 |
| `duplicate_project` | 把项目连同其设计和源代码复制到原项目旁边的新文件夹中。 |
| `list_options` | 列出语言、框架及其许可证、存储种类、控件和函数步骤。 |
| `get_design` | 返回项目的完整设计：屏幕、控件、链接、数据和函数。 |
| `create_project` | 在本地磁盘上创建项目，包含初始文件和 Git 仓库。绝不会覆盖已有文件夹。 |
| `add_screen` | 向设计中添加窗口、网页或 API 资源。 |
| `add_control` | 在屏幕上放置控件，或在 API 资源中放置端点（kind 是 HTTP 方法，text 是路由）。位置以左上角为起点，单位为像素。 |
| `link_screens` | 链接两个屏幕，可选择通过打开第二个屏幕的控件来链接。 |
| `add_data_source` | 向设计中添加数据库或文件。不会创建该文件。 |
| `add_function` | 添加由依次运行的步骤组成的函数。 |
| `set_properties` | 设置屏幕、插件、链接、函数、步骤或数据源的属性。不提供值时，列出该对象可以具有的属性。 |
| `set_colors` | 为所有屏幕或其中一个屏幕及其按钮设置颜色主题。 |
| `create_text_generator` | 在本机上用用户自己的文本训练小型语言模型，并以可移植的 C# 代码添加到项目中。所需时间为给定的分钟数。它模仿风格：不了解事实，也不回答问题。 |
| `create_text_classifier` | 根据 CSV 文件训练把文本分到各类别的模型，并以可移植的 C# 代码添加到项目中。 |
| `add_ollama_model` | 添加由 Ollama 运行的已有大型模型（LLM 或多模态）的 C# 客户端。不会下载模型。 |
| `train_model` | 用 CSV 文件训练问答、数字预测或文本分组模型。 |
| `retrain_model` | 用新数据重新训练项目中的模型，并比较两个版本。 |
| `list_micro_models` | 列出微软、谷歌、Meta、IBM 等公司的微型模型及其大小、许可证和链接。 |
| `combine_models` | 把项目中的多个模型合并为一个。 |
| `use_model` | 把模型放入现成屏幕，或放入代理的工具中。 |
| `ask_model` | 向项目中的模型提问，以便试用。 |
| `describe_model` | 读取或更改模型的卡片：标签、版本、质量和用法。 |
| `create_api_server` | 向项目添加 C# REST API 服务器，每个 AI 模型一个路由，或更新这些路由。 |
| `quick_create` | 根据程序管理的内容，一次创建其表、屏幕或路由、链接和功能。 |
| `write_program` | 根据设计编写 C# 或 Python 程序的源代码，不使用任何模型，并返回还需完成的内容。 |
| `add_ready_screens` | 绘制带有函数的现成屏幕，之后可以修改：科学、行政、金融、视频和音频编辑、电子游戏。 |
| `create_agent` | 以 C# 代码向用户的程序添加 AI 代理：简单代理，或把工作交给其他代理的递归代理。使用相同名称会更改其参数。 |
| `add_skill` | 向项目的 .claude/skills 添加 Claude Code 技能。绝不会替换已有技能。 |
| `add_subagent` | 向项目的 .claude/agents 添加 Claude Code 子代理。绝不会替换已有子代理。 |
| `add_hook` | 向 .claude/settings.json 添加钩子：Claude Code 在某个事件发生时自动执行的操作。仅在用户要求时使用。 |
| `add_mcp_server` | 在 .mcp.json 中声明 MCP 服务器：为项目编写的新 C# 服务器（提供 serverTools）、已有程序（提供 command）或远程服务器（提供 url）。 |
| `get_next_request` | 领取用户在界面中留给 Claude Code 的最早的请求。在项目文件夹中完成工作，然后调用 complete_request。 |
| `complete_request` | 记录用 get_next_request 领取的请求的结果。 |

在 GBNEWS 仓库中，`/softmaker` 打开窗口，`/softmaker work` 处理等待中的请求。

## 18. Git 和 GitHub

SYNCHRONIZE 会记录更改，获取 GitHub 上的更改，然后发送您的更改。绝不会强制处理冲突：同步会被取消，必须在编辑器中解决冲突。MCPSoftMaker 使用您电脑的 Git 登录信息，绝不会看到您的密码。

## 19. 数据和安全

| 项目 | 位置 |
| --- | --- |
| Windows 上的数据文件夹 | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux 和其他 Unix 上的数据文件夹 | `~/.local/share/MCPSoftMaker` |
| macOS 上的数据文件夹 | `~/Library/Application Support/MCPSoftMaker` |
| 数据库 | 数据文件夹中的 `softmaker.db`，或 `MCPSOFTMAKER_DB` 指定的文件 |
| 已定稿的 C# 和 Rust 程序 | `apps`，位于数据库旁边 |
| 界面语言 | `language.txt`，位于数据库旁边 |
| 界面视图 | `view.txt`，位于数据库旁边 |
| 已安装的程序和示例 | Windows 上为 `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo`，Linux 上为 `~/.local/opt/mcpsoftmaker-demo`，macOS 上为 `~/Applications/MCPSoftMaker Demo.app` |
| Claude Code 读取的设计 | `.softmaker/DESIGN.md`，位于每个项目中 |
| 代理的参数 | `.softmaker/agents`，位于项目中 |
| Claude Code 的工具 | `.claude` 和 `.mcp.json`，位于项目中 |

| 表 | 内容 |
| --- | --- |
| SoftProject | 项目及其文件夹、框架和选项 |
| SoftApp | 已定稿的版本、其说明和启动记录 |
| Screen, ScreenControl, ScreenLink | 屏幕、其插件和链接 |
| SoftFunction, FunctionNode, NodeLink | 函数、其步骤和链接 |
| DataSource, AiModel | 数据、模型和代理 |
| ClaudeRequest | 请求及其结果 |

- 数据库中没有任何内容被加密：绝不要在设计或请求中写入口令。要保护完成的程序的数据，请为项目加入安全库并自行加密数据。
- 程序启动时不使用 shell，因此名称绝不会被当作命令读取。
- 旧版本的数据库会在首次启动时更新。
- MCPSoftMaker 不会自行发送任何内容。只有在您要求时，Claude Code、GitHub 和软件包管理器才会使用互联网。

### 安全、加密与通信

可以为项目加入一个自制的安全库，**不依赖外部包**，为 C# 和 Rust 编写。它会以 `<Name>.Security` 复制到项目中（Rust 中为 `security` 模块），并且 DESIGN 和 FUNCTIONS 调色板会获得安全步骤（加密、解密、哈希、签名、验证签名、交换密钥、由密码派生密钥，以及 TCP 服务器、连接、发送和接收）。

| 部分 | 内容 |
| --- | --- |
| 密码 | AES-256-GCM 和 ChaCha20-Poly1305（带认证）、PBKDF2 口令、SHA-2、HMAC；在 C# 中还有 RSA-OAEP、ECDH 和 ECDSA |
| 后量子 | ML-KEM-768（FIPS 203），在自制的 Keccak 上从零编写，并用一个信封将它与快速密码结合。C# 和 Rust 的构建逐字节一致 |
| 通信 | 同时在 IPv4 和 IPv6 上的 TCP 客户端与服务器，带可选的安全模式：C# 中用 TLS，Rust 中用以 ML-KEM 为密钥的通道 |

C# 中常见的密码使用平台内置的、经过验证的密码学；后量子 ML-KEM 和哈希是自制的，使程序不依赖任何外部之物。自制的密码学是为本产品提供的；在高风险使用之前请先审计它。

C# 项目在最终化时还可以被**混淆和保护**。混淆会隐藏程序的明文字符串，在一份副本上进行，使你自己的源代码绝不会被改动。防篡改会构建一个无符号的加固 Release 版本，使程序拒绝在调试器下运行，并用它自己的哈希封印它。托管程序无法保守真正的秘密：因此这些只能阻止随意的篡改和普通的调试，而不能阻止有耐心的逆向工程师。

### 电子邮件

FUNCTIONS 工具板有一个 **Email** 组，让程序能够以客户端、服务器或两者的方式处理电子邮件。客户端打开邮箱并通过 SMTP 发送，通过 IMAP 或 POP3 读取，编写带附件的邮件并将其投递。服务器在 IPv4 和 IPv6 上通过 SMTP 侦听消息，并逐条接收。在处理方面，收到的消息会被解析为各个部分，收到的邮件会按发件人、主题或内容的规则进行过滤。Claude Code 会用项目的邮件库来编写它们，例如用于 C# 的 MailKit；在程序运行之前不会发送任何内容，设计只记录意图和名称，绝不记录账户或密码。

### 设备：USB、串口和 MQTT

**IoT** 组件把程序连接到电路板或仪器：Arduino、ESP32、GPS 接收器、电子秤。**SerialConnection** 选择端口及其速度，**SerialMonitor** 显示收到的行：每一行都可以启动一个函数。**SensorGauge** 显示数值，**DeviceSwitch** 发送命令，**DeviceTable** 列出各个设备。

- **Read sensor value** 按名称取出数字：在 `temp=21.5;hum=48` 这一行中取 `temp`。
- 端口 **Simulator** 是一个不存在的设备。它发送温度、湿度、光照和 GPS 位置，让您在没有硬件时试用程序。
- **Send over MQTT** 和 **Read from MQTT** 通过服务器与联网设备通信：`mqtt://`，或加密的 `mqtts://`。密码保存在环境变量中。
- 手机不向应用提供串口：请在手机上使用 MQTT。MCPSoftMaker 用 C# 和 Python 编写这些部分；其他语言由代理编写。

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### 地图与 GPS 位置

**MapView** 在用户可移动和放大的地图上显示表中的点。请指定纬度、经度和名称字段。**GpsInput** 检查输入的位置，**Read GPS position** 读取接收器，**Distance between points** 给出公里数，**Show on map** 标记地点。

- 底图来自 OpenStreetMap，需要互联网。**Address of another background** 可填写另一个地图服务器的地址，其中包含 `{z}`、`{x}` 和 `{y}`。选择 **None** 时只绘制点。
- 请在地图上保留“© OpenStreetMap contributors”字样，并在把程序提供给很多人之前阅读其服务器的使用条件。

## 20. 源代码结构

| 文件夹 | 内容 |
| --- | --- |
| `src/MCPSoftMaker.Core` | 数据库、设计、项目的写出、软件包、RUN、应用、模型、代理、Git 和 Claude Code |
| `src/MCPSoftMaker` | 窗口（Avalonia）和 MCP 服务器 |
| `src/MCPSoftMaker/Languages` | 界面的译文：每种语言一个文件，以英文文本为键 |
| `Examples` | 示例 |
| `tests/MCPSoftMaker.Tests` | 测试 |
| `Documents` | 十一种语言的文档、其图片，以及生成 PDF 文件的 `build.py` |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

如只运行快速测试，请添加 `--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"`。

## 21. 限制

- 导入程序时会从代码中读取设计。之后在代码中所做的更改不会显示在界面中。
- 必须先在 GitHub 上创建 GitHub 仓库。
- MCPSoftMaker 自行编写的程序已用第 11 章列出的 C# 框架构建并试用。移动版本仅在计算机上试用过。
- GitHub Actions 会在 Windows、Linux（Ubuntu）和 macOS 上构建、安装并测试 MCPSoftMaker。在 macOS 上，除了检查各语言下布局是否一致的那个测试（它取决于系统的文本测量）之外，其余所有测试都会运行。在 Linux 和 macOS 上，还没有人实际操作过它的窗口。FreeBSD 等其他 Unix 系统需要有对应的 .NET 11 版本，尚未试过。
- 在 Linux 和 macOS 上，**STOP** 会立即结束已定稿的窗口程序，不会询问是否保存。
- 30 个完整示例已构建，测试通过。47 个设计已导入；Claude Code 根据它们编写的程序尚未测试。
- RUN 和 FINALIZE 已用 C#、Python 和 Rust 项目测试。Node.js 和 Java 的命令与其 README 中的相同，但尚未从 RUN 中试过。
- Kivy 窗口和 Android Java 项目尚未运行过。尚未在手机上安装过任何应用。用于电脑的 .NET MAUI 已在 Windows 上启动，未在 Mac 上测试。
- Dockerfile 和 GitHub Actions 工作流尚未运行过。
- 代理是用模拟的 Claude 和 Ollama 服务器测试的。
- 以英文界面和英文文档为准：译文由 Claude 撰写，未经母语人士审核。
- MCPSoftMaker 编写的 Python 程序已在 Windows 上用 Python 3.13 试用。
- 串口使用模拟设备试验过，MQTT 使用测试服务器试验过：没有连接过真实的电路板或 GPS 接收器。
- PACKAGE 的安装程序已在 Windows 上为三种系统制作。Windows 的安装程序已试用：安装和卸载。Linux 和 macOS 的尚未启动过，Rust 程序的尚未制作过，Apple 的签名尚未试用。
- 只有 Claude Code 与 MCPSoftMaker 一起试用过。其他智能体按其开发商 2026 年 12 月的文档启动，今后可能有变化。
- 发布之前，请务必检查和测试生成的代码。

## 附录 A. 框架及其命令

| Id | 框架 | 语言 | 类型 | 许可证 | 命令 |
| --- | --- | --- | --- | --- | --- |
| `avalonia` | Avalonia | C# | GUI application | MIT | `dotnet run --project src/App` |
| `wpf` | WPF (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `winforms` | Windows Forms (Windows only) | C# | GUI application | MIT | `dotnet run --project src/App` |
| `maui-desktop` | .NET MAUI: Windows and Mac | C# | GUI application | MIT | `dotnet run --project src/App` |
| `razor` | ASP.NET Core Razor Pages | C# | Web server | MIT | `dotnet run --project src/App` |
| `mvc` | ASP.NET Core MVC | C# | Web server | MIT | `dotnet run --project src/App` |
| `blazor` | Blazor Server | C# | Web server | MIT | `dotnet run --project src/App` |
| `minimalapi` | ASP.NET Core Minimal API | C# | Web API | MIT | `dotnet run --project src/App` |
| `controllers` | ASP.NET Core Controllers | C# | Web API | MIT | `dotnet run --project src/App` |
| `tkinter` | Tkinter | Python | GUI application | PSF | `python -m app.main` |
| `pyside6` | PySide6 (Qt) | Python | GUI application | LGPL-3.0 | `python -m app.main` |
| `flask` | Flask with Jinja2 pages | Python | Web server | BSD-3-Clause | `python -m app.main` |
| `django` | Django | Python | Web server | BSD-3-Clause | `python manage.py runserver` |
| `fastapi-jinja2` | FastAPI with Jinja2 pages | Python | Web server | MIT / BSD-3-Clause | `python -m uvicorn app.main:app --reload` |
| `fastapi` | FastAPI | Python | Web API | MIT | `python -m uvicorn app.main:app --reload` |
| `electron` | Electron | TypeScript | GUI application | MIT | `npm start` |
| `express-ejs` | Express with EJS pages | TypeScript | Web server | MIT / Apache-2.0 | `npm start` |
| `react` | React (TSX, TypeScript) | TypeScript | Web server | MIT | `npm start` |
| `react-jsx` | React (JSX, JavaScript) | TypeScript | Web server | MIT | `npm start` |
| `express` | Express | TypeScript | Web API | MIT | `npm start` |
| `swing` | Swing | Java | GUI application | GPL-2.0 with Classpath Exception | `mvn compile exec:java` |
| `spring-thymeleaf` | Spring Boot with Thymeleaf pages | Java | Web server | Apache-2.0 | `mvn spring-boot:run` |
| `spring-api` | Spring Boot REST | Java | Web API | Apache-2.0 | `mvn spring-boot:run` |
| `egui` | egui (eframe) | Rust | GUI application | MIT / Apache-2.0 | `cargo run` |
| `axum-askama` | Axum 与 Askama 页面 | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | Web API | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus：Android、iPhone 和电脑 | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` 是项目的名称。Python 或 Node.js 项目的软件包会先安装：RUN 会自动完成。

## 附录 B. 插件

### 屏幕或页面的插件

| 字段 | 插件 |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (页面或其一部分的标题), **Badge** (显示状态的短词), **Avatar** (个人或公司的小图片), **Note** (用户只能阅读的建议或解释) |
| Action | **Button**, **FileDialog**, **AddButton** (启动添加内容的函数), **SaveButton** (启动保存表单的函数), **DeleteButton** (启动删除所选行的函数), **SearchButton** (启动查找行的函数), **RefreshButton** (重新读取数据), **PrintButton** (启动打印函数), **ExportButton** (启动写入文件的函数) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (带合计的小表), **RecentList** (表的最后几行), **FavoriteList** (用户选择保留的行) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (把相关内容放在一起的框), **GroupBox** (同一主题的字段，带标题), **Sidebar** (屏幕侧面的区域), **Header** (屏幕顶部的区域), **Toolbar** (放置最常用按钮的区域), **DetailPane** (显示所选行的区域) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (打开或关闭程序的服务), **ConnectionState** (说明服务是否应答), **ServerAddress** (用户输入的服务地址), **SyncButton** (向服务请求最新数据), **ServiceLog** (服务的应答内容), **ServiceTable** (程序使用的服务，来自一个表) |
| AI | **AiModel**, **AiChat**, **PromptBox** (给人工智能的问题或指令), **AnswerBox** (AI 的回答), **AskButton** (把问题发送给人工智能), **ModelPicker** (负责回答的模型), **AnswerHistory** (以前的问题和回答), **CreativitySlider** (回答的自由程度) |
| Finance | **PortfolioTable** (持仓及其成本、价值和收益), **BudgetTable** (每月预算及差额), **LedgerTable** (会计分录：借方始终等于贷方), **LoanCalculator** (贷款的还款额及其还款计划), **CurrencyConverter** (按指定日期的汇率换算的金额), **AmountInput** (金额，输入时检查), **TransactionTable** (收入和支出的款项), **ExpenseTable** (带日期和类别的支出) |
| Science | **FunctionPlot** (一个或多个函数的曲线，可缩放并显示指针处的值), **ScatterPlot** (测量点，带误差线和拟合曲线), **Histogram** (数据序列的分布，可设定组数), **Heatmap** (以颜色显示的数值表，带刻度), **SurfacePlot** (随指针旋转的三维曲面), **SpectrumPlot** (信号中各频率的振幅), **FormulaEditor** (由用户编写并在输入时检查的公式。只解析，绝不作为代码运行), **MatrixGrid** (由用户填写的矩阵), **UnitConverter** (带单位的数值，精确换算), **StatisticsPanel** (数据序列摘要：数量、平均值、中位数、偏差、四分位数), **SimulationView** (随时间变化的模型图：开始、暂停、单步和速度), **SensorInput** (从仪器读取的测量值，带时间和单位), **MoleculeViewer** (从 MOL 或 PDB 文件读取的三维分子) |
| Administration | **LoginForm** (姓名和密码，显示错误和登录进度), **UserTable** (程序的用户：搜索、添加、停用), **RoleMatrix** (每个角色的权限), **AuditLog** (谁在何时做了什么。只读，绝不更改), **CalendarView** (带事件的日历：日、周或月), **ApprovalList** (待批准或拒绝的请求，可附评论), **DocumentList** (文档及其版本和搜索), **InvoiceEditor** (发票或报价单：明细、税费和总计), **EmployeeTable** (员工及其档案), **StockTable** (库存，低于最小值时提醒), **SignatureBox** (用指针或手指绘制的签名), **KpiTile** (一个重要数字及其变化), **PrintPreview** (打印或保存为 PDF 时的页面效果), **SettingsForm** (程序设置，保存前会检查) |
| Video and audio | **VideoPlayer** (视频，带播放、暂停、逐帧和时间), **Timeline** (视频和音频轨道：移动、剪切和修剪片段，带播放头), **MediaBin** (导入的文件，带缩略图和时长，可拖到时间线上), **WaveformView** (声音的波形，用于选择其中一部分), **AudioMixer** (每条轨道的音量、平衡、静音和独奏), **Equalizer** (每个频段的电平), **LevelMeter** (声音的电平，过大时有提示), **EffectsPanel** (所选片段的效果及其设置), **TransitionsPanel** (两个片段之间的过渡), **ColorPanel** (图像的颜色，带前后对比视图), **SubtitleEditor** (字幕，以 SRT 或 VTT 格式读取和保存), **RecorderPanel** (录制用户已选择并能看到的来源), **ExportPanel** (写出结果，显示进度并可停止) |
| Games | **GameCanvas** (绘制游戏的区域，使用固定时间步长), **SpriteView** (会移动的图像，带动画和边界), **TileMap** (由图块组成的地图，其中一些会阻挡玩家), **Hud** (绘制在游戏上方的信息), **HealthBar** (角色的生命值或能量), **Inventory** (玩家的物品：使用、移动、丢弃), **Minimap** (显示玩家位置的小地图), **DialogueBox** (角色的话语和玩家的回答), **VirtualJoystick** (触摸屏上的摇杆), **GameMenu** (开始菜单和暂停菜单), **LevelSelector** (关卡，包括仍被锁定的关卡), **ScoreBoard** (最高得分) |
| Mathematics | **NumberInput** (用户输入的数字，输入时检查), **ResultBox** (计算的结果，只读), **EquationEditor** (用户书写、像书中一样显示的方程), **GeometryCanvas** (用户可以移动的点、直线、圆和角), **VectorGrid** (由用户填写的向量), **GraphCanvas** (由点和连线组成的图，带最短路径), **PercentInput** (百分比，输入时检查), **NumberSeries** (数列中的数，每行一个) |
| Physics | **QuantityInput** (物理量：数字及提示中的单位), **CircuitEditor** (电路：元件、导线、电压和电流), **OscilloscopeView** (随时间绘制的信号，带周期和幅度), **TrajectoryView** (运动物体的路径，带速度和受力), **OpticsBench** (穿过透镜和反射镜的光线), **InstrumentDial** (仪器的表盘，带界限和警报), **MeasurementTable** (带时间的测量值), **QuantitySlider** (用鼠标在两个限值之间改变的量) |
| Biology | **SequenceEditor** (用户输入或粘贴的 DNA、RNA 或蛋白质序列), **SequenceAlignment** (已比对的序列，用颜色显示差异), **SpeciesTree** (物种或序列之间的亲缘树), **MicroscopeView** (带比例尺的显微图像，用于测量和计数细胞), **PlateGrid** (孔板，带每个孔的样品和数值), **PopulationPlot** (一个或多个种群随时间的增长), **SampleTable** (带日期和来源的样本), **SpeciesPicker** (从表中选择的物种) |
| Communication | **ConversationList** (用户的对话，最近的在前), **MessageList** (一个对话的消息，按时间排列), **MessageBox** (用户书写的多行消息), **ContactPicker** (从联系人中选择的人), **CallPanel** (语音或视频通话，带时长), **PresenceLight** (显示谁在线、忙碌或离开), **SubjectBox** (消息的主题), **AttachmentList** (随消息一起的文件) |
| IoT | **SensorGauge** (传感器的数值在最小值与最大值之间的位置), **DeviceSwitch** (打开或关闭设备的灯、电机或继电器), **DeviceTable** (来自表的联网设备), **SerialConnection** (选择设备的串口或 USB 端口并连接：Arduino、ESP32、GPS 接收器、仪器), **SerialMonitor** (设备发送的各行。每一行都可以启动一个函数), **DevicePicker** (从已知设备中选择), **CommandBox** (要发送给设备的命令), **ThresholdSlider** (触发警报的界限), **BatteryLevel** (设备剩余的电量), **AlarmLight** (说明是否超过界限) |
| Maps | **MapView** (显示表中 GPS 点的地图。用户可以移动、放大、选择一个点或标记一个地点), **GpsInput** (用户输入的 GPS 位置：纬度和经度，会被检查), **PlacePicker** (从已保存的地点中选择), **PlaceList** (已保存的地点，来自一个表), **RouteTable** (行程的各段及其距离), **AddressInput** (用户输入的邮寄地址), **DistanceBox** (以公里为单位的距离), **RadiusSlider** (围绕一个地点搜索的范围) |

### 移动应用另有的插件

| 字段 | 插件 |
| --- | --- |
| Mobile | **AppBar** (顶部栏：返回、标题和操作), **BottomTabs** (主要屏幕，位于底部), **Drawer** (从侧面滑出的菜单), **FloatingButton** (屏幕的主要操作), **SwipeList** (下拉可刷新的列表，滑动条目时显示操作), **CameraView** (相机。首次使用时请求权限), **BarcodeScanner** (读取二维码或条形码), **MotionSensor** (手机的运动和方向), **Notification** (通知，应用关闭时也可收到), **BiometricLogin** (通过系统用指纹或面容登录), **ShareButton** (把文本或文件发送到其他应用) |

### Web API 的插件

| 字段 | 插件 |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## 附录 C. 函数的步骤

| 字段 | 步骤 | 作用 |
| --- | --- | --- |
| General | Event | 启动函数：控件事件、请求或程序启动 |
| General | Read value | 读取控件或请求参数 |
| General | Set value | 更改控件或响应 |
| General | Open screen | 显示屏幕或页面 |
| General | Close screen | 关闭屏幕 |
| General | Read data | 读取数据库或文件 |
| General | Write data | 添加或更改数据 |
| General | Delete data | 移除数据 |
| General | Condition | 选择路径：把链接命名为 yes 和 no |
| General | Loop | 重复后面的步骤 |
| General | Calculate | 计算结果 |
| General | Call API | 调用 Web 服务 |
| General | Ask model | 把文本发送给项目的 AI 模型 |
| General | Run agent | 把任务交给项目的 AI 代理 |
| Science | Statistics | 平均值、偏差、相关性、检验 |
| Science | Solve equation | 求解方程或方程组的值 |
| Science | Fit curve | 找出最接近测量点的曲线 |
| Science | Transform signal | 滤波、频谱、平滑 |
| Science | Simulate | 计算模型的下一个状态 |
| Science | Convert units | 更改数值的单位 |
| Science | Read measurements | 读取仪器或测量文件 |
| Science | Compute average | 数值的平均：(First + Second) / 2 |
| Administration | Check permission | 用户没有权限时停止 |
| Administration | Approve or refuse | 记录决定及做出决定的人 |
| Administration | Write audit log | 记录谁在何时做了什么 |
| Administration | Create PDF | 写出用于打印或发送的文档 |
| Administration | Send email | 在用户确认后发送消息 |
| Administration | Schedule task | 稍后或定期运行后面的步骤 |
| Administration | Back up data | 复制数据并检查副本 |
| Administration | Create task | 把任务及日期添加到表中 |
| Finance | Calculate loan | 贷款的还款额和还款计划 |
| Finance | Convert currency | 使用指定日期的汇率 |
| Finance | Value portfolio | 持仓的价值、收益和风险 |
| Finance | Post entry | 记录会计分录：借方等于贷方 |
| Finance | Compute tax | 金额的税：Amount * Rate / 100 |
| Finance | Compute discount | 折扣后的价格：Price * (1 - Discount / 100) |
| Finance | Record payment | 把付款添加到表中 |
| Finance | Find invoices | 查找符合条件的发票 |
| Video and audio | Import media | 读取视频、声音或图像及其属性 |
| Video and audio | Cut clip | 保留片段的一部分，不更改原始文件 |
| Video and audio | Join clips | 把片段依次排列，并加入过渡 |
| Video and audio | Apply effect | 更改片段的图像或声音 |
| Video and audio | Mix audio | 按电平合并声音 |
| Video and audio | Add subtitles | 添加带时间的文本 |
| Video and audio | Export media | 写出最终文件，并显示进度 |
| Video and audio | Add to playlist | 把文件添加到播放列表的表中 |
| Games | Game loop | 在每个时间步重复后面的步骤 |
| Games | Read player input | 键盘、鼠标、手柄或触摸 |
| Games | Move object | 根据速度改变位置 |
| Games | Detect collision | 指出哪些对象相互接触 |
| Games | Create object | 添加敌人、子弹或物品 |
| Games | Change score | 得分、生命、关卡 |
| Games | Play sound | 音乐或音效 |
| Games | Save game | 保存玩家的进度 |
| Mobile | Take picture | 手机的相机或相册 |
| Mobile | Read position | 手机的位置（需用户允许） |
| Mobile | Send notification | 手机上的消息，立即或稍后 |
| Mobile | Vibrate | 手中的短促信号 |
| Mobile | Share | 把文本或文件交给其他应用 |
| Mobile | Load from server | 读取网络服务的最新数据 |
| Mobile | Save on the phone | 保存数值，无网络也可以 |
| Mobile | Show alert | 在屏幕上方通知用户 |
| Security | Encrypt data | 用经典或后量子密码加密文本或字节 |
| Security | Decrypt data | 读回已加密的数据 |
| Security | Hash data | 用 SHA-2 计算数据的指纹 |
| Security | Sign data | 用私钥签名数据 |
| Security | Check signature | 用公钥验证签名 |
| Security | Exchange key | 与对方协商一个共享密钥 |
| Security | Key from password | 用 PBKDF2 由口令派生密钥 |
| Security | Start TCP server | 在 IPv4 和 IPv6 上监听连接，带可选的安全模式 |
| Security | Connect over TCP | 打开到服务器的连接，带可选的安全模式 |
| Security | Send over TCP | 在连接上发送一条消息 |
| Security | Receive over TCP | 从连接读取下一条消息 |
| Email | Open mailbox | 作为客户端通过 SMTP、IMAP 或 POP3 连接到邮箱 |
| Email | Fetch email | 带过滤条件地从邮箱读取消息 |
| Email | Compose email | 构建带正文和附件的邮件 |
| Email | Deliver email | 通过连接发送已编写的邮件 |
| Email | Parse email | 将收到的邮件解析为各个部分 |
| Email | Filter email | 按规则对收到的邮件进行分类 |
| Email | Start email server | 在 IPv4 和 IPv6 上通过 SMTP 接收消息 |
| Email | Receive email | 取服务器收到的下一条消息 |
| Mathematics | Evaluate formula | 计算用户在上一步输入的公式 |
| Mathematics | Derive or integrate | 函数的斜率，或曲线下的面积 |
| Mathematics | Compute matrices | 检查尺寸后计算乘积、逆和行列式 |
| Mathematics | Find shortest way | 图中两点之间最近的路径 |
| Mathematics | Draw random numbers | 在两个界限之间抽取数字，用于试验或游戏 |
| Mathematics | Compute percentage | 整体的一部分：Part / Total * 100 |
| Mathematics | Round number | 减少位数：round(Price, 2) |
| Mathematics | Compare numbers | 最大或最小：max(First, Second) |
| Physics | Compute motion | 根据受力计算物体的下一个位置和速度 |
| Physics | Compute circuit | 电路每个部分的电压和电流 |
| Physics | Trace light | 光穿过透镜和反射镜的路径 |
| Physics | Compute wave | 波在每个位置和时刻的高度 |
| Physics | Compute force | 质量乘以加速度：Mass * 9.81 |
| Physics | Compute energy | 运动物体的能量：0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | 作用在表面上的力：Force / Area |
| Physics | Convert temperature | 摄氏转华氏：Celsius * 9 / 5 + 32 |
| Biology | Read sequence | 读取 DNA、RNA 或蛋白质序列，例如 FASTA 文件 |
| Biology | Align sequences | 找出两个序列的共同之处 |
| Biology | Translate sequence | 把 DNA 变成 RNA，再变成蛋白质 |
| Biology | Count cells | 计数并测量图像中的细胞 |
| Biology | Compute growth | 根据增长和上限计算种群的下一个大小 |
| Biology | Record observation | 把所见内容及日期保存到表中 |
| Biology | Find sample | 查找符合条件的样本 |
| Biology | Compute concentration | 体积中的量：Mass / Volume |
| Communication | Send message | 通过加密连接向个人或群组发送消息 |
| Communication | Receive messages | 读取对话中的新消息 |
| Communication | Start call | 在用户允许麦克风和摄像头后呼叫某人 |
| Communication | Send file | 发送用户选择的文件，并显示进度 |
| Communication | Add contact | 把一个人添加到联系人表 |
| Communication | Find contact | 在联系人表中查找一个人 |
| Communication | Delete message | 删除所选的消息 |
| Communication | Invite by email | 打开邮件程序并附上邀请 |
| IoT | List serial ports | 计算机的串口和 USB 端口名称，每行一个 |
| IoT | Open serial port | 连接设备：Arduino、ESP32、GPS 接收器、秤、仪器 |
| IoT | Close serial port | 断开设备 |
| IoT | Send over serial | 向设备发送一行，例如 LED ON |
| IoT | Read serial line | 刚到达的行，或下一行 |
| IoT | Read sensor value | 从设备发送的内容中取一个数，例如 temp=21.5 |
| IoT | Send over MQTT | 通过 MQTT 服务器向联网设备发送消息 |
| IoT | Read from MQTT | 等待联网设备的下一条消息 |
| IoT | Record measurement | 把传感器的数值保存到表中 |
| IoT | Read last measurements | 读取已保存的数值 |
| IoT | Convert measurement | 原始值转为单位：Raw * 3.3 / 4095 |
| IoT | Call device | 询问有网址的设备 |
| IoT | Switch device | 通过 MQTT 服务器打开或关闭设备 |
| Maps | Read GPS position | 来自 GPS 接收器、一行文字或输入位置的纬度和经度 |
| Maps | Distance between points | 沿地球表面两个 GPS 位置之间的公里数 |
| Maps | Show on map | 在地图上标记一个位置并显示它 |
| Maps | Save place | 把位置及名称保存到表中 |
| Maps | Find places | 读取符合条件的已保存地点 |
| Maps | Delete place | 删除所选的地点 |
| Maps | Compute travel time | 行程的小时数：Distance / Speed |
| Maps | Convert distance | 公里转英里：Kilometers * 0.621371 |
| General | Show message | 通知用户 |
| General | Instruction | 任何其他步骤，用您自己的话描述 |

## 附录 D. 可选组件

| 语言 | 组件 | 许可证 |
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
| C# | QuestPDF | **付费**：商业许可，符合条件时可使用免费社区版 |
| C# | Telerik UI | **付费**：商业许可 |
| C# | DevExpress | **付费**：商业许可 |
| C# | Syncfusion | **付费**：商业许可，符合条件时可使用免费社区版 |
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
| TypeScript | AG Grid Enterprise | **付费**：商业许可 |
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

## 附录 E. 界面词语

界面词语的英文（与图片一致）及中文（在右上角选择中文时显示）。

| English | 中文 |
| --- | --- |
| ACTIONS | 操作 |
| ADD OR CHANGE | 添加或更改 |
| ADD READY-MADE SCREENS | 添加现成屏幕 |
| ADD TO PROJECT | 添加到项目 |
| ADD TO THE NEW PROJECT | 添加到新项目 |
| ADD TO THE PROJECT | 添加到项目 |
| AGENTS | 智能体 |
| AI | AI |
| ALL GROUPS | 所有组 |
| ANOTHER QUESTION | 另一个问题 |
| APPLICATIONS | 应用程序 |
| ASK AI TO FIX | 让 AI 修复 |
| Ask an AI for help | 向 AI 求助 |
| BACK | 上一步 |
| Biology | 生物 |
| BROWSE | 浏览 |
| CallPanel | 通话面板 |
| CANCEL | 取消 |
| CHECK | 检查 |
| CircuitEditor | 电路编辑器 |
| CODE AGENT | 代码智能体 |
| COLORS | 颜色 |
| CLAUDE TOOLS | CLAUDE 工具 |
| CLOSE | 关闭 |
| Communication | 通信 |
| ContactPicker | 联系人选择 |
| CONTENT | 内容 |
| ConversationList | 对话列表 |
| CREATE ITS SCREENS | 创建其屏幕 |
| CREATE PROJECT | 创建项目 |
| CREATE REST API SERVER | 创建 REST API 服务器 |
| CREATE THE FILE | 创建文件 |
| CREATE | 创建 |
| Dark blue | 深蓝 |
| Dark mode | 深色模式 |
| DATA | 数据 |
| DECLINE AND QUIT | 拒绝并退出 |
| DEFINITION | 定义 |
| DELETE FUNCTION | 删除函数 |
| DELETE LINK | 删除链接 |
| DELETE SCREEN | 删除屏幕 |
| DELETE THE TABLE | 删除表 |
| DELETE | 删除 |
| DESIGN | 设计 |
| DeviceSwitch | 设备开关 |
| DeviceTable | 设备表格 |
| DUPLICATE | 复制 |
| EASY | 轻松 |
| EASY ASSISTANCE | 轻松助手 |
| EquationEditor | 方程编辑器 |
| EXAMPLES | 示例 |
| EXECUTE | 执行 |
| EXPERT | 专家 |
| EXPORT DESIGN ONLY | 仅导出设计 |
| EXPORT | 导出 |
| FILE | 文件 |
| FINALIZE | 定稿 |
| FOLDER MISSING | 缺少文件夹 |
| FUNCTIONS | 函数 |
| GENERATE | 生成 |
| GeometryCanvas | 几何画板 |
| GO TO THE NEXT PAGE | 转到下一页 |
| GpsInput | GPS 输入框 |
| GraphCanvas | 图论画板 |
| I ACCEPT | 我接受 |
| IMPORT A PROGRAM | 导入程序 |
| Light blue | 浅蓝 |
| Light mode | 浅色模式 |
| MAKE SOMETHING ELSE HERE | 在这里再做点别的 |
| Maps | 地图 |
| NEW MODEL | 新建模型 |
| CARD | 卡片 |
| PUT IT IN THE FIELD | 放入输入框 |
| SensorGauge | 传感器仪表 |
| SerialConnection | 串口连接 |
| SerialMonitor | 串口监视器 |
| Show the links | 显示链接 |
| TRAIN AGAIN OR CHANGE | 再训练或修改 |
| PLUG IT IN A SCREEN | 放入屏幕 |
| TOOL OF THE AGENTS | 智能体的工具 |
| OPEN ITS PAGE | 打开其页面 |
| OPEN IT IN OLLAMA | 在 OLLAMA 打开 |
| VOTE | 投票 |
| Run the tests of the program first | 先运行程序的测试 |
| IMPORT A PROJECT | 导入项目 |
| IMPORT THIS EXAMPLE | 导入此示例 |
| IMPORT | 导入 |
| IN PROGRESS | 进行中 |
| INSTALL | 安装 |
| InstrumentDial | 仪表盘 |
| LAUNCH | 启动 |
| LEAVE FOR THE AGENT | 留给智能体 |
| LINKS | 链接 |
| LIST INSTALLED | 列出已安装 |
| LIVE PREVIEW | 实时预览 |
| LOCK | 锁定 |
| LOCKED | 已锁定 |
| Mathematics | 数学 |
| MessageBox | 消息框 |
| MessageList | 消息列表 |
| MicroscopeView | 显微镜视图 |
| MODELS | 模型 |
| NEW DATABASE | 新建数据库 |
| NEW FIELD | 新建字段 |
| NEW FUNCTION | 新建函数 |
| NEW INDEX | 新建索引 |
| NEW PROJECT | 新建项目 |
| NEW TABLE | 新建表 |
| NEW VERSION | 新版本 |
| NEXT | 下一步 |
| NO | 否 |
| NumberInput | 数字输入框 |
| OPEN EDITOR | 打开编辑器 |
| OPEN IN BROWSER | 在浏览器中打开 |
| OPEN WORKSPACE | 打开工作区 |
| OPEN | 打开 |
| OpticsBench | 光学台 |
| OscilloscopeView | 示波器 |
| PACKAGE | 安装包 |
| PALETTE | 工具板 |
| Physics | 物理 |
| PlateGrid | 孔板 |
| PopulationPlot | 种群曲线 |
| PresenceLight | 在线状态灯 |
| PROJECT | 项目 |
| PROJECTS | 项目 |
| PROPERTIES | 属性 |
| QuantityInput | 物理量输入框 |
| QUICK CREATION | 快速创建 |
| READ THE FILE | 读取文件 |
| REFRESH | 刷新 |
| REMOVE | 移除 |
| RENAME | 重命名 |
| ResultBox | 计算结果 |
| RUN | 运行 |
| RUNNING | 运行中 |
| SAVE | 保存 |
| SequenceAlignment | 序列比对 |
| SequenceEditor | 序列编辑器 |
| SIMPLE | 简单 |
| SOURCE FOLDER | 源文件夹 |
| SpeciesTree | 物种树 |
| SQL OF THE DESIGN | 设计的 SQL |
| SQL | SQL |
| START AGAIN | 重新开始 |
| START TRAINING | 开始训练 |
| START WITH THIS SCREEN | 从此屏幕开始 |
| STOP | 停止 |
| STRUCTURE | 结构 |
| SYNCHRONIZE | 同步 |
| TEST | 测试 |
| TrajectoryView | 轨迹图 |
| TRY THIS FUNCTION | 试用此功能 |
| TRY THIS SCREEN | 试用此屏幕 |
| TRY | 试用 |
| UNLOCK | 解锁 |
| UPDATE THE FILE | 更新文件 |
| VectorGrid | 向量表 |
| VIEW PAGE | 查看页面 |
| VIEW PROCESS | 查看流程 |
| VIEW SCREEN | 查看屏幕 |
| VIEW | 层级 |
| VIEWER | 查看器 |
| WHOLE DESIGN | 整个设计 |
| WIDE VIEW | 宽视图 |
| WORKING PROGRAM | 可运行程序 |
| WRITE THE PROGRAM | 编写程序 |
| WRITE WITH AI | 用 AI 编写 |
| YES | 是 |
| AiChat | AI 聊天 |
| AiModel | AI 模型 |
| AppBar | 应用栏 |
| ApprovalList | 审批列表 |
| AudioMixer | 混音器 |
| AuditLog | 审计日志 |
| BarcodeScanner | 扫码器 |
| BiometricLogin | 生物识别登录 |
| BottomTabs | 底部标签 |
| BudgetTable | 预算表 |
| Button | 按钮 |
| CalendarView | 日历 |
| CameraView | 相机 |
| Chart | 图表 |
| CheckBox | 复选框 |
| ColorPanel | 颜色面板 |
| ComboBox | 下拉列表 |
| Condition | 条件 |
| CurrencyConverter | 货币换算 |
| DataGrid | 表格 |
| DatePicker | 日期选择 |
| DialogueBox | 对话框 |
| DocumentList | 文档列表 |
| Drawer | 侧滑菜单 |
| EffectsPanel | 效果面板 |
| EmployeeTable | 员工表 |
| Equalizer | 均衡器 |
| Event | 事件 |
| ExportPanel | 导出面板 |
| FileDialog | 文件对话框 |
| FileViewer | 文件查看 |
| Finalize | 定稿 |
| FloatingButton | 悬浮按钮 |
| FormulaEditor | 公式编辑器 |
| FunctionPlot | 函数图 |
| GameCanvas | 游戏画布 |
| GameMenu | 游戏菜单 |
| GitHub repository | GitHub 仓库 |
| HealthBar | 生命条 |
| Heatmap | 热图 |
| Histogram | 直方图 |
| Hud | 游戏信息 |
| Image | 图像 |
| Instruction | 指令 |
| Inventory | 物品栏 |
| InvoiceEditor | 发票编辑器 |
| KpiTile | 指标卡 |
| Label | 标签 |
| LedgerTable | 账目表 |
| LevelMeter | 电平表 |
| LevelSelector | 关卡选择 |
| ListBox | 列表 |
| LoanCalculator | 贷款计算 |
| LoginForm | 登录表单 |
| Loop | 循环 |
| MCP server | MCP 服务器 |
| MapView | 地图 |
| MatrixGrid | 矩阵 |
| MediaBin | 素材库 |
| Menu | 菜单 |
| Minimap | 小地图 |
| MoleculeViewer | 分子查看器 |
| MotionSensor | 运动传感器 |
| Notification | 通知 |
| Objects of the project | 项目的对象 |
| Opened by | 打开方式 |
| Panel | 面板 |
| PasswordBox | 密码框 |
| PortfolioTable | 投资组合表 |
| PrintPreview | 打印预览 |
| ProgressBar | 进度条 |
| RadioButton | 单选按钮 |
| RecorderPanel | 录制面板 |
| RoleMatrix | 角色矩阵 |
| ScatterPlot | 散点图 |
| Scheduler | 定时器 |
| ScoreBoard | 排行榜 |
| SensorInput | 传感器输入 |
| SettingsForm | 设置表单 |
| ShareButton | 分享按钮 |
| SignatureBox | 签名框 |
| SimulationView | 仿真视图 |
| Slider | 滑块 |
| SpectrumPlot | 频谱图 |
| SpriteView | 精灵 |
| Start from | 起始于 |
| StatisticsPanel | 统计面板 |
| StatusBar | 状态栏 |
| StockTable | 库存表 |
| SubtitleEditor | 字幕编辑器 |
| SurfacePlot | 三维曲面 |
| SwipeList | 滑动列表 |
| Tabs | 选项卡 |
| Text | 文本 |
| TextArea | 多行文本 |
| TextBox | 文本框 |
| TextViewer | 文本查看 |
| TileMap | 图块地图 |
| Timeline | 时间线 |
| TransitionsPanel | 转场面板 |
| TreeView | 树形视图 |
| UnitConverter | 单位换算 |
| UserTable | 用户表 |
| VideoPlayer | 视频播放器 |
| VirtualJoystick | 虚拟摇杆 |
| WaveformView | 波形 |
| WebRequest | Web 请求 |
| What it does | 作用 |
| Working programs | 可运行程序 |

## 附录 F. 属性

每个对象除名称、文本和大小以外的属性。空属性由 Claude Code 决定。

| 对象 | PROPERTIES |
| --- | --- |
| 桌面应用的屏幕 | **Title** (标题), **Background color** (背景颜色), **Color theme** (颜色主题), **First screen** (第一个屏幕), **Sign-in required** (需要登录), **Role allowed** (允许的角色), **When it opens** (打开时), **The user can resize it** (用户可以调整大小), **Place at the opening** (打开时的位置), **Maximized at the opening** (打开时最大化), **Close button** (关闭按钮), **Icon** (图标), **Background image** (背景图片), **Smallest width** (最小宽度), **Smallest height** (最小高度), **Scroll bars when needed** (需要时显示滚动条), **When it closes** (关闭时), **Ask before losing changes** (丢失更改前询问), **Refresh every, in seconds** (刷新间隔（秒）), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
| 屏幕之间的链接 | **How it opens** (打开方式), **Close the first screen** (关闭第一个屏幕), **The user can go back** (用户可以返回), **Transition** (过渡), **Values to pass, one per line** (要传递的值，每行一个), **Only when** (仅当), **Question before the action** (操作前的提问), **Keyboard shortcut** (键盘快捷键), **Role allowed** (允许的角色), **Duration of the transition in milliseconds** (过渡时长（毫秒）), **Values to bring back, one per line** (要带回的值，每行一个), **Load the second screen in advance** (预先加载第二个屏幕), **Message when it is refused** (被拒绝时的消息), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
| 所有插件 | **Font size** (字号), **Bold** (粗体), **Alignment** (对齐), **Text color** (文字颜色), **Background color** (背景颜色), **When the window grows** (窗口变大时), **Visible** (可见), **Enabled** (启用), **Tooltip** (工具提示), **Tab order** (Tab 顺序), **Font** (字体), **Italic** (斜体), **Border color** (边框颜色), **Border thickness** (边框粗细), **Rounded corners** (圆角), **Opacity in percent** (不透明度（百分比）), **Inner margin** (内边距), **Pointer** (指针), **Visible only when** (仅在以下情况可见), **Enabled only when** (仅在以下情况启用), **Message when the value is refused** (值被拒绝时的消息), **Keep the value for the next start** (保留该值供下次启动使用), **Name for screen readers** (供屏幕阅读器使用的名称), **Identifier for the tests** (供测试使用的标识符), **Remarks for the developer** (给开发者的备注) |
| Label<br>标签 | **Data shown** (显示的数据), **On several lines** (多行显示) |
| Button<br>按钮 | **Question before the action** (操作前的提问), **Keyboard shortcut** (键盘快捷键), **Started by Enter** (按回车启动), **Role allowed** (允许的角色) |
| TextBox<br>文本框 | **Data shown** (显示的数据), **Value at the start** (初始值), **Hint in the empty field** (空字段中的提示), **Required** (必填), **Read only** (只读), **Maximum length** (最大长度), **Format to check** (要检查的格式) |
| PasswordBox<br>密码框 | **Hint in the empty field** (空字段中的提示), **Required** (必填), **Minimum length** (最小长度) |
| TextArea<br>多行文本 | **Data shown** (显示的数据), **Value at the start** (初始值), **Hint in the empty field** (空字段中的提示), **Required** (必填), **Read only** (只读), **Maximum length** (最大长度) |
| CheckBox<br>复选框 | **Data shown** (显示的数据), **Checked at the start** (初始为选中) |
| RadioButton<br>单选按钮 | **Data shown** (显示的数据), **Checked at the start** (初始为选中), **Group** (组) |
| ComboBox<br>下拉列表 | **Data shown** (显示的数据), **Table** (表), **Items, one per line** (项目，每行一个), **Value at the start** (初始值), **Required** (必填), **Other values allowed** (允许其他值) |
| ListBox<br>列表 | **Table** (表), **Items, one per line** (项目，每行一个), **Several choices** (可多选) |
| DataGrid<br>表格 | **Table** (表), **Columns, one per line** (列，每行一个), **Sort by column** (按列排序), **Filter** (筛选), **Read only** (只读), **Several choices** (可多选), **Rows per page** (每页行数) |
| TreeView<br>树形视图 | **Table** (表), **Items, one per line** (项目，每行一个), **Several choices** (可多选) |
| DatePicker<br>日期选择 | **Data shown** (显示的数据), **Required** (必填), **First date** (最早日期), **Last date** (最晚日期) |
| Slider<br>滑块 | **Data shown** (显示的数据), **Minimum** (最小值), **Maximum** (最大值), **Value at the start** (初始值), **Step size** (步长) |
| ProgressBar<br>进度条 | **Data shown** (显示的数据), **Minimum** (最小值), **Maximum** (最大值), **Value at the start** (初始值) |
| Image<br>图像 | **File** (文件), **Size of the image** (图像大小), **Description for screen readers** (供屏幕阅读器使用的说明) |
| Chart<br>图表 | **Table** (表), **Kind of chart** (图表类型), **Horizontal axis** (横轴), **Vertical axis** (纵轴), **Legend** (图例), **Refresh every, in seconds** (刷新间隔（秒）) |
| TextViewer<br>文本查看 | **Data shown** (显示的数据), **Copy button** (复制按钮) |
| Tabs<br>选项卡 | **Items, one per line** (项目，每行一个) |
| FileViewer<br>文件查看 | **File extensions allowed** (允许的文件扩展名) |
| Scheduler<br>定时器 | **Repeat every, in seconds** (重复间隔（秒）), **Start with the program** (随程序启动) |
| WebRequest<br>Web 请求 | **Method** (方法), **Address** (地址), **Headers, one per line** (标头，每行一个), **Time limit in seconds** (时间限制（秒）) |
| AiModel<br>AI 模型 | **Model** (模型), **Instructions** (说明), **Time limit in seconds** (时间限制（秒）) |
| AiChat<br>AI 聊天 | **Model** (模型), **Instructions** (说明), **Keep the conversation** (保留对话) |
| Finance<br>金融 | **Table** (表), **Read only** (只读), **Currency** (货币), **Decimals** (小数位数) |
| Science<br>科学 | **Table** (表), **Unit** (单位), **Decimals** (小数位数), **Horizontal axis** (横轴), **Vertical axis** (纵轴), **Refresh every, in seconds** (刷新间隔（秒）) |
| Administration<br>行政 | **Table** (表), **Read only** (只读), **Role allowed** (允许的角色), **Refresh every, in seconds** (刷新间隔（秒）) |
| Video and audio<br>视频和音频 | **File** (文件), **Start with the program** (随程序启动), **Repeat** (重复), **Volume in percent** (音量百分比) |
| Games<br>游戏 | **File** (文件), **Frames per second** (每秒帧数) |
| SensorGauge<br>传感器仪表 | **Data shown** (显示的数据), **Minimum** (最小值), **Maximum** (最大值), **Value at the start** (初始值) |
| DeviceSwitch<br>设备开关 | **Data shown** (显示的数据), **Checked at the start** (初始为选中) |
| DeviceTable<br>设备表格 | **Table** (表), **Columns, one per line** (列，每行一个), **Sort by column** (按列排序), **Filter** (筛选), **Read only** (只读), **Several choices** (可多选), **Rows per page** (每页行数) |
| SerialConnection<br>串口连接 | **Speed in bauds** (波特率), **Role allowed** (允许的角色) |
| MapView<br>地图 | **Table** (表), **Latitude field** (纬度字段), **Longitude field** (经度字段), **Name field** (名称字段), **Position at the start** (起始位置), **Line between the points** (点之间的连线), **Map background** (地图背景), **Address of another background** (其他背景的地址) |
| GpsInput<br>GPS 输入框 | **Data shown** (显示的数据), **Value at the start** (初始值), **Hint in the empty field** (空字段中的提示), **Required** (必填), **Read only** (只读) |
| Menu<br>菜单 | **Items, one per line** (项目，每行一个) |
| FileDialog<br>文件对话框 | **File extensions allowed** (允许的文件扩展名), **Several files** (多个文件) |
| Link<br>链接 | **Address** (地址), **Open in a new tab** (在新标签页中打开) |
| NavBar<br>导航栏 | **Items, one per line** (项目，每行一个) |
| Form<br>表单 | **Table** (表), **Question before the action** (操作前的提问) |
| FileUpload<br>文件上传 | **File extensions allowed** (允许的文件扩展名), **Several files** (多个文件), **Maximum size in MB** (最大大小（MB）), **Required** (必填) |
| Mobile<br>移动 | **Message when the permission is asked** (请求权限时的消息) |
| Web API 的请求 | **Sign-in required** (需要登录), **Role allowed** (允许的角色), **Request body** (请求正文), **Response** (响应), **Success code** (成功代码), **Requests per minute** (每分钟请求数), **Keep the answer, in seconds** (保留响应（秒）), **Time limit in seconds** (时间限制（秒）), **Format of the answer** (响应格式), **Error answers** (错误响应), **Query parameters, one per line** (查询参数，每行一个), **Maximum size in MB** (最大大小（MB）), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
| 函数 | **When it runs** (何时运行), **Repeat every, in seconds** (重复间隔（秒）), **In the background** (在后台), **Parameters, one per line** (参数，每行一个), **Result** (结果), **Message when it fails** (失败时的消息), **Time limit in seconds** (时间限制（秒）), **Role allowed** (允许的角色), **Only one at a time** (一次只运行一个), **The user can stop it** (用户可以停止它), **Undo everything when it fails** (失败时全部撤销), **Example of a call and its result** (调用示例及其结果), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
| 所有步骤 | **Keep the result as** (将结果保存为), **If it fails** (如果失败), **Number of tries** (尝试次数), **Active** (有效), **Only when** (仅当), **Wait before, in milliseconds** (事先等待（毫秒）), **Message when it fails** (失败时的消息), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
| Read value<br>读取值 | **Required** (必填) |
| Set value<br>设置值 | **Value** (值) |
| Open screen<br>打开屏幕 | **Values to pass, one per line** (要传递的值，每行一个) |
| Read data<br>读取数据 | **Table** (表), **Condition** (条件), **Sort by** (排序依据), **Maximum number of rows** (最大行数) |
| Write data<br>写入数据 | **Table** (表), **What to write** (写入内容), **Values to pass, one per line** (要传递的值，每行一个) |
| Delete data<br>删除数据 | **Table** (表), **Condition** (条件), **Question before the action** (操作前的提问) |
| Condition<br>条件 | **Condition** (条件) |
| Loop<br>循环 | **For each** (对于每个), **Number of times** (次数), **Stop when** (停止条件) |
| Calculate<br>计算 | **Formula** (公式), **Decimals** (小数位数) |
| Call API<br>调用 API | **Method** (方法), **Address** (地址), **Headers, one per line** (标头，每行一个), **Request body** (请求正文), **Time limit in seconds** (时间限制（秒）) |
| Ask model<br>询问模型 | **Question** (问题), **Time limit in seconds** (时间限制（秒）) |
| Run agent<br>运行智能体 | **Question** (问题), **Time limit in seconds** (时间限制（秒）) |
| Check permission<br>检查权限 | **Role allowed** (允许的角色) |
| Send email<br>发送邮件 | **To** (收件人), **Subject** (主题), **Question before the action** (操作前的提问) |
| Schedule task<br>安排任务 | **Repeat every, in seconds** (重复间隔（秒）) |
| Compose email | **To** (收件人), **Subject** (主题) |
| Open serial port<br>打开串口 | **Port name** (端口名称), **Speed in bauds** (波特率) |
| Send over serial<br>通过串口发送 | **Text to send** (要发送的文本) |
| Read serial line<br>读取串口行 | **Time limit in seconds** (时间限制（秒）) |
| Read sensor value<br>读取传感器数值 | **Name of the value** (数值的名称), **Time limit in seconds** (时间限制（秒）) |
| Send over MQTT<br>通过 MQTT 发送 | **Address** (地址), **Topic** (主题), **Text to send** (要发送的文本), **User name** (用户名), **Environment variable of the password** (密码的环境变量), **Time limit in seconds** (时间限制（秒）) |
| Read from MQTT<br>从 MQTT 读取 | **Address** (地址), **Topic** (主题), **User name** (用户名), **Environment variable of the password** (密码的环境变量), **Time limit in seconds** (时间限制（秒）) |
| Read GPS position<br>读取 GPS 位置 | **Time limit in seconds** (时间限制（秒）) |
| Distance between points<br>两点之间的距离 | **From** (从), **To** (收件人) |
| Show on map<br>在地图上显示 | **Position** (位置) |
| Show message<br>显示消息 | **Message** (消息), **Kind of message** (消息类型) |
| 步骤之间的链接 | **Followed when** (何时沿此链接), **Condition** (条件), **Priority** (优先级), **Wait in milliseconds** (等待（毫秒）), **Values to pass, one per line** (要传递的值，每行一个), **Active** (有效), **Remarks for the developer** (给开发者的备注) |
| 文件 | **Back up** (备份), **Copies to keep** (保留的副本数), **Separator** (分隔符), **Read only** (只读), **Create the tables** (创建表), **First rows to add** (要添加的首批行), **Text encoding** (文本编码), **Encrypted file** (加密文件), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
| 数据库服务器 | **Port** (端口), **Schema** (架构), **User name** (用户名), **Environment variable of the password** (密码的环境变量), **Encrypted connection** (加密连接), **Maximum number of connections** (最大连接数), **Time limit in seconds** (时间限制（秒）), **Read only** (只读), **Create the tables** (创建表), **First rows to add** (要添加的首批行), **Text encoding** (文本编码), **Encrypted file** (加密文件), **Write in the log** (写入日志), **Remarks for the developer** (给开发者的备注) |
