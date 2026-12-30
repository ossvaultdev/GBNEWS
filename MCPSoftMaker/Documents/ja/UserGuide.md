# MCPSoftMaker：ユーザーガイド

[English](../UserGuide.md) | [Français](../fr/UserGuide.md) | [Deutsch](../de/UserGuide.md) | [Italiano](../it/UserGuide.md) | [Español](../es/UserGuide.md) | [Português](../pt/UserGuide.md) | [中文](../zh/UserGuide.md) | **日本語** | [العربية](../ar/UserGuide.md) | [Русский](../ru/UserGuide.md) | [हिन्दी](../hi/UserGuide.md)

> 英語のインターフェースと英語のドキュメントが正式版です。翻訳は Claude が作成したもので、母語話者による確認は受けていません。

MCPSoftMaker をインストールし、プログラムを作成、実行、共有、利用する方法を順を追って説明します。各ページ、オプション、形式の説明は、[リファレンスガイド](Guide.md)をお読みください。

![プロジェクトの DESIGN ページ](design.png)

*ワークスペース：プロジェクト、デザインのツリー、パレット、描いた画面、プロパティ。*

## 1. できること

MCPSoftMaker は、自分でコードを書かずにプログラムを作るためのものです。画面、リンク、関数をビジュアル画面で描きます。その後、Claude Code がディスク上の実際のプロジェクトにソースコードを書きます。このプロジェクトは、実行、テスト、変更、公開ができます。

プログラムが管理するものを書き、書きながら画面を見て、試し、RUN をクリックします。C# のフレームワークでは MCPSoftMaker が自分でソースコードを書きます。残りやさらに先は、Claude Code またはあなたが書けます。

| したいこと | 読む章 |
| --- | --- |
| プログラムをインストールする | 第 2 章 |
| 5 分でプログラムが動くところを見る | 第 3 章 |
| 自分のプログラムを作る | 第 4 章から第 7 章 |
| プロジェクトを保存、コピー、共有する | 第 8 章 |
| 完成したプログラムを毎日使う | 第 9 章 |
| Claude との会話から作業する | 第 10 章 |
| 問題を解決する | 第 12 章 |

## 2. インストール

### 2.1 必要なもの

| ツール | 用途 | ターミナルでの確認 |
| --- | --- | --- |
| Windows 10 または 11、グラフィカルデスクトップのある Linux、または macOS | MCPSoftMaker |  |
| .NET 11 SDK、https://dotnet.microsoft.com | C# プロジェクト | `dotnet --version` |
| Git、https://git-scm.com | 各プロジェクトの履歴 | `git --version` |
| Claude Code またはその Visual Studio Code 拡張機能（サインイン済み） | プログラムの作成。完成済みのサンプルには不要です | `claude --version` |

言語ごとに専用のツールが必要です。使うものだけをインストールしてください：

| 言語 | インストールするもの |
| --- | --- |
| C# | 追加は不要です。コンピューターで .NET MAUI を使う場合は、管理者として一度だけ実行します：`dotnet workload install maui-windows` |
| Python | Python 3（https://www.python.org ） |
| TypeScript または JavaScript | Node.js（https://nodejs.org ） |
| Java | Java JDK と Maven、https://maven.apache.org |
| Rust | https://rustup.rs から Rust。Windows では、インストーラーが Visual Studio の C++ ツールも提案するので、同意してください |
| Android application | Android Studio（Java と Android SDK が含まれます） |
| Local language models | Ollama、https://ollama.com |

**自分でインストールする必要はありません。** **NEW PROJECT** または **RUN** の一覧で不足している言語を選ぶと、不足しているもの、提供元、おおよそのダウンロード量、正確なコマンドを示すウィンドウが開きます。インストールするには **INSTALL NOW** を、インストールせずに続けるには **NOT NOW** をクリックします。**CREATE PROJECT** と **RUN** はこれまでどおり動き、**RUN** はもう一度提案します。

![INSTALL NOW](../images/language-setup.png)

*始まる前に、インストールされるものがウィンドウに表示されます。*

MCPSoftMaker は Windows では winget、Mac では Homebrew、Linux ではシステムのパッケージマネージャーを使います。システムが許可やパスワードを求めることがあります。このツールがない場合は、**WEBSITE** で提供元のページが開きます。Microsoft の C++ ツールは大きく、約 2.5 GB です。Android Studio はこのウィンドウではインストールされません。

コンピューターごとに一度、Git に自分の情報を設定します：

```
git config --global user.name "Your name"
git config --global user.email "you@example.com"
```

### 2.2 プログラムを入手する

[Installation](../../Installation) フォルダーからお使いのシステムのインストーラーをダウンロードし、[インストールガイド](Installation.md)に従います。ソースコードは非公開のリポジトリにあります。

**デモとライセンスキー。** これらのインストーラーには MCPSoftMaker の通常版が入っています。ライセンスキーがない場合はデモとして動作し、全機能を 10 分間使えます。その後、再び起動するまで 10 分待ちます。ウィンドウを閉じても 10 分は進み続け、MCP サーバーも同じ時間を共有します。プロジェクトは保存され、作成したプログラムに時間制限はありません。起動時にライセンスキーを入力すると、時間制限はなくなります。以前のプログラム「MCPSoftMaker Demo」がある場合は、アンインストールしてください。プロジェクトは残ります。

### 2.3 アイコン付きでインストールする

MCPSoftMaker をインストールしたら、アイコンから起動します：

| システム | アイコン | プログラムのフォルダー |
| --- | --- | --- |
| Windows | デスクトップ | `%LOCALAPPDATA%\Programs\MCPSoftMaker` |
| Linux とその他の Unix | アプリケーションのメニュー。ターミナルでは `~/.local/opt/mcpsoftmaker/MCPSoftMaker` | `~/.local/opt/mcpsoftmaker` |
| macOS | ホームフォルダーの「アプリケーション」フォルダー | `~/Applications/MCPSoftMaker.app` |

### 2.4 言語を選ぶ

ウィンドウ右上のリストを開きます：英語、フランス語、ドイツ語、イタリア語、スペイン語、ポルトガル語、中国語、日本語、アラビア語、ロシア語、ヒンディー語。インターフェース全体がすぐに切り替わり、選択は次回も保持されます。

あなたが書いた内容、サンプル、設計は変わりません。ドキュメントでは、画像と同じくインターフェースの用語を英語で示します。翻訳された各[リファレンスガイド](Guide.md)の付録 E に、その言語の用語があります。

言語リストの横にある小さな絵（太陽、月、雲、星）のボタンで、ウィンドウの 4 つのテーマを開きます：**Light mode**（ライト）、**Dark mode**（ダーク）、**Light blue**（水色）、**Dark blue**（紺色）。この選択も保存されます。

![DESIGN](../images/design-sky.png)

*Light blue テーマ。*

![DESIGN](../images/design-night.png)

*Dark blue テーマ。*

### 2.5 Claude Code に接続する

これは任意です。接続すると、会話からデザインを作成、変更できます（第 10 章）。

**Claude Code** にチェックが付いていれば、インストーラーが行います。自分で行うには：

```

# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/bin/mcpsoftmaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

Claude Code を再起動し、「MCPSoftMaker を開いて」と頼みます。

### 2.6 更新

MCPSoftMaker と、それを使用中の Claude Code セッションを閉じてから、新しいバージョンをインストールします。

プロジェクトはそのまま残ります。以前のバージョンのデータベースは、最初の起動時に自動的に更新されます。

### 2.7 アンインストール

1. インストーラーを起動して **アンインストール** をクリックします。プログラム、アイコン、MCP サーバーが削除されます。
2. プロジェクトの一覧、デザイン、ファイナライズしたプログラムも削除するには、データフォルダー（Windows では `%LOCALAPPDATA%\MCPSoftMaker`、Linux では `~/.local/share/MCPSoftMaker`、macOS では `~/Library/Application Support/MCPSoftMaker`）を削除します。プロジェクトのフォルダーは別の場所にあり、残ります。

## 3. 最初のステップ：5 分でサンプルを実行する

![EXAMPLES ページ](../images/examples.png)

*サンプルの一覧。それぞれの使い方と内容が表示されます。*

1. 左側の **EXAMPLES** をクリックします。
2. 最初のリストで **Working programs** を選び、次に **ContactsApi** を選びます。右側にサンプルの説明が表示されます。
3. 名前をそのまま使うか自分の名前を入力し、ローカルフォルダー（**local folder**）を選んで **IMPORT THIS EXAMPLE** をクリックします。その中にプロジェクト専用のフォルダーが作られます。
4. プロジェクトのワークスペースが開きます。黒いバーの **RUN** をクリックし、次に **RUN** ボタンをクリックします。
5. 最初のビルドは少し時間がかかります。サーバーの準備ができると **OPEN IN BROWSER** が表示されるので、クリックします。
6. 終わったら **STOP** をクリックします。

サンプルは 77 個あります：

- **WORKING PROGRAM**（30 個）：コードとテストが含まれています。Claude アカウントは不要です。
- **DESIGN**（47 個）：画面、リンク、関数、データが描かれており、プロジェクトは空の最初の画面から始まります。デザインを自由に変更し、Claude Code にプログラムを書かせてください（第 6 章）。

**DESIGN** の例は構造であり、完成したプログラムではありません。取り込んだ後、**CODE AGENT** を開き、**WHOLE DESIGN**、**GENERATE** の順にクリックすると、完成したプログラムになります。MCPSoftMaker がこれをお知らせします。

![ブラウザーで開いた 2 つのサンプル](../images/example-sites.png)

*完成済みの 2 つのサンプル：PollSite（C#、Blazor）と QuizSite（Python、FastAPI）。*

最初におすすめのサンプル：

| サンプル | 学べること |
| --- | --- |
| Calculator, TaskList, TextEditor | 小さなデスクトッププログラムの構成 |
| NotesSite, Guestbook | データを保存する Web サイト |
| ContactsApi, WeatherStationApi | Web API とそのテスト |
| InventoryAdmin | 管理ページのあるサイト。最初にアカウントを作成してください。手順はサンプルの説明にあります |
| PointOfSale | 2 つの経路を持つ条件を含む完全なデザイン |
| DocumentAssistant, ResearchTeam | プログラム内の AI エージェント |

[サンプルの一覧](../../Examples/README.md)にすべての説明があります（英語）。

## 4. 自分のプロジェクトを作成する

![NEW PROJECT ページ](../images/new-project.png)

*NEW PROJECT：名前、場所、技術、オプション。*

1. **NEW PROJECT** をクリックします。
2. 名前（**name**）を入力します：2 ～ 50 文字の英字、数字、"-" または "_" で、英字から始めます。
3. 説明（**description**）を 1、2 文で書きます。Claude Code が読むので、誰が何のためにプログラムを使うのかを書いてください。
4. ローカルフォルダー（**local folder**）を選びます。MCPSoftMaker は、すでに何か入っているプロジェクトフォルダーを拒否するため、既存のファイルが上書きされることはありません。
5. GitHub リポジトリ（**GitHub repository**）は任意です。すでに存在している必要があり、空のものが望ましいです。
6. 言語（**language**）、プロジェクトの種類（**type of project**）、フレームワーク（**framework**）を選びます。
7. 必要なオプションにチェックを入れ、**CREATE PROJECT** をクリックします。

プロジェクトは、すでに起動できる小さなプログラムです。すぐに確認できます：**RUN** をクリックしてください。

### EASY、SIMPLE または EXPERT

![SIMPLE 表示](../images/new-project-simple.png)

*SIMPLE 表示の NEW PROJECT。*

ウィンドウ右上の 3 つのボタンで表示を選びます：

- **EASY**（かんたん）：プログラムを作ったことがない人のための表示。NEW PROJECT では、名前、プログラムが管理するもの、種類だけを尋ねます。その後は各ページが自分の役割をやさしい言葉で説明し、**EASY ASSISTANCE** ボタンを表示します。
- **SIMPLE**：初回起動時の表示。名前、説明、フォルダー、言語、種類、保存先だけを尋ね、DESIGN、LINKS、DATA、CODE AGENT、RUN の 5 ページがあります。残りは MCPSoftMaker が選びます。
- **EXPERT**：すべての選択肢とすべてのページ。このガイドはこの表示を説明します。

いつでも切り替えられます。何も失われず、選択は次回も保持されます。フレームワークやコンポーネントの上にポインターを 2 秒置くと、その用途が読めます。GitHub の選択肢は最初はオフです。プロジェクトが GitHub にあるときにオンにしてください。

### EASY ASSISTANCE

**EASY ASSISTANCE**（かんたんアシスト）ボタンは、開いているページで一緒に作るアシスタントを開きます。質問は 1 つずつです。DESIGN、LINKS、FUNCTIONS、DATA、MODELS、AGENTS、CLAUDE TOOLS、CODE AGENT、RUN の 9 ページにあります。ボタンは EASY の表示にだけ現れます。

![EASY](../images/easy.png)

*EASY 表示：ページが自分の役割を説明します。*

1. **EASY ASSISTANCE** をクリックし、したいことを選びます。まだ選べない項目には、足りないものが表示されます。
2. 質問に答えるか、例をクリックして書き換え、**NEXT** をクリックします。**BACK** で前の質問に戻ります。
3. まとめを読み、右下のボタンをクリックします。このクリックまで、プロジェクトは何も変わりません。
4. 次のページへ進むには **GO TO THE NEXT PAGE**、このページで続けるには **MAKE SOMETHING ELSE HERE** をクリックします。

![EASY ASSISTANCE](../images/easy-assistance.png)

*EASY ASSISTANCE：質問、例、AI の助け。*

右側の **Ask an AI for help** は、ページについての質問に答えます。アシスタントは、このコンピューターで見つかった AI（コードエージェントまたは Ollama のモデル）を使います。AI に渡されるのは、ページとプログラムの説明、画面とテーブルの名前、あなたの回答で、AI は何も変更しません。**PUT IT IN THE FIELD**（欄に入れる）で、提案を回答に入れます。このコンピューターに AI がないときは、ブラウザーの AI に貼り付けられるように質問がコピーされます。AI がなくてもアシスタントは使えます。

### クイック作成

**What does the program manage?** に、1 行に 1 つずつ、続けてそのフィールドを書くか、一覧から例を選びます。右側にすぐ画面が表示されます：

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker は名前から型とリンクを推測します：*Date* は日付、*Orders* の *Customer* は *Customers* を指します。`Grade real` のように、名前の後に型を書けます。テーブル、メニュー、各テーブルの一覧とフォーム、検索・保存・削除の機能を作成し、Web API ではルートを作成します。既存のプロジェクトでは **DESIGN** の **QUICK CREATION** を使います。

### どの種類とフレームワークを選ぶか

| 作りたいもの | 選ぶもの |
| --- | --- |
| Windows、Linux、Mac 用のプログラム | GUI application, C#, Avalonia |
| Windows 用のプログラム | GUI application, C#, WPF or Windows Forms |
| 1 つの小さなファイルで動く高速なプログラム | Rust のグラフィカルアプリ、Web サーバー、Web API |
| Python の簡単なプログラム | GUI application, Python, Tkinter |
| JavaScript をほとんど使わない Web サイト | Web server, C# Razor Pages, or Python Django |
| 再読み込みせずに変化するページ | Web server, Blazor or React |
| 他のプログラムのためのサービス | Web API, ASP.NET Core Minimal API or FastAPI |
| どのスマートフォンでも使え、ストアが不要なアプリ | Mobile application, C#, Blazor WebAssembly |
| Android と iPhone 用のアプリ | Mobile application, Avalonia, .NET MAUI or Expo |

### オプション

| オプション | チェックを入れる場合 |
| --- | --- |
| Automated tests<br>自動テスト | できれば常に。RUN と FINALIZE がプログラムの確認に使います |
| Build on GitHub at each push<br>プッシュのたびに GitHub でビルド | プロジェクトが GitHub にある |
| Dockerfile | Web サーバーをコンテナーで公開する |
| REST API server in C#<br>C# の REST API サーバー | 他のプログラムやスマートフォンからモデルやエージェントを使う必要がある |
| Ready-made screens<br>既製の画面 | 科学、管理業務、金融、動画と音声、ゲームのいずれかの分野が合っている |
| AI agents, Claude Code tools<br>AI エージェント、Claude Code ツール | 必要なものがすでに決まっている。どちらも後から追加できます |
| Security library<br>セキュリティライブラリ | プログラムが、データの暗号化、TCP での通信、または後量子暗号を必要とするとき |
| Obfuscate, Anti-tamper (C#)<br>難読化、改ざん防止（C#） | 完成した C# プログラムが、その文字列を隠し、デバッガーの下での実行を拒むべきとき |

## 5. プログラムを描く

作業中はすべて自動的に保存されます。保存ボタンはありません。

### 5.1 画面とプラグ：DESIGN

1. **PROJECT** ツリーで画面を選びます。
2. ボタンや表などのプラグを **PALETTE** から画面にドラッグします。ダブルクリックでも追加できます。パレットの上のリストで分野を選びます。
3. マウスまたは矢印キーで移動します。右下の四角をドラッグするとサイズを変更できます。**Delete** で削除します。
4. 右側で、わかりやすい名前（**name**）を付け（`Button7` ではなく `SaveButton`）、その動作（**what it does**）を 1 文で書きます。Claude Code はこの文に従います。
5. **ADD READY-MADE SCREENS** は、1 つの分野全体の画面を描きます。描いた後に変更できます。12 の分野それぞれに、少なくとも 10 組あります。

### 5.2 画面から画面へ：LINKS

![LINKS ページ](../images/links.png)

*LINKS：最初の画面が他の 3 つの画面を開きます。*

1. パレットから画面の種類をドラッグして、画面を追加します。
2. 画面のオレンジ色の点を別の画面までドラッグすると、リンクが作成されます。
3. リンクをクリックして名前を付け、それを開くボタンを選びます。

### 5.3 何が起こるか：FUNCTIONS

![FUNCTIONS ページ](../images/functions.png)

*FUNCTIONS：イベント、続いてステップ。条件には「yes」と「no」の 2 つの経路があります。*

1. **NEW FUNCTION** をクリックし、`SaveCustomer` などの名前を付けます。
2. パレットからステップをドラッグし、オレンジ色の点から次のステップへリンクします。
3. 各ステップについて、右側で使用するオブジェクトを選び、詳細を書きます。
4. **Condition** の後のリンクには `yes` と `no` という名前を付けます。
5. 合うステップがない場合は、**Instruction** を使い、自分の言葉で説明します。

描画の上のリストにはプロジェクトのすべての関数があり、**DELETE FUNCTION** で選んだ関数を削除します。DESIGN と LINKS にも、画面とリンクの同じリストがあります。

### 5.4 データ：DATA

![DATA ページ](../images/data.png)

*DATA：SQLite データベースとそのテーブル。*

保存先の種類を領域にドラッグし、1 行に 1 つずつテーブルを記述します：

```
Customers: Id integer, Name text, Email text, Active boolean
Orders: Id integer, CustomerId integer, Total real, Day date
```

型は integer（整数）、real（小数）、text（テキスト）、boolean（真偽値）、date（日付）です。**CREATE THE FILE** は、SQLite データベース、または JSON、CSV、XML ファイルを作成します。既存のファイルを置き換えることはありません。

テーブルのエディターはページの中央にあります：

| ボタン | 動作 |
| --- | --- |
| STRUCTURE | テーブルとそのフィールド。 |
| CONTENT | ファイルの行：読む、追加、変更、削除。 |
| SQL | テーブルを作るコマンドと、自分のコマンド。 |
| READ THE FILE | ファイルのテーブルを設計に取り込みます。 |
| UPDATE THE FILE | データベースを設計に合わせます。行は残り、先にコピーが作られます。 |
| WIDE VIEW | エディターの横のパネルを隠す、または表示します。 |

![行のエディター](../images/data-content.png)

*CONTENT：テーブルの行をその場で変更します。*

テーブルのテキストでは、フィールドの型の後に次の語を書けます：`key`（キー）、`required`（必須）、`unique`（一意）、値を付けた `default`、別のテーブルとそのフィールドを付けた `references`：

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

ここにも依頼にもパスワードを書かないでください。これらのテキストは暗号化されず、デザインはプロジェクトとともに GitHub に送られます。

プロジェクトは複数のデータベースを持てます：**NEW DATABASE** をクリックします。フィールドは別のデータベースのテーブルを指すことができ、`index` で始まる行はそのフィールドでの検索を速くします：

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

1 つのファイル内のリンクはデータベース自身が保証します。2 つのデータベース間のリンクはプログラムが確認します。**VIEWER** は、すべてのデータベース、テーブル、インデックス、リンクを描きます。**CREATE ITS SCREENS** は、まだ画面のないテーブルの一覧、フォーム、機能を作成します。

![VIEWER](../images/viewer.png)

*VIEWER：データベースのテーブルと、その間のリンク。*

### 5.5 モデルまたはエージェント

- **MODELS**：お使いのコンピューターで小さなモデルを訓練するウィザード（Scenario、Data、Train、Evaluate、Use）。テキスト生成、テキスト分類、質問と回答、数値の予測、テキストのグループ分けができます。Ollama のモデルや、Microsoft などの 24 個のマイクロモデルも使え、モデルの再訓練や、複数のモデルを 1 つにまとめることもできます。
- **Micro models**：Microsoft、Google、Meta、IBM などの小さなモデル 24 個の一覧です。普通のコンピューターで Ollama を使って動きます。**OPEN ITS PAGE** と **OPEN IT IN OLLAMA** でリンクが開きます。役割といくつかの例を与えると専門家になります。
- **TRAIN AGAIN OR CHANGE**：モデルは覚えたことを保ったまま新しいデータを学びます。結果では、同じデータで 2 つの版を比べます。
- **CARD**：各モデルには、ラベル、版、測定した品質、使い方があります。
- **PLUG IT IN A SCREEN** と **TOOL OF THE AGENTS**：モデルは、専用の画面を持つプラグ、またはプログラムのエージェントが呼び出すツールになります。
- **Combined model**：モデルを描画領域に置き、箱をつなぎます。回答は次のモデルに渡り、リンクの言葉が道を選び、**VOTE** は最も多い回答を残します。結果は 1 つのモデルです。
- **AGENTS** は AI エージェントを追加します。**Start from** で **Assistant** または **Researcher** を選び、指示と制限を変更してから追加します。

![MODELS](../images/combine.png)

*MODELS：複数のモデルを 1 つにまとめる。*

Claude エージェントは使用するたびに課金され、キーは変数 `ANTHROPIC_API_KEY` に設定します。Ollama エージェントはお使いのコンピューターで無料で動作します。

### 5.6 プロパティと操作

プロパティは Claude Code がコードを書く前の準備で、Claude Code はそれを守ります。プロパティの上の **ACTIONS** ボタンは、よくある作業を Claude Code なしですぐに行います。例：

| オブジェクト | PROPERTIES | ACTIONS |
| --- | --- | --- |
| 画面 | **Title** (タイトル), **Color theme** (配色テーマ), **First screen** (最初の画面), **Sign-in required** (サインインが必要) | **DUPLICATE** (複製), **ADD A SCREEN OPENED BY THIS ONE** (この画面が開く画面を追加), **WRITE THIS SCREEN WITH AI** (この画面を AI に書かせる) |
| プラグ | **Data shown** (表示するデータ), **Required** (必須), **Format to check** (確認する形式), **Text color** (文字の色), **Keyboard shortcut** (ショートカットキー) | **DUPLICATE** (複製), **CENTER** (中央に置く), **FULL WIDTH** (幅いっぱい), **ADD ITS FUNCTION** (関数を追加) |
| リンク | **How it opens** (開き方), **Transition** (切り替え効果), **Only when** (次の場合のみ) | **REVERSE** (逆にする), **ADD THE LINK BACK** (戻りのリンクを追加), **ADD THE BUTTON THAT OPENS IT** (これを開くボタンを追加) |
| 関数とステップ | **When it runs** (実行のタイミング), **Keep the result as** (結果の保存名), **If it fails** (失敗した場合), **Number of tries** (試行回数) | **DUPLICATE** (複製), **ADD THE NEXT STEP** (次のステップを追加), **INSERT A STEP** (ステップを挿入), **ARRANGE THE STEPS** (ステップを整理) |
| データ | **First rows to add** (最初に追加する行), **Back up** (バックアップ), **Encrypted connection** (暗号化接続) | **DUPLICATE** (複製) |

### 5.7 試して定義する

- 右下の **VIEW SCREEN**、**VIEW PAGE**、**VIEW PROCESS** でライブプレビューが開きます：ボタン、一覧、機能がメモリ内のサンプル行で動きます。ディスクには何も書かれず、プレビューは変更に従います。
- 下の **Start with** で、プログラムの最初の画面を選びます。**RUN** はそれを最初に開きます。
- ツリーの上の **VIEW** は、最初の画面からの階層を表示します：何が何を開くか、各部分の機能。
- 右下の **DEFINITION**、またはオブジェクトのダブルクリックや右クリックで、すべてのプロパティ、リンク、操作のウィンドウが開きます。
- **LINKS** のパネルは、プログラムの操作の一覧です：画面、操作を開始するもの、操作、開く画面。各リンクの小さなラベルにも同じ内容が出ます。
- 操作の上にポインターを 2 秒置くと説明が、既製の画面のセットの上では画像が見えます。
- 下の行は次のステップを提案し、それを行うボタンが付いています。

![DEFINITION](../images/definition.png)

![VIEW SCREEN](../images/preview.png)

*ライブプレビュー：コードを書く前にプログラムが動きます。*

### 5.8 色

DESIGN の **COLORS**（色）ボタンで、画面とウェブページの色を変えられます。SIMPLE でも EXPERT でも使えます。

- テーマを選びます：明るい、夜、海、森、夕焼け、ローズ、すみれ、砂、スレート、高コントラスト。
- または、背景、文字、ボタンの色を自分で選びます。**On every screen**（すべての画面）で、プログラム全体を一度に変えられます。
- プラグのプロパティには、そのプラグの文字の色（**Text color**）と背景の色（**Background color**）があります。**USE THESE COLORS EVERYWHERE** で、同じ種類のほかのプラグにも使えます。

![DESIGN](../images/colors.png)

*海の色を使った DESIGN。*

色を指定していない文字も読みやすいままです。MCPSoftMaker が背景に合わせて濃い色か明るい色を選びます。プレビューと、MCPSoftMaker が書くプログラムは同じ色を使います。

### 5.9 機器または地図

Arduino などの基板を USB で読み取るには：

1. DESIGN で **SerialConnection**、**SensorGauge**、**SerialMonitor** を置きます。または **ADD READY-MADE SCREENS** をクリックし、Science の**Sensor station** (センサーステーション)を選びます。
2. FUNCTIONS では、ステップ **Read sensor value** が名前の後の数値を取り出します：行 `temp=21.5` の `temp`。
3. **VIEW SCREEN** をクリックします。プレビューは模擬機器を使います。完成したプログラムでは、基板のポートか **Simulator** を選びます。

![VIEW SCREEN](../images/devices-preview.png)

*プレビューの例 SensorStation。模擬機器を使用。地図：© OpenStreetMap contributors。*

地図に場所を表示するには、緯度、経度、名前のある表を **MapView** に指定します。Administration の既製セット**Places on a map** (地図上の場所)がこれを行います。

![VIEW SCREEN](../images/map-preview.png)

*例 PlacesMap。地図：© OpenStreetMap contributors。*

## 6. Claude Code にプログラムを書かせる

![CODE AGENT ページ](../images/claude-code.png)

*CODE AGENT：依頼、続いて回答。*

1. **CODE AGENT** を開きます。
2. プログラム全体を依頼するには **WHOLE DESIGN** をクリックします。または、「関数 Checkout とそのテストを書いて」のような、より小さな依頼を書きます。
3. **GENERATE** をクリックします。Claude Code がデザインを読み、ファイルを書き、ビルドしてテストします。
4. 回答を読みます。動作しているものと残っているものが書かれています。
5. **RUN** を開いてプログラムを試します（第 7 章）。

アドバイス：

- 関数は一度に 1 つずつ依頼してください。結果を確認しやすく、費用も抑えられます。
- 期待することを伝えてください：「空の名前はメッセージを表示して拒否すること」。
- **STOP** は作業を終了します。すでに書かれたファイルは残ります。
- 公開する前にコードを読んでください。

Claude Code はプロジェクトのファイルを変更し、ビルド、テスト、パッケージのコマンドを実行できます。その他のコマンドは拒否されます。お使いの Claude アカウントとその制限が適用されます。

### エージェントを選ぶ

各ページの左にあるリスト **Agent that writes the code**（コードを書くエージェント）で選びます。いつでも変えられます。設計とコードはそのまま残り、次のエージェントが続きを書きます。

確認なしでどのコマンドも実行できる場合にしか動かないエージェントがあります。許可のチェックを入れるまで、MCPSoftMaker は起動しません。Git で元に戻せるプロジェクトでのみ許可してください。

ChatGPT、Le Chat、Claude、Gemini、Copilot、DeepSeek、Grok、Perplexity、Qwen、Kimi はウェブページとしても使えます。フォルダーは読めないため、MCPSoftMaker が依頼と設計をコピーします。それをページに貼り付け、回答のファイルをソースフォルダーに入れてください。

ほかのエージェントは、2026 年 12 月時点の開発元のドキュメントに従って起動します。今後変わる可能性があります。

エージェントの一覧とインストール方法は、[リファレンスガイド](Guide.md)の第 11 章にあります。

### Claude Code を使わない場合

C# のプロジェクトでは、**RUN** が起動前に設計からプログラムを書き、**WRITE THE PROGRAM** はいつでも書きます。AI もアカウントも不要です。Avalonia（コンピューターとモバイル）、WPF、Windows Forms、Razor Pages、MVC、Blazor Server、Minimal API、Controllers、FastEndpoints と、SQLite、JSON、CSV で使えます。

| フォルダー | 内容 |
| --- | --- |
| `src/<Name>/Designed` | MCPSoftMaker が書くもの：テーブル、画面、リンク、機能、ルート。設計を変更するたびに書き直します。ここであなたが変更したファイルはそのまま残ります |
| `src/<Name>/Custom` | あなたのもの：誰がサインインできるか、特別なプラグ、特別なステップ。一度だけ書かれ、その後は変更されません |
| `tests/<Name>.Tests/DesignTests.cs` | 設計のテスト |

ボタンの下の一覧は、仕上げる残りとそのファイルを示します。条件や計算は `Stock > 0` や `Price * Quantity` のような式でなければなりません：文章の場合はユーザーへの質問になります。サインインや役割が必要なものは、`AppRights.cs` に誰に権限があるかを書くまで閉じたままです。他の言語、.NET MAUI と Blazor WebAssembly、XML ファイルとデータベースサーバーには、Claude Code またはエディターを使ってください。

**Python でも。** Tkinter、Flask、Bottle、FastAPI（ページまたはルート）でも同じことができます。コンピューターの Python（3.10 以降）を使います。フォルダーは `app/designed` と `app/custom`、テストは `tests/test_designed.py` です。

プログラムは次のプロパティにも従います：**First rows to add**、**Value at the start**、**Started by Enter**、**Keyboard shortcut**。

## 7. 実行、テスト、ファイナライズ

![RUN ページ](../images/run.png)

*RUN：Web API のテストに合格しました。*

プロジェクトの最初の 1 分から、いつでも **RUN** を開けます。

| ボタン | 動作 |
| --- | --- |
| RUN | プログラムをビルドして起動します。初回は、Python または Node.js のプロジェクトのパッケージもプロジェクトフォルダー内にインストールします |
| TEST | 自動テストを実行します |
| STOP | プログラムを終了します。ウィンドウを閉じても同じです |
| PACKAGE | Windows、Linux、macOS 用のインストーラーを作ります |
| OPEN IN BROWSER | Web プログラムの準備ができると表示されます |
| ASK AI TO FIX | 失敗すると表示されます。出力の末尾を含む依頼を準備します。読んでから GENERATE をクリックしてください |

プロジェクトに REST API サーバーがある場合、**RUN** の左側のリストで起動するものを選びます。

プログラムの実行中は、そのワークスペースが開いたままになります。別のページを開く前に停止してください。

### ファイナライズ

プログラムの準備ができたら：

1. `1.0` などのバージョン（**version**）と、その新しい点を入力します。
2. **FINALIZE** をクリックします。最初にテストが実行され、1 つでも失敗するとファイナライズされません。
3. プログラムが **APPLICATIONS** に表示されます（第 9 章）。

難読化や改ざん防止を要求した場合、C# プログラムはここで堅牢化されます。文字列はコピー上で隠されるので、あなた自身のソースは決して変更されず、完成したプログラムはデバッガーの下での実行を拒み、自身のハッシュで封印されます。

スマートフォン用アプリはスマートフォンで動作するため、ファイナライズできません。PWA と、Avalonia モバイルアプリのコンピューター版は可能です。

### 同じプログラムを別の言語で

**RUN** の最初のリストには、同じ種類のプログラムを作るすべてのフレームワークがあり、プロジェクトのものが先頭です。たとえば C# のウィンドウなら **Python - Tkinter** を選び、**RUN** をクリックします。プログラムは `versions/<framework>` で書かれ、ビルドされ、起動します。設計とデータは同じで、最初のプログラムは変わりません。

![RUN](../images/run-language.png)

*RUN：同じ設計を Python で起動する準備ができたところ。*

MCPSoftMaker は、第 6 章のフレームワークを使い、C# と Python でプログラム全体を書きます。ほかのフレームワークでは最初のファイルを書き、**WRITE WITH AI** が依頼を準備します。**FINALIZE** はプロジェクトの言語だけが対象です。

### プログラムをほかの人に渡す：PACKAGE

**STOP** の右にある **PACKAGE** は、インストーラーを作ります。MCPSoftMaker のインストーラーと同じページを 11 の言語で表示します：インストール、修復、アンインストール。

![PACKAGE](../images/package.png)

*PACKAGE：システム、インストーラーの文章、署名。*

1. **WINDOWS**、**LINUX**、**MACOS**、またはすべてを選びます。
2. 名前、バージョン、発行者、同意が必要な告知、アイコンを確認します。
3. 証明書があれば署名を選び、**CREATE** をクリックします。**Run the tests of the program first** にチェックを入れない限り、テストは実行されません。インストール中もプログラムの起動時も、コンソールウィンドウは表示されません。C# のプログラムでは、**Encrypt the strings in the source code** にチェックを入れると、プログラムの文字列を暗号化します（AES-256-GCM）。コピーに対して行うため、元のソースコードは変わりません。定数、属性、補間文字列（`$"…"`）は読めるまま残ります。

| プログラム | システム | 利用者に必要なもの |
| --- | --- | --- |
| C# | Windows、Linux、macOS（WPF と Windows Forms は Windows のみ） | なし |
| Python | Windows、Linux、macOS | Python 3.10 以降。最初の起動時にパッケージ用のインターネット |
| Rust | お使いのコンピューターのシステム | なし |
| ほかの言語、電話 | なし | RUN で C# か Python を選びます。設計は同じです |

インストーラーとその `SHA256SUMS` は、プロジェクトの `dist/installers` か、選んだフォルダーにあります。あなたのデータ、`.env` ファイル、テストは含まれません。インストールしたプログラムはデータを利用者のフォルダーに保存し、アンインストールしても削除しません。インストーラーを作るには、Python のプログラムでも .NET SDK が必要です。

**署名。** Windows では、コンピューターの証明書（カードや SimplySign のようなオンラインサービスのものも可）または PFX ファイルで、プログラムとインストーラーにタイムスタンプ付きで署名します。パスワードは保存されません。Linux では、GnuPG がインストーラーの隣に署名を書きます。macOS の署名は Mac でのみ行えます。

## 8. プロジェクトを管理する

![PROJECTS ページ](../images/projects.png)

*PROJECTS：データベース内のすべてのプロジェクトとその状態。*

**PROJECTS** をクリックし、プロジェクトを選びます。検索ボックスでは、名前、グループ、フレームワーク、状態を検索できます。

| ボタン | 動作 | 行わないこと |
| --- | --- | --- |
| OPEN | ワークスペースを開きます。ダブルクリックでも開けます |  |
| DUPLICATE | デザインとファイルを、元のプロジェクトの隣の新しいフォルダーにコピーします | コピーには GitHub リポジトリがありません |
| RENAME | MCPSoftMaker での名前を変更します | フォルダーとコード内の名前は変わりません |
| EXPORT | デザインとソースコードを含む 1 つの `.softmaker` ファイルを作成します | 機密情報と Git が無視するファイルは含まれません |
| EXPORT DESIGN ONLY | ソースコードを含まない小さなファイルを作成します |  |
| REMOVE | ファイナライズしたプログラムとともに、プロジェクトをデータベースから削除します | プロジェクトのファイルと GitHub には影響しません |
| DELETE | 確認のあと、設計、プロジェクトのフォルダー、GitHub のリポジトリを完全に削除します | 元には戻せません。リポジトリの削除には、GitHub のサインインに `delete_repo` の権限が必要です。ない場合はリポジトリのページが開きます |

| 状態 | 意味 |
| --- | --- |
| IN PROGRESS | 作業中です |
| LOCKED | デザインを変更できません。UNLOCK はワークスペースにあります |
| FINALIZED 1.0 | このバージョンは APPLICATIONS にあります |
| FOLDER MISSING | フォルダーが移動または削除されました。デザインのエクスポートや、プロジェクトの削除は可能です |

### プロジェクトを他の人に渡す

1. プロジェクトを選び、**EXPORT** をクリックします。機密情報を含む可能性があるため除外されたファイルが、下部のバーに一覧表示されます。
2. `.softmaker` ファイルを送ります。
3. 受け取った人は **PROJECTS**、**IMPORT A PROJECT** をクリックし、ファイルを選んでから名前を決めます。

プロジェクトには、お使いのコンピューターで動作するコードが含まれています。信頼できる人のプロジェクトだけをインポートして実行し、フックや MCP サーバーが含まれていると下部のバーに表示されたときは **CLAUDE TOOLS** を確認してください。

### MCPSoftMaker の外で作ったプログラムを取り込む

1. **PROJECTS** で **IMPORT A PROGRAM** をクリックし、そのフォルダーを選びます。
2. MCPSoftMaker が言語とフレームワークを認識し、互換性があるかどうかを示します。フレームワークを確かめて確定します。
3. プログラムは新しいプロジェクトにコピーされます。コードは読み取られるだけで、実行されません。設計が埋まります。画面は **DESIGN**、リンクは **LINKS**、関数は **FUNCTIONS**、テーブルは **DATA**、モデルは **MODELS** に入ります。
4. 設計を確かめて変更します。その後、**CODE AGENT** の **WHOLE DESIGN** でエージェントに送ります。

認識されなかった部分はコードに残ります。**DESIGN** で描くか、エージェントに頼んでください。

### バックアップを作成する

大きな変更やプロジェクトの削除の前に **EXPORT** を使ってください。すべてを保存するには、MCPSoftMaker を閉じた状態でデータフォルダー（2.7 章）もコピーします。

## 9. アプリを使う

![APPLICATIONS ページ](../images/applications.png)

*APPLICATIONS：Web API が動作中です。*

**APPLICATIONS** をクリックします。ファイナライズした各プログラムのバージョン、メモ、最後に起動した日時が一覧に表示されます。

| ボタン | 動作 |
| --- | --- |
| LAUNCH | プログラムを起動します。ウィンドウのあるプログラムは単独で開き、MCPSoftMaker を閉じても開いたままです |
| STOP | プログラムを閉じます |
| OPEN IN BROWSER | Web プログラムのページを開きます |
| OPEN WORKSPACE | デザインに移動します |
| NEW VERSION | RUN を開きます。そこで FINALIZE がこのバージョンを置き換えます |
| REMOVE | 一覧から外します。プロジェクトは残ります |

- Web プログラムは、MCPSoftMaker を閉じると停止します。
- 2 つの C# または Rust の Web プログラムを同時に動かせます。2 つ目には自動的に別のポートが割り当てられます。
- C# または Rust のプログラムが自分のフォルダーに書いたファイルは、新しいバージョンをファイナライズしても残ります。**REMOVE** を使うと削除されます。
- Python、Node.js、Java のプログラムはプロジェクトのフォルダーから起動します。このフォルダーは移動しないでください。

## 10. Claude との会話から作業する

MCPSoftMaker を Claude Code に接続すると（第 2.5 章）、自分の言葉で依頼できます。開いているウィンドウには、各変更が 2 秒以内に表示されます。

| 依頼の例 | 起こること |
| --- | --- |
| 「MCPSoftMaker を開いて」 | ウィンドウが開きます |
| 「金融に関する MCPSoftMaker のサンプルはどれ？」 | Claude が一覧を読みます |
| 「サンプル BankApi を C:\Projects に MyBank という名前でインポートして」 | プロジェクトが作成されます |
| 「販売用のワークスペースを持つ Shop という WPF プロジェクトを作成して」 | プロジェクトとその画面が作成されます |
| 「顧客と注文の SQLite データベースを追加して」 | データが DATA に表示されます |
| 「Shop を ShopTest として複製して」、「Shop を D:\Backup\shop.softmaker にエクスポートして」 | プロジェクトがコピーまたはエクスポートされます |
| 「/softmaker work」（GBNEWS リポジトリ内） | LEAVE FOR THE AGENT で残した依頼を Claude が処理します |

## 11. プロジェクトを GitHub に送る

1. GitHub に空のリポジトリを作成します。
2. そのアドレスを **NEW PROJECT** に入力します。
3. **SYNCHRONIZE** をクリックします。自分の変更が記録され、GitHub の変更を受信してから、自分の変更が送信されます。リポジトリがない場合は、ローカルのバージョンだけが記録されます。

両方で同じ行が変更されていた場合、同期は取り消され、何も失われません。エディターで競合を解決してから、もう一度同期してください。

## 12. 問題を解決する

| メッセージまたは状況 | 解決方法 |
| --- | --- |
| Close MCPSoftMaker... before installing<br>インストール前に MCPSoftMaker を閉じてください... | ウィンドウと、それを使っている Claude Code のセッションを閉じます |
| Claude Code was not found<br>Claude Code が見つからない | Claude Code またはその Visual Studio Code 拡張機能をインストールし、サインインします |
| Python, npm, Maven or Rust was not found<br>Python、npm、Maven、Rust が見つからない | その言語のツールをインストールし（第 2.1 章）、MCPSoftMaker を再起動します |
| No example was found<br>サンプルが見つからない | もう一度インストールします。サンプルはプログラムの隣にコピーされます |
| The project folder is not empty<br>プロジェクトフォルダーが空ではない | 別の名前または別のフォルダーを選びます |
| A project is already named...<br>同じ名前のプロジェクトがすでにある... | 別の名前を選ぶか、PROJECTS で最初のプロジェクトの名前を変更します |
| The workspace is locked<br>ワークスペースがロックされている | ヘッダーの UNLOCK をクリックします |
| RUN: a port or an address is already in use<br>RUN：ポートまたはアドレスがすでに使われている | 別のプログラムが使っています。APPLICATIONS またはそのプログラムのウィンドウで停止します |
| RUN: the build fails<br>RUN：ビルドが失敗する | ASK AI TO FIX をクリックするか、エディターを開きます |
| A test fails, the application was not finalized<br>テストが失敗し、アプリがファイナライズされなかった | プログラムを修正してから、もう一度ファイナライズします |
| The previous version is still running<br>前のバージョンがまだ動作している | プログラムを閉じてから、もう一度ファイナライズします |
| The package is damaged, or was not exported by MCPSoftMaker<br>パッケージが壊れているか、MCPSoftMaker でエクスポートされたものではない | プロジェクトをもう一度エクスポートします。転送中にファイルが途切れた可能性があります |
| This package was made by a newer version<br>このパッケージは新しいバージョンで作成された | MCPSoftMaker を更新します（第 2.6 章） |
| Git asks for a name and an e-mail<br>Git が名前とメールアドレスを求める | 第 2.1 章を参照してください |
| An Ollama model does not answer<br>Ollama モデルが応答しない | Ollama を起動し、モデルをダウンロードします。例：`ollama pull llama3.2` |
| A Claude agent does not start<br>Claude エージェントが起動しない | `ANTHROPIC_API_KEY` を設定し、プログラムをもう一度起動します |
| The build runs out of memory<br>ビルド中にメモリが不足する | 他のプログラムを閉じます |

## 13. よい習慣

- Claude Code に依頼するたびに、**RUN** でプログラムを試してください。
- 大きな変更を試す前に、プロジェクトに **DUPLICATE** を使ってください。
- 機密情報は環境変数に保存し、デザイン、依頼、コードには決して書かないでください。
- 他の人のために Web プログラムを公開する前に、サインインと HTTPS を追加してください。
- AI は間違えることがあります。重要な結果は確認してください。
