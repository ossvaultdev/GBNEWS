# MCPSoftMaker：リファレンスガイド

[English](../Guide.md) | [Français](../fr/Guide.md) | [Deutsch](../de/Guide.md) | [Italiano](../it/Guide.md) | [Español](../es/Guide.md) | [Português](../pt/Guide.md) | [中文](../zh/Guide.md) | **日本語** | [العربية](../ar/Guide.md) | [Русский](../ru/Guide.md) | [हिन्दी](../hi/Guide.md)

> 英語のインターフェースと英語のドキュメントが正式版です。翻訳は Claude が作成したもので、母語話者による確認は受けていません。

MCPSoftMaker の説明：すべてのページとオプション、内部の仕組み、ファイル、形式、制限。インストールして使い方を順を追って学ぶには、[ユーザーガイド](UserGuide.md)をお読みください。

![ワークスペース](design.png)

*ワークスペース：左側にプロジェクトとページ、続いてツリー、パレット、描画領域、プロパティ。*

## 1. 概要

MCPSoftMaker は、2 つのプログラムが 1 つになったものです：

プログラムが管理するものを書き、書きながら画面を見て、試し、RUN をクリックします。C# のフレームワークでは MCPSoftMaker が自分でソースコードを書きます。残りやさらに先は、Claude Code またはあなたが書けます。

- ビジュアル画面でプログラムを描く**デスクトップアプリ**；
- `--mcp` で起動する Claude Code 用の **MCP サーバー**。Claude はこれを使って同じデザインを読み取り、変更します。

どちらも同じ SQLite データベースを使います。ウィンドウは変更を監視し、Claude が行ったことを 2 秒以内に表示します。

### 描画からプログラムまで

1. **作成**または**インポート**：MCPSoftMaker が、起動できる小さなプログラムと Git リポジトリを備えた実際のプロジェクトをディスクに書きます。
2. **描画**：画面、リンク、関数、データがデータベースに保存されます。
3. **記述**：デザインは、プロジェクト内の `.softmaker/DESIGN.md` にもテキストとして書き出されます。
4. **生成**：Claude Code がこのファイルを読み、ソースコードを書きます。
5. **実行とテスト**：プログラムは RUN ページからいつでも起動できます。
6. **ファイナライズ**：プログラムがテスト、ビルドされ、APPLICATIONS に追加されます。
7. **エクスポート**：プロジェクトが 1 つのファイルになり、保存や共有ができます。

プロジェクトが MCPSoftMaker に依存することはありません。独自の README とコマンドを持つ普通のプロジェクトです。

### ページ

| 場所 | ページ | 用途 |
| --- | --- | --- |
| 左側 | NEW PROJECT | プロジェクトを作成します |
| 左側 | PROJECTS | プロジェクトを開く、複製、名前の変更、エクスポート、インポート、削除を行います |
| 左側 | EXAMPLES | 既製のプロジェクトをインポートします |
| 左側 | APPLICATIONS | ファイナライズしたプログラムを起動、管理します |
| ワークスペース | DESIGN | 画面にプラグを配置します |
| ワークスペース | LINKS | 画面、ページ、リソースをリンクします |
| ワークスペース | FUNCTIONS | 何が起こるかをステップごとに記述します |
| ワークスペース | DATA | データベースとファイルを記述します |
| ワークスペース | MODELS | 小さな言語モデルを作成するか、大きなモデルを使います |
| ワークスペース | AGENTS | プログラムに AI エージェントを追加します |
| ワークスペース | CLAUDE TOOLS | このプロジェクト用のツールを Claude Code に与えます |
| ワークスペース | CODE AGENT | プログラムを書かせます |
| ワークスペース | RUN | プログラムを起動、テスト、ファイナライズします |

作業中のページはそのまま保持されます。別のページを開く前に、MCPSoftMaker は作業を停止するか待つよう求めます。

## 2. ワークスペース

| 領域 | 用途 |
| --- | --- |
| 左側のリスト | グループで絞り込んだプロジェクト |
| 黒いバー | タブ |
| ヘッダー | 番号、グループ、名前、フレームワーク、フォルダー、続いて OPEN EDITOR、SOURCE FOLDER、SYNCHRONIZE、LOCK |
| EASY、SIMPLE、EXPERT | 表示：初心者向けの案内付き、小さなプログラムに必要なものだけ、またはすべて。右上にあります |
| EASY ASSISTANCE | ページのアシスタントを開きます：質問は 1 つずつ、例と AI の助けがあります(EASY の表示だけ) |
| 言語リスト | インターフェースの言語（右上） |
| PROJECT | プロジェクト全体のツリー。クリックすると、該当するタブでオブジェクトが開きます |
| PALETTE | 描画領域にドラッグできるもの。上部のリストで分野を選びます。右端をドラッグすると幅が広がり、長い名前も読めます。どの分野にも 8 つ以上のプラグまたはステップがあります |
| 描画の上のリスト | DESIGN では画面、LINKS ではリンク、FUNCTIONS では関数を選びます。横の DELETE SCREEN、DELETE LINK、DELETE FUNCTION で選んだものを削除します |
| Show the links<br>リンクを表示 | DESIGN でプラグの間の線を表示または非表示にします |
| PROPERTIES | 選択したオブジェクトの設定。フィールドを離れるか Enter キーを押すと値が保存されます。上のリストで画面のプラグを選び、ACTIONS でよくある作業を行います |
| プロパティの上のリスト | 開いているページのオブジェクト：画面のプラグ、リンクのオブジェクト、関数のステップ、データ、モデル。プロパティと操作は選択に従います。DESIGN、LINKS、FUNCTIONS、DATA、MODELS にあります |
| 下部のバー | 最後の操作の結果、または拒否された理由 |

ツリーの一番上にあるプロジェクト名を選ぶと、グループと説明の変更、グリッドの表示、削除前の確認、生成後の同期を設定できます。

**LOCK** は、Claude によるものも含め、デザインの変更をすべて拒否します。

### インターフェースの言語

インターフェースは最初は英語です。右上のリストで、フランス語、ドイツ語、イタリア語、スペイン語、ポルトガル語、中国語、日本語、アラビア語、ロシア語、ヒンディー語にすぐ切り替えられます。選択は次回も保持されます。

翻訳は英語の文字と同じ場所に表示され、長い場合は少し小さくなります。どの言語でも各ページのレイアウトは同じです。

あなたが書いた内容、サンプルの内容、データベース内の設計、MCP サーバーの応答、プログラムの出力は翻訳されません。

## 3. NEW PROJECT

![NEW PROJECT](../images/new-project.png)

*NEW PROJECT.*

| フィールド | 規則 |
| --- | --- |
| Name<br>名前 | 2 ～ 50 文字の英字、数字、"-" または "_" で、英字から始めます。System など、一部の名前は予約されています。フォルダーとコードの名前になります |
| Description<br>説明 | Claude Code が読む自由なテキスト |
| Workspace group<br>ワークスペースグループ | 左側のリストを整理します |
| Author, Project license<br>作成者、プロジェクトのライセンス | MIT、Proprietary（独自）、None（なし）。最初の 2 つは LICENSE ファイルを作成します |
| Local folder<br>ローカルフォルダー | その中にプロジェクト専用のフォルダーが作られます。何か入っているフォルダーは拒否されます |
| GitHub repository<br>GitHub リポジトリ | 任意。存在している必要があります。すでにプログラムがある場合、そのファイルは残ります |
| Screen system<br>画面の方式 | デスクトップアプリでは独立したウィンドウ、MDI、ワークスペース。スマートフォンでは重なる画面、または下部のタブ |
| Main data storage<br>主なデータ保存先 | SQLite、PostgreSQL、SQL Server、MySQL、JSON、CSV、XML |
| Optional components<br>オプションのコンポーネント | Claude Code がプログラムを書くときに追加するライブラリ。「Free only」は有料のものを隠します。コンポーネントにポインターを置くと、その用途が読めます |
| Security<br>セキュリティ | 自前のセキュリティライブラリ。C# では文字列の難読化と改ざん防止も |
| Editor<br>エディター | コンピューターで見つかった Visual Studio Code、Cursor、Visual Studio、Rider。最初の 2 つには言語の拡張機能がインストールされます |

### クイック作成

**What does the program manage?** に、1 行に 1 つずつ、続けてそのフィールドを書くか、一覧から例を選びます。右側にすぐ画面が表示されます：

```
Customers: Name, Email
Orders: Date, Customer, Quantity, Paid
```

MCPSoftMaker は名前から型とリンクを推測します：*Date* は日付、*Orders* の *Customer* は *Customers* を指します。`Grade real` のように、名前の後に型を書けます。テーブル、メニュー、各テーブルの一覧とフォーム、検索・保存・削除の機能を作成し、Web API ではルートを作成します。既存のプロジェクトでは **DESIGN** の **QUICK CREATION** を使います。

### 書き出されるもの

| ファイル | 内容 |
| --- | --- |
| `src/<Name>` | ソースコード（Python では `app`、TypeScript、Java、Rust では `src`） |
| `tests` | 自動テスト（選択した場合） |
| `README.md` | プログラムを起動、テストするコマンド |
| `.gitignore`, `.gitattributes`, `.editorconfig` | Git とエディターの設定 |
| `.github/workflows` | GitHub でのビルド（選択した場合） |
| `Dockerfile` | サーバー用（選択した場合） |
| `.softmaker/DESIGN.md` | テキスト形式のデザイン |

最初のバージョンはすぐに Git に記録されます。

### プロジェクトに追加される C# の部分

| プロジェクト | 内容 |
| --- | --- |
| `<Name>.Models` | 訓練済みモデルと Ollama クライアント。パッケージは不要 |
| `<Name>.Agents`, `<Name>.AgentApp` | AI エージェントと、それをターミナルで実行するプログラム |
| `<Name>.Api` | 他の 2 つのための REST サーバー |
| `<Name>.Security` | 自前のセキュリティライブラリ：各種暗号、TCP、そして後量子の ML-KEM を、パッケージなしで |

C# プログラムはそれらを直接使います。Python、TypeScript、Java、Rust のプログラムは REST サーバー経由で使います。セキュリティライブラリは Rust 用にも、プロジェクト内の `security` モジュールとして書かれています。

## 4. DESIGN

![モバイル画面](../images/mobile.png)

*DESIGN：スマートフォン用プラグを使ったモバイルアプリ。*

**プラグ**は、画面のコントロール、または Web API のリクエストです。

パレットでは、各プラグ、ステップ、種類に、その働きを思い出させる小さなアイコンが付きます。ラベルを圧迫する場合はアイコンを付けません。

| 操作 | 方法 |
| --- | --- |
| 追加 | パレットからドラッグするか、ダブルクリックするか、選択して Enter キーを押します |
| 移動 | マウスまたは矢印キー。位置はグリッドに沿います |
| サイズの変更 | 右下の四角をドラッグします |
| 削除 | Delete キー、または DELETE |
| 2 つのプラグのリンク | 最初のプラグのオレンジ色の点を 2 つ目までドラッグします。両方を含む関数が作成されます |
| 分野全体の追加 | ADD READY-MADE SCREENS：画面とそのリンク、関数。12 の分野それぞれに、少なくとも 10 組あります。 |

| プロジェクトの種類 | 画面の種類 |
| --- | --- |
| GUI application | Window, MDI container, MDI child, Workspace, Dialog |
| Web server | Page, Layout, Partial |
| Web API | Resource |
| Mobile application | Screen, Tab, Modal |

プラグの名前（**name**）はコード内の名前になります：英字、数字、"_" を使い、英字から始め、各画面で一度だけ使えます。**Text** はユーザーに見えるものです。表では "|" で区切った列、リクエストではそのルートです。**What it does** は Claude Code への指示です。

各分野のプラグの名前は付録 B にあります。

### プロパティと操作

プロパティは Claude Code がコードを書く前の準備で、Claude Code はそれを守ります。プロパティの上の **ACTIONS** ボタンは、よくある作業を Claude Code なしですぐに行います。例：

| オブジェクト | PROPERTIES | ACTIONS |
| --- | --- | --- |
| 画面 | **Title** (タイトル), **Color theme** (配色テーマ), **First screen** (最初の画面), **Sign-in required** (サインインが必要) | **DUPLICATE** (複製), **ADD A SCREEN OPENED BY THIS ONE** (この画面が開く画面を追加), **WRITE THIS SCREEN WITH AI** (この画面を AI に書かせる) |
| プラグ | **Data shown** (表示するデータ), **Required** (必須), **Format to check** (確認する形式), **Text color** (文字の色), **Keyboard shortcut** (ショートカットキー) | **DUPLICATE** (複製), **CENTER** (中央に置く), **FULL WIDTH** (幅いっぱい), **ADD ITS FUNCTION** (関数を追加) |
| リンク | **How it opens** (開き方), **Transition** (切り替え効果), **Only when** (次の場合のみ) | **REVERSE** (逆にする), **ADD THE LINK BACK** (戻りのリンクを追加), **ADD THE BUTTON THAT OPENS IT** (これを開くボタンを追加) |
| 関数とステップ | **When it runs** (実行のタイミング), **Keep the result as** (結果の保存名), **If it fails** (失敗した場合), **Number of tries** (試行回数) | **DUPLICATE** (複製), **ADD THE NEXT STEP** (次のステップを追加), **INSERT A STEP** (ステップを挿入), **ARRANGE THE STEPS** (ステップを整理) |
| データ | **First rows to add** (最初に追加する行), **Back up** (バックアップ), **Encrypted connection** (暗号化接続) | **DUPLICATE** (複製) |

### 試して定義する

- 右下の **VIEW SCREEN**、**VIEW PAGE**、**VIEW PROCESS** でライブプレビューが開きます：ボタン、一覧、機能がメモリ内のサンプル行で動きます。ディスクには何も書かれず、プレビューは変更に従います。
- 下の **Start with** で、プログラムの最初の画面を選びます。**RUN** はそれを最初に開きます。
- ツリーの上の **VIEW** は、最初の画面からの階層を表示します：何が何を開くか、各部分の機能。
- 右下の **DEFINITION**、またはオブジェクトのダブルクリックや右クリックで、すべてのプロパティ、リンク、操作のウィンドウが開きます。
- **LINKS** のパネルは、プログラムの操作の一覧です：画面、操作を開始するもの、操作、開く画面。各リンクの小さなラベルにも同じ内容が出ます。
- 操作の上にポインターを 2 秒置くと説明が、既製の画面のセットの上では画像が見えます。
- 下の行は次のステップを提案し、それを行うボタンが付いています。

![VIEW SCREEN](../images/preview.png)

*ライブプレビュー：コードを書く前にプログラムが動きます。*

### 色

DESIGN の **COLORS**（色）ボタンで、画面とウェブページの色を変えられます。SIMPLE でも EXPERT でも使えます。

- テーマを選びます：明るい、夜、海、森、夕焼け、ローズ、すみれ、砂、スレート、高コントラスト。
- または、背景、文字、ボタンの色を自分で選びます。**On every screen**（すべての画面）で、プログラム全体を一度に変えられます。
- プラグのプロパティには、そのプラグの文字の色（**Text color**）と背景の色（**Background color**）があります。**USE THESE COLORS EVERYWHERE** で、同じ種類のほかのプラグにも使えます。

![DESIGN](../images/colors.png)

*海の色を使った DESIGN。*

色を指定していない文字も読みやすいままです。MCPSoftMaker が背景に合わせて濃い色か明るい色を選びます。プレビューと、MCPSoftMaker が書くプログラムは同じ色を使います。

## 5. LINKS

![LINKS](../images/links.png)

*LINKS：画面のマップ。*

各ボックスは画面で、プラグの数が表示されます。リンクは「開く」を意味します。リンクにはラベルがあり、**Opened by** にはそれを行うプラグが入ります。クリック数ごとに列を分けたマップは読みやすくなります。

## 6. FUNCTIONS

![FUNCTIONS](../images/functions.png)

*FUNCTIONS：Checkout のステップ。*

関数は **Event** から始まり、リンクに沿って進みます。各ステップには、種類（**kind**）、プロジェクトのオブジェクト（**object**）、詳細（**detail**）があります。パレットの **Objects of the project** には、画面、プラグ、データ、モデル、エージェントが入っています。

**Condition** には「yes」と「no」という名前の 2 つのリンクがあります。ループ（**Loop**）は後続のステップを繰り返します。**Instruction** にはどんな文でも書けます。**WRITE WITH AI** は、表示中の関数の依頼を準備します。すべてのステップは付録 C にあります。

## 7. DATA

![DATA](../images/data.png)

*DATA.*

| 種類 | 場所 | CREATE THE FILE |
| --- | --- | --- |
| SQLite | プロジェクトのファイル | データベースとテーブルを作成します |
| JSON, CSV, XML | プロジェクトのファイル | フィールドを持つ空のファイルを作成します |
| PostgreSQL, SQL Server, MySQL | サーバー | なし：接続は Claude Code が書きます |

テーブルは 1 行で書きます：`Name: Field type, Field type`。型は integer、real、text、boolean、date です。

テーブルのテキストでは、フィールドの型の後に次の語を書けます：`key`（キー）、`required`（必須）、`unique`（一意）、値を付けた `default`、別のテーブルとそのフィールドを付けた `references`：

```
Orders: Id integer, CustomerId integer required references Customers.Id, State text default 'new'
```

テーブルのエディターはページの中央にあります：

| ボタン | 動作 |
| --- | --- |
| STRUCTURE | テーブルとそのフィールド。 |
| CONTENT | ファイルの行：読む、追加、変更、削除。 |
| SQL | テーブルを作るコマンドと、自分のコマンド。 |
| READ THE FILE | ファイルのテーブルを設計に取り込みます。 |
| UPDATE THE FILE | データベースを設計に合わせます。行は残り、先にコピーが作られます。 |
| WIDE VIEW | エディターの横のパネルを隠す、または表示します。 |

プロジェクトは複数のデータベースを持てます：**NEW DATABASE** をクリックします。フィールドは別のデータベースのテーブルを指すことができ、`index` で始まる行はそのフィールドでの検索を速くします：

```
Orders: Id integer key, CustomerId integer required references Clients.Customers.Id, State text
index OrdersByState on Orders: State
```

1 つのファイル内のリンクはデータベース自身が保証します。2 つのデータベース間のリンクはプログラムが確認します。**VIEWER** は、すべてのデータベース、テーブル、インデックス、リンクを描きます。**CREATE ITS SCREENS** は、まだ画面のないテーブルの一覧、フォーム、機能を作成します。

![VIEWER](../images/viewer.png)

*VIEWER：データベースのテーブルと、その間のリンク。*

## 8. MODELS

![MODELS](../images/models.png)

*MODELS：ウィザードの 5 つのステップ。*

| シナリオ | 結果 | 必要なもの |
| --- | --- | --- |
| Text generation<br>テキスト生成 | 自分の文章の文体で書く小さなモデル | テキストファイル |
| Text classification<br>テキスト分類 | テキストをカテゴリーに分けるモデル | テキストとラベルを含む CSV ファイル |
| Ollama model<br>Ollama モデル | 画像も読み取れる大きなモデルのクライアント | プログラムが動作する場所にある Ollama |
| Questions and answers（質問と回答） | ファイルの中から最も近い回答を見つけるモデル | 質問と回答のある CSV ファイル |
| Number prediction（数値の予測） | 価格などの数値を見積もるモデル | 値の列がある CSV ファイル |
| Text groups（テキストのグループ） | 似たテキストをまとめるモデル | テキスト。ラベルは不要 |
| Combined model（結合モデル） | 複数のモデルから作る 1 つのモデル | プロジェクトのモデルが 1 つ以上 |

| 生成モデルのサイズ | 値の数 | 時間 |
| --- | --- | --- |
| Small（小） | 約 100,000 | すぐに試せます |
| Medium（中） | 約 360,000 | 10 分以上 |
| Large（大） | 約 1.3 百万 | 1 時間以上 |

訓練はお使いのコンピューターで行われます。取り分けたテキストに対する誤差が表示され、STOP を押すと最良の結果が残ります。モデルは、パッケージ不要の C# クラスになります。

テキスト生成モデルはまねるだけで、事実を知らず、質問にも答えません。質問には **Questions and answers**、マイクロモデル、または大きなモデルを選びます。MCPSoftMaker はマルチモーダルモデルを作成せず、Ollama のものを使います。

- **Micro models**：Microsoft、Google、Meta、IBM などの小さなモデル 24 個の一覧です。普通のコンピューターで Ollama を使って動きます。**OPEN ITS PAGE** と **OPEN IT IN OLLAMA** でリンクが開きます。役割といくつかの例を与えると専門家になります。
- **TRAIN AGAIN OR CHANGE**：モデルは覚えたことを保ったまま新しいデータを学びます。結果では、同じデータで 2 つの版を比べます。
- **CARD**：各モデルには、ラベル、版、測定した品質、使い方があります。
- **PLUG IT IN A SCREEN** と **TOOL OF THE AGENTS**：モデルは、専用の画面を持つプラグ、またはプログラムのエージェントが呼び出すツールになります。
- **Combined model**：モデルを描画領域に置き、箱をつなぎます。回答は次のモデルに渡り、リンクの言葉が道を選び、**VOTE** は最も多い回答を残します。結果は 1 つのモデルです。

![MODELS](../images/combine.png)

*MODELS：複数のモデルを 1 つにまとめる。*

## 9. AGENTS

![AGENTS](../images/agents.png)

*AGENTS：再帰的なエージェントとその制限。*

エージェントはタスクを受け取り、ツールを選び、何回かのターンにわたって作業します。**再帰的な**エージェントは、作業の一部を他のエージェントにも任せます。MCPSoftMaker は、その C# コードと、必要であればその画面を書きます。

| パラメーター | 用途 | 値の数 |
| --- | --- | --- |
| Model runs with, Model, Effort<br>モデルのサービス、モデル、思考の深さ | 使用ごとに課金される Claude、またはお使いのコンピューターの Ollama |  |
| Instructions<br>指示 | 何を、どのように行うか | テキスト |
| Read, Write files<br>ファイルの読み取り、書き込み | 1 つの作業フォルダーへのアクセス。書き込むファイルは毎回、人が承認します |  |
| Its own tools<br>独自のツール | 1 行に 1 つ：`name(parameter:type): description`。コロンの前の "!" は承認を求めます。コードは Claude Code が書きます | string, int, number, bool |
| Levels<br>階層 | 再帰の深さ | 1 ～ 5 |
| Agents in all<br>エージェントの総数 | 再帰的なエージェント用 | 2 ～ 100 |
| Turns<br>ターン | エージェントごと | 1 ～ 200 |
| Tokens for the whole task<br>タスク全体のトークン数 | 費用を制限します | 1,000 ～ 100,000,000 |
| Tokens for one answer<br>1 回の回答のトークン数 |  | 256 ～ 32,000 |
| Minutes<br>分 |  | 1 ～ 240 |
| Questions at the same time<br>同時に行う質問の数 |  | 1 ～ 16 |

エージェントは、最初に達した制限で停止します。ターミナル、C#、または REST サーバーを通じて動作します。REST サーバーでは誰も答えられないため、承認が必要なツールは拒否されます。

Claude エージェントには `ANTHROPIC_API_KEY` が必要です。Claude Code のサブスクリプションは使われません。

## 10. CLAUDE TOOLS

![CLAUDE TOOLS](../images/claude-tools.png)

*CLAUDE TOOLS.*

これらのツールは、Claude Code がプログラムを書く間に役立ちます。前の章のエージェントは、プログラムの中で動作します。

| ツール | 用途 | ファイル |
| --- | --- | --- |
| スキル（Skill） | 役に立つとき、または /name で呼び出したときに Claude が従う手順 | `.claude/skills` |
| サブエージェント（Sub-agent） | 独自の指示とツールを持つ別のアシスタント | `.claude/agents` |
| フック（Hook） | 選んだタイミングで自動的に実行されるコマンド | `.claude/settings.json` |
| MCP サーバー | Claude 用の新しいツール：C# の新しいサーバー、プログラム、またはリモートサーバー | `.mcp.json` |

フックは確認なしで実行されます。理解できるコマンドだけを追加してください。機密情報は `${NAME}` と書くと、環境変数から読み取られます。

## 11. CODE AGENT

![CODE AGENT](../images/claude-code.png)

*CODE AGENT.*

| ボタン | 動作 |
| --- | --- |
| GENERATE | デザインと依頼を渡して、プロジェクトのフォルダーで Claude Code を実行します |
| STOP | 終了します。すでに書かれたファイルは残ります |
| WHOLE DESIGN | プログラム全体の依頼を準備します |
| LEAVE FOR THE AGENT | 依頼をセッション用に残します。セッションは `/softmaker work` で受け取ります |
| 以前の依頼 | それぞれの結果を含む履歴 |

会話は依頼から次の依頼へと続きます。Claude Code はファイルを編集でき、実行できるのは次のコマンドだけです：

| 言語 | コマンド |
| --- | --- |
| C# | `dotnet build`, `test`, `restore`, `add` |
| Python | `python -m pytest`、`pip install`、`py_compile`。Django では `makemigrations`、`migrate`、`check` |
| TypeScript, JavaScript | `npm install`, `npm run build`, `npm test` |
| Java | `mvn test`, `compile`, `package` |
| Rust | `cargo build`, `check`, `test`, `clippy`, `fmt`, `add` |

MCPSoftMaker は、PATH、通常のフォルダー、または Visual Studio Code や Cursor の拡張機能から Claude Code を見つけます。別のものを使うには `MCPSOFTMAKER_CLAUDE` を設定します。

### エージェントを選ぶ

各ページの左にあるリスト **Agent that writes the code**（コードを書くエージェント）で選びます。いつでも変えられます。設計とコードはそのまま残り、次のエージェントが続きを書きます。

どのエージェントも開発元のプログラムで、アカウント、料金、制限はそれぞれ異なります。インストールされていないときは、CODE AGENT ページに方法が表示されます。

| エージェント | 開発元 | インストール |
| --- | --- | --- |
| [Claude Code](https://claude.com/product/claude-code) | Anthropic | Windows: `irm https://claude.ai/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://claude.ai/install.sh \| bash` |
| [Codex (ChatGPT)](https://developers.openai.com/codex/cli) | OpenAI | `npm install -g @openai/codex` |
| [Mistral Vibe](https://docs.mistral.ai/mistral-vibe/introduction) | Mistral AI | `uv tool install mistral-vibe` |
| [GitHub Copilot](https://github.com/features/copilot/cli) | GitHub | `npm install -g @github/copilot` |
| [Cursor](https://cursor.com/cli) | Anysphere | Windows: `irm 'https://cursor.com/install?win32=true' \| iex`; Linux, macOS: `curl https://cursor.com/install -fsS \| bash` |
| [Antigravity (Gemini)](https://antigravity.google) | Google | Linux, macOS: `curl -fsSL https://antigravity.google/cli/install.sh \| bash`; Windows: ウェブサイトを参照 |
| [Gemini CLI](https://github.com/google-gemini/gemini-cli) | Google | `npm install -g @google/gemini-cli` |
| [Qwen Code](https://github.com/QwenLM/qwen-code) | Alibaba | `npm install -g @qwen-code/qwen-code` |
| [Grok Build](https://x.ai/cli) | xAI | Windows: `irm https://x.ai/cli/install.ps1 \| iex`; Linux, macOS: `curl -fsSL https://x.ai/cli/install.sh \| bash` |
| [OpenCode](https://opencode.ai) | Anomaly | `npm install -g opencode-ai` |
| [Aider](https://aider.chat) | Aider | `python -m pip install aider-install; aider-install` |
| [Goose](https://goose-docs.ai) | Agentic AI Foundation | Linux, macOS: `curl -fsSL https://github.com/aaif-goose/goose/releases/download/stable/download_cli.sh \| bash`; Windows: ウェブサイトを参照 |
| [Cline](https://cline.bot) | Cline | `npm install -g cline` |
| [Kilo Code](https://kilo.ai) | Kilo | `npm install -g @kilocode/cli` |
| [Kimi Code](https://www.kimi.com/code) | Moonshot AI | ウェブサイトを参照 |
| [Factory Droid](https://factory.ai) | Factory | `npm install -g droid` |
| [Crush](https://github.com/charmbracelet/crush) | Charm | `npm install -g @charmland/crush` |
| [Kiro](https://kiro.dev/cli) | Amazon | Linux, macOS: `curl -fsSL https://cli.kiro.dev/install \| bash`; Windows: ウェブサイトを参照 |
| [Auggie](https://www.augmentcode.com) | Augment Code | `npm install -g @augmentcode/auggie` |
| [Continue](https://www.continue.dev) | Continue | `npm install -g @continuedev/cli` |
| [OpenHands](https://openhands.dev) | OpenHands | `uv tool install openhands` |
| [Junie](https://www.jetbrains.com/junie) | JetBrains | Linux, macOS: `curl -fsSL https://junie.jetbrains.com/install.sh \| bash`; Windows: ウェブサイトを参照 |

**Another agent**（別のエージェント）は自分のコマンドを起動します。`{file}` は依頼のファイルに、`{prompt}` はそのファイルを示す文に置き換わります。

ChatGPT、Le Chat、Claude、Gemini、Copilot、DeepSeek、Grok、Perplexity、Qwen、Kimi はウェブページとしても使えます。フォルダーは読めないため、MCPSoftMaker が依頼と設計をコピーします。それをページに貼り付け、回答のファイルをソースフォルダーに入れてください。

確認なしでどのコマンドも実行できる場合にしか動かないエージェントがあります。許可のチェックを入れるまで、MCPSoftMaker は起動しません。Git で元に戻せるプロジェクトでのみ許可してください。

MCPSoftMaker と一緒に試したのは Claude Code だけです。ほかのエージェントは、2026 年 12 月時点の開発元のドキュメントに従って起動します。今後変わる可能性があります。

MCP サーバーに対応するエージェントは、MCPSoftMaker のツールも使えます。プログラムの完全なパスを付けて、コマンド `MCPSoftMaker --mcp` を指定してください。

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

## 12. RUN

![RUN](../images/run.png)

*RUN：テストの出力と FINALIZE。*

### RUN をクリックすると起こること

1. Python：プロジェクトに環境 `.venv` が作成され、`requirements.txt` がインストールされます。Node.js：`npm install` が実行されます。どちらも、パッケージの一覧が変わったときだけ再実行されます。
2. Django：`migrate` が適用されます。
3. README のコマンドが起動します。出力は 1 行ずつ表示され、最後の 200,000 文字が保持されます。
4. Web プログラムがアドレスを出力すると、**OPEN IN BROWSER** が表示されます。このコンピューターのアドレスだけが受け付けられます。
5. **STOP** は、プログラムと、それが起動したすべてのものを終了します。

コマンドは付録 A にあります。プロジェクトに REST サーバーがある場合は、`<Name>.Api` も同じように起動できます。

### FINALIZE が行うこと

1. テストを実行します。失敗するとすべて停止します。
2. C# または Rust のプログラムは、プロジェクトとは別の、データの `apps` フォルダー（19 章）に Release でビルドされます。完成したバージョンを使いながら、コードの変更を続けられます。前のバージョンが自分のフォルダーに書いたファイルは、新しいフォルダーにコピーされます。
3. Python、Node.js、Java、.NET MAUI のプログラムはコマンドをそのまま使い、プロジェクトから起動します。
4. バージョン、メモ、日付が記録されます。

ビルドが失敗した場合、前のバージョンはそのまま残ります。スマートフォン用の .NET MAUI、Expo、Android views はファイナライズできません。

### 同じプログラムを別の言語で

**RUN** の最初のリストには、同じ種類のプログラムを作るすべてのフレームワークがあり、プロジェクトのものが先頭です。たとえば C# のウィンドウなら **Python - Tkinter** を選び、**RUN** をクリックします。プログラムは `versions/<framework>` で書かれ、ビルドされ、起動します。設計とデータは同じで、最初のプログラムは変わりません。

![RUN](../images/run-language.png)

*RUN：同じ設計を Python で起動する準備ができたところ。*

MCPSoftMaker は、第 11 章のフレームワークを使い、C# と Python でプログラム全体を書きます。ほかのフレームワークでは最初のファイルを書き、**WRITE WITH AI** が依頼を準備します。**FINALIZE** はプロジェクトの言語だけが対象です。

### プログラムをほかの人に渡す：PACKAGE

**STOP** の右にある **PACKAGE** は、インストーラーを作ります。MCPSoftMaker のインストーラーと同じページを 11 の言語で表示します：インストール、修復、アンインストール。

![PACKAGE](../images/package.png)

*PACKAGE：システム、インストーラーの文章、署名。*

1. **WINDOWS**、**LINUX**、**MACOS**、またはすべてを選びます。
2. 名前、バージョン、発行者、同意が必要な告知、アイコンを確認します。
3. 証明書があれば署名を選び、**CREATE** をクリックします。**Run the tests of the program first** にチェックを入れない限り、テストは実行されません。インストール中もプログラムの起動時も、コンソールウィンドウは表示されません。

| プログラム | システム | 利用者に必要なもの |
| --- | --- | --- |
| C# | Windows、Linux、macOS（WPF と Windows Forms は Windows のみ） | なし |
| Python | Windows、Linux、macOS | Python 3.10 以降。最初の起動時にパッケージ用のインターネット |
| Rust | お使いのコンピューターのシステム | なし |
| ほかの言語、電話 | なし | RUN で C# か Python を選びます。設計は同じです |

インストーラーとその `SHA256SUMS` は、プロジェクトの `dist/installers` か、選んだフォルダーにあります。あなたのデータ、`.env` ファイル、テストは含まれません。インストールしたプログラムはデータを利用者のフォルダーに保存し、アンインストールしても削除しません。インストーラーを作るには、Python のプログラムでも .NET SDK が必要です。

**署名。** Windows では、コンピューターの証明書（カードや SimplySign のようなオンラインサービスのものも可）または PFX ファイルで、プログラムとインストーラーにタイムスタンプ付きで署名します。パスワードは保存されません。Linux では、GnuPG がインストーラーの隣に署名を書きます。macOS の署名は Mac でのみ行えます。

## 13. PROJECTS

![PROJECTS](../images/projects.png)

*PROJECTS.*

### 複製と名前の変更

コピーは独自のフォルダーと Git 履歴を持ち、GitHub のアドレスはありません。ソースコード内の名前は変わりません。MCPSoftMaker が名前を記憶し、コマンドは引き続きそれを使います。名前の変更も同じ仕組みで、フォルダーは移動しません。

### エクスポート

`.softmaker` ファイルは ZIP アーカイブです：

| 内容 | 用途 |
| --- | --- |
| `project.json` | デザイン：画面、プラグ、リンク、関数、データ、モデル、エージェント。オブジェクトは名前で互いを参照します |
| `files/` | ソースファイル（デザインだけをエクスポートした場合を除く） |

次のファイルは含まれません：

- Git が無視するもの：ビルド結果、パッケージ、ローカルデータベース；
- `.env` ファイル（`.env.example` を除く）、`secrets.json`、キーと証明書（`.pfx`、`.p12`、`.key`、`.pem`、`.jks`、`.keystore`）。MCPSoftMaker が一覧を表示します；
- 別の場所のファイルを持ち込む可能性のあるシンボリックリンク。

ソースファイル内に書かれた機密情報は認識できません。共有する前にコードを確認してください。

### インポート

パッケージは誰から来るかわからないため、何かを書き込む前にすべてを確認します：

- 形式、フレームワーク、画面、プラグ、ステップ、データの各種類；
- オブジェクト間のリンク；
- 各ファイルのパス。プロジェクト内にあり、`.git` の外でなければなりません；
- ファイル数（50,000）と合計サイズ（2 GB）。読み取りながら測定します。

フォルダーは新しいか空である必要があります。インポートに失敗しても、データベースにもディスクにも何も残りません。デザインだけをエクスポートしたものには、新しい開始コードが付きます。訓練済みモデルはデザインだけのエクスポートには含まれないため、もう一度作成してください。

MCPSoftMaker は、インポートしたプログラムを自動的に実行しません。Claude Code が起動する可能性のあるフックや MCP サーバーがプロジェクトに含まれている場合は警告します。

### MCPSoftMaker の外で作ったプログラムを取り込む

1. **PROJECTS** で **IMPORT A PROGRAM** をクリックし、そのフォルダーを選びます。
2. MCPSoftMaker が言語とフレームワークを認識し、互換性があるかどうかを示します。フレームワークを確かめて確定します。
3. プログラムは新しいプロジェクトにコピーされます。コードは読み取られるだけで、実行されません。設計が埋まります。画面は **DESIGN**、リンクは **LINKS**、関数は **FUNCTIONS**、テーブルは **DATA**、モデルは **MODELS** に入ります。
4. 設計を確かめて変更します。その後、**CODE AGENT** の **WHOLE DESIGN** でエージェントに送ります。

認識されなかった部分はコードに残ります。**DESIGN** で描くか、エージェントに頼んでください。

### 削除

REMOVE は、依頼とファイナライズしたプログラムとともに、プロジェクトをデータベースから削除します。プロジェクトのフォルダーと GitHub には影響しません。

### DELETE

確認のあと、設計、プロジェクトのフォルダー、GitHub のリポジトリを完全に削除します。元には戻せません。リポジトリの削除には、GitHub のサインインに `delete_repo` の権限が必要です。ない場合はリポジトリのページが開きます。

## 14. EXAMPLES

![EXAMPLES](../images/examples.png)

*EXAMPLES.*

77 個のサンプルは、すべてのフレームワークと次の分野をカバーします：入門、人工知能、ビジネス、金融、ゲーム、メディア、モバイルアプリ、科学と教育、セキュリティ、Web API、Web サイト。30 個はテスト付きの完成したプログラムで、47 個はデザインです。完全な一覧は `MCPSoftMaker/Examples/README.md` にあります。

サンプルは、エクスポートしたプロジェクトと同じ内容のフォルダーです。自分のサンプルを追加するには：

1. **EXPORT DESIGN ONLY** を使うか、コードを含める場合は **EXPORT** を使います。
2. アーカイブを `MCPSoftMaker/Examples` の新しいフォルダーに展開します。
3. `project.json` に `category`、`description`、`guide` を追加します。
4. MCPSoftMaker をもう一度インストールします。

## 15. APPLICATIONS

![APPLICATIONS](../images/applications.png)

*APPLICATIONS.*

| プログラムの種類 | 動作のしかた |
| --- | --- |
| ウィンドウあり | 独自のウィンドウで動作します。MCPSoftMaker を閉じても開いたままです |
| Web サイトまたは Web API | MCPSoftMaker の中で動作します。出力が表示され、MCPSoftMaker を閉じると停止します |

C# Web プログラムは、通常のポートが使用中の場合、空いているポートを受け取ります。起動回数が記録されます。**NEW VERSION** は RUN を開き、そこで FINALIZE がバージョンを置き換えます。**REMOVE** は、ビルドされたプログラムと、それが自分のフォルダーに書いたデータを削除します。プロジェクトは残ります。

## 16. REST API サーバー

自分のプログラムと並べて使う小さな C# プログラム。どの言語からでも、スマートフォンからでも使えます。

| リクエスト | 応答 |
| --- | --- |
| `GET /api/status` | サーバーが動作していること |
| `GET /api/models` | モデルの一覧 |
| `POST /api/models/{name}/classify`、`/generate`、`/chat` | モデルの回答 |
| `POST /api/agents/{name}/run` | エージェントの結果 |

`http://127.0.0.1:5080` で待ち受け、このコンピューターからのみ使えます。変数 `API_KEY` を設定すると、各リクエストはヘッダー `X-Api-Key` でそれを送る必要があります。公開する前に、本格的なサインインと HTTPS を追加してください。

## 17. MCP サーバー

| インストール | コマンド |
| --- | --- |
| Windows (PowerShell) | `claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker Demo\MCPSoftMaker.exe" --mcp` |
| Linux | `claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker-demo/MCPSoftMaker --mcp` |
| macOS | `claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker Demo.app"/Contents/MacOS/MCPSoftMaker --mcp` |

| ツール | 動作 |
| --- | --- |
| `open_interface` | ユーザーのコンピューターで MCPSoftMaker のグラフィカルインターフェースを開きます。 |
| `list_projects` | プロジェクトを、フォルダー、種類、待機中の依頼の数とともに一覧表示します。 |
| `list_applications` | ユーザーが APPLICATIONS ページから起動する、ファイナライズ済みのプログラムを一覧表示します。 |
| `list_examples` | import_project で取り込めるサンプルを、フレームワークと内容とともに一覧表示します。 |
| `import_project` | list_examples のサンプル、または MCPSoftMaker がエクスポートした .softmaker ファイルからプロジェクトを作成します。既存のフォルダーを上書きすることはありません。ファイルのコードは誰が書いたかわからないため、実行する前に読んでください。 |
| `inspect_external_project` | MCPSoftMaker の外で書かれたコードのフォルダーを調べ、取り込めるかどうかを示します。そのコードは実行しません。 |
| `import_external_project` | そのプログラムを新しいプロジェクトに取り込み、コードから設計を埋めます。 |
| `export_project` | 保存したり他の人に渡したりするために、プロジェクトを 1 つの .softmaker ファイルに書き出します。Git が無視するファイルと、機密情報を含むファイルは除外されます。 |
| `duplicate_project` | デザインとソースコードを含めて、プロジェクトを元のプロジェクトの隣の新しいフォルダーにコピーします。 |
| `list_options` | 言語、フレームワークとそのライセンス、保存先の種類、コントロール、関数のステップを一覧表示します。 |
| `get_design` | プロジェクトの完全なデザインを返します：画面、コントロール、リンク、データ、関数。 |
| `create_project` | 最初のファイルと Git リポジトリを備えたプロジェクトをローカルディスクに作成します。既存のフォルダーを上書きすることはありません。 |
| `add_screen` | ウィンドウ、Web ページ、API リソースをデザインに追加します。 |
| `add_control` | 画面にコントロールを、または API リソースにエンドポイントを配置します（kind は HTTP メソッド、text はルート）。位置は左上隅からのピクセル数です。 |
| `link_screens` | 2 つの画面をリンクします。2 つ目を開くコントロールを指定することもできます。 |
| `add_data_source` | データベースまたはファイルをデザインに追加します。ファイル自体は作成しません。 |
| `add_function` | 順番に実行されるステップからなる関数を追加します。 |
| `set_properties` | 画面、プラグ、リンク、関数、ステップ、データソースのプロパティを設定します。値がなければ、そのオブジェクトが持てるプロパティを一覧にします。 |
| `set_colors` | すべての画面、または 1 つの画面とそのボタンに、色のテーマを設定します。 |
| `create_text_generator` | このコンピューターでユーザー自身の文章を使って小さな言語モデルを訓練し、移植可能な C# コードとしてプロジェクトに追加します。指定した分数がかかります。文体をまねるもので、事実を知らず、質問にも答えません。 |
| `create_text_classifier` | CSV ファイルからテキストをカテゴリーに分けるモデルを訓練し、移植可能な C# コードとしてプロジェクトに追加します。 |
| `add_ollama_model` | Ollama で動作する既存の大きなモデル（LLM またはマルチモーダル）の C# クライアントを追加します。モデルはダウンロードしません。 |
| `train_model` | CSV ファイルから、質問と回答、数値の予測、テキストのグループのモデルを訓練します。 |
| `retrain_model` | プロジェクトのモデルを新しいデータで再訓練し、2 つの版を比べます。 |
| `list_micro_models` | Microsoft、Google、Meta、IBM などのマイクロモデルを、大きさ、ライセンス、リンクとともに一覧にします。 |
| `combine_models` | プロジェクトの複数のモデルから 1 つのモデルを作ります。 |
| `use_model` | モデルを既製の画面、またはエージェントのツールに入れます。 |
| `ask_model` | プロジェクトのモデルに質問して試します。 |
| `describe_model` | モデルのカード（ラベル、版、品質、使い方）を読むか変更します。 |
| `create_api_server` | AI モデルごとに 1 つのルートを持つ C# の REST API サーバーをプロジェクトに追加するか、これらのルートを更新します。 |
| `quick_create` | プログラムが管理するものから、テーブル、画面またはルート、リンク、機能を一度に作成します。 |
| `write_program` | モデルを使わずに設計から C# または Python のプログラムのソースコードを書き、仕上げる残りを返します。 |
| `add_ready_screens` | 関数付きの既製の画面を描きます。後から変更できます：科学、管理業務、金融、動画と音声の編集、ビデオゲーム。 |
| `create_agent` | ユーザーのプログラムに AI エージェントを C# コードとして追加します。単純なもの、または他のエージェントに作業を任せる再帰的なものです。同じ名前を指定すると、そのパラメーターを変更します。 |
| `add_skill` | プロジェクトの .claude/skills に Claude Code のスキルを追加します。既存のものを置き換えることはありません。 |
| `add_subagent` | プロジェクトの .claude/agents に Claude Code のサブエージェントを追加します。既存のものを置き換えることはありません。 |
| `add_hook` | .claude/settings.json にフックを追加します。フックは、イベント時に Claude Code が自動的に実行する動作です。ユーザーが求めた場合にのみ使ってください。 |
| `add_mcp_server` | .mcp.json に MCP サーバーを宣言します：プロジェクト用に書かれた新しい C# サーバー（serverTools を指定）、既存のプログラム（command を指定）、またはリモートサーバー（url を指定）。 |
| `get_next_request` | ユーザーがインターフェースで Claude Code に残した最も古い依頼を受け取ります。プロジェクトフォルダーで作業を行い、その後 complete_request を呼び出してください。 |
| `complete_request` | get_next_request で受け取った依頼の結果を記録します。 |

GBNEWS リポジトリでは、`/softmaker` がウィンドウを開き、`/softmaker work` が待機中の依頼を処理します。

## 18. Git と GitHub

SYNCHRONIZE は変更を記録し、GitHub の変更を取得してから、自分の変更を送信します。競合が強制的に処理されることはありません。同期は取り消され、エディターで解決する必要があります。MCPSoftMaker はコンピューターの Git サインインを使い、パスワードを見ることはありません。

## 19. データとセキュリティ

| 項目 | 場所 |
| --- | --- |
| Windows のデータフォルダー | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux とその他の Unix のデータフォルダー | `~/.local/share/MCPSoftMaker` |
| macOS のデータフォルダー | `~/Library/Application Support/MCPSoftMaker` |
| データベース | データフォルダーの `softmaker.db`、または `MCPSOFTMAKER_DB` で指定したファイル |
| ファイナライズした C# と Rust のプログラム | データベースの隣の `apps` |
| インターフェースの言語 | `language.txt`（データベースと同じ場所） |
| インターフェースの表示 | `view.txt`（データベースと同じ場所） |
| インストールされたプログラムとサンプル | Windows では `%LOCALAPPDATA%\Programs\MCPSoftMaker Demo`、Linux では `~/.local/opt/mcpsoftmaker-demo`、macOS では `~/Applications/MCPSoftMaker Demo.app` |
| Claude Code が読むデザイン | 各プロジェクト内の `.softmaker/DESIGN.md` |
| エージェントのパラメーター | プロジェクト内の `.softmaker/agents` |
| Claude Code のツール | プロジェクト内の `.claude` と `.mcp.json` |

| テーブル | 内容 |
| --- | --- |
| SoftProject | プロジェクトとそのフォルダー、フレームワーク、オプション |
| SoftApp | ファイナライズしたバージョン、そのメモと起動の記録 |
| Screen, ScreenControl, ScreenLink | 画面、そのプラグとリンク |
| SoftFunction, FunctionNode, NodeLink | 関数、そのステップとリンク |
| DataSource, AiModel | データ、モデル、エージェント |
| ClaudeRequest | 依頼とその結果 |

- データベースの中は何も暗号化されません。設計や依頼にパスワードを決して書かないでください。完成したプログラムのデータを守るには、プロジェクトにセキュリティライブラリを付け、データは自分で暗号化してください。
- プログラムはシェルを使わずに起動されるため、名前がコマンドとして読まれることはありません。
- 以前のバージョンのデータベースは、最初の起動時に更新されます。
- MCPSoftMaker が自動的に何かを送信することはありません。Claude Code、GitHub、パッケージマネージャーは、依頼したときにインターネットを使います。

### セキュリティ、暗号化、通信

プロジェクトには自前のセキュリティライブラリを付けられます。**外部パッケージなし**で、C# 用と Rust 用に書かれています。これは `<Name>.Security` としてプロジェクトにコピーされ（Rust では `security` モジュール）、DESIGN と FUNCTIONS のパレットにセキュリティの手順（暗号化、復号、ハッシュ、署名、署名の検証、鍵の交換、パスワードからの鍵の導出、さらに TCP サーバー、接続、送信、受信）が加わります。

| 部分 | 内容 |
| --- | --- |
| 暗号 | AES-256-GCM と ChaCha20-Poly1305（認証付き）、PBKDF2 パスワード、SHA-2、HMAC。C# ではさらに RSA-OAEP、ECDH、ECDSA |
| 後量子 | ML-KEM-768（FIPS 203）。自前の Keccak の上にゼロから書かれ、速い暗号と結ぶ封筒を備えます。C# と Rust のビルドはバイト単位で一致します |
| 通信 | IPv4 と IPv6 を同時に扱う TCP クライアントとサーバー。任意の安全モード付きで、C# では TLS、Rust では ML-KEM を鍵とするチャネルです |

C# の一般的な暗号は、プラットフォームに組み込まれた、検証済みの暗号技術を使います。後量子の ML-KEM とハッシュは自前なので、プログラムは外部の何にも依存しません。自前の暗号技術はこの製品のために提供されます。重要度の高い用途の前には監査してください。

C# プロジェクトは、最終化の際に**難読化して保護**することもできます。難読化はプログラムの平文の文字列を、コピー上で隠すので、あなた自身のソースは決して変更されません。改ざん防止は、シンボルなしの堅牢化した Release 版をビルドし、プログラムがデバッガーの下での実行を拒むようにし、自身のハッシュで封印します。マネージドプログラムは本当の秘密を守れないので、これらは気軽な改ざんや通常のデバッグを止めますが、根気強いリバースエンジニアは止められません。

### メール

FUNCTIONS パレットには **Email** グループがあり、プログラムはメールをクライアント、サーバー、またはその両方として扱えます。クライアントはメールボックスを開いて SMTP で送信し、IMAP または POP3 で読み、添付ファイル付きのメッセージを作成して配信します。サーバーは IPv4 と IPv6 で SMTP のメッセージを待ち受け、順に受け取ります。処理では、受信したメッセージはその各部に解析され、受信メールは送信者・件名・内容のルールで振り分けられます。Claude Code はこれらをプロジェクトのメールライブラリ（C# なら MailKit など）で書きます。プログラムを実行するまで何も送信されず、デザインは意図と名前だけを記録し、アカウントやパスワードは決して記録しません。

### 機器：USB、シリアルポート、MQTT

**IoT** のプラグは、プログラムを基板や計測器につなぎます：Arduino、ESP32、GPS 受信機、はかり。**SerialConnection** はポートと速度を選び、**SerialMonitor** は届いた行を表示します。各行で関数を開始できます。**SensorGauge** は値を表示し、**DeviceSwitch** は命令を送り、**DeviceTable** は機器を一覧にします。

- **Read sensor value** は名前で数値を取り出します：行 `temp=21.5;hum=48` の `temp`。
- ポート **Simulator** は実在しない機器です。温度、湿度、明るさ、GPS 位置を送るので、ハードウェアなしでプログラムを試せます。
- **Send over MQTT** と **Read from MQTT** は、サーバーを通じて接続機器と通信します：`mqtt://`、または暗号化された `mqtts://`。パスワードは環境変数に置きます。
- スマートフォンはアプリにシリアルポートを提供しません。そこでは MQTT を使います。MCPSoftMaker はこれらの部分を C# と Python で書きます。他の言語ではエージェントが書きます。

![SensorStation](../images/devices.png)

*DESIGN: SensorStation.*

### 地図と GPS 位置

**MapView** は、利用者が動かしたり拡大したりできる地図に、表の点を表示します。緯度、経度、名前のフィールドを指定します。**GpsInput** は入力された位置を確認し、**Read GPS position** は受信機を読み取り、**Distance between points** は距離をキロメートルで返し、**Show on map** は場所に印を付けます。

- 背景は OpenStreetMap のもので、インターネットが必要です。**Address of another background** には、`{z}`、`{x}`、`{y}` を含む別の地図サーバーのアドレスを指定できます。**None** では点だけを描きます。
- 地図の「© OpenStreetMap contributors」の表示は残し、多くの人にプログラムを渡す前に、サーバーの利用条件を読んでください。

## 20. ソースコードの構成

| フォルダー | 内容 |
| --- | --- |
| `src/MCPSoftMaker.Core` | データベース、デザイン、プロジェクトの書き出し、パッケージ、RUN、アプリ、モデル、エージェント、Git、Claude Code |
| `src/MCPSoftMaker` | ウィンドウ（Avalonia）と MCP サーバー |
| `src/MCPSoftMaker/Languages` | インターフェースの翻訳：言語ごとに 1 ファイルで、英語の文字がキーです |
| `Examples` | サンプル |
| `tests/MCPSoftMaker.Tests` | テスト |
| `Documents` | 11 言語のドキュメント、その画像、PDF ファイルを作成する `build.py` |

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

短時間のテストだけを実行するには、`--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"` を追加します。

## 21. 制限

- 設計は、プログラムの取り込み時にコードから読み取られます。その後のコードの変更は画面に表示されません。
- GitHub リポジトリは、先に GitHub で作成する必要があります。
- MCPSoftMaker が自分で書くプログラムは、第 11 章に挙げた C# のフレームワークでビルドして試しました。モバイル版はコンピューターでのみ試しました。
- MCPSoftMaker は GitHub Actions により Windows、Linux（Ubuntu）、macOS でビルド、インストール、テストされています。macOS では、各言語でレイアウトが同じかを確認するテスト（システムの文字計測に依存します）以外は、すべてのテストが実行されます。Linux と macOS では、ウィンドウを実際に手で操作した人はまだいません。FreeBSD など他の Unix システムには専用の .NET 11 が必要で、試していません。
- Linux と macOS では、**STOP** はウィンドウを持つファイナライズ済みプログラムを、保存の確認なしにすぐ終了します。
- 完成済みの 30 個のサンプルはビルドし、テストに合格しています。47 個のデザインはインポートを確認しましたが、そこから Claude Code が書くプログラムはテストしていません。
- RUN と FINALIZE は C#、Python、Rust のプロジェクトでテスト済みです。Node.js と Java のコマンドは各 README のものと同じですが、RUN からは試していません。
- Kivy のウィンドウと Android Java プロジェクトは実行していません。スマートフォンにインストールしたアプリはありません。コンピューター用の .NET MAUI は Windows で起動しましたが、Mac では試していません。
- Dockerfile と GitHub Actions のワークフローは実行していません。
- エージェントは模擬の Claude サーバーと Ollama サーバーでテストしました。
- 英語のインターフェースと英語のドキュメントが正式版です。翻訳は Claude が作成したもので、母語話者による確認は受けていません。
- MCPSoftMaker が書く Python のプログラムは、Windows と Python 3.13 で試しました。
- シリアルポートは模擬機器で、MQTT はテスト用サーバーで試しました。実際の基板や GPS 受信機は接続していません。
- PACKAGE のインストーラーは、3 つのシステム用を Windows で作成しました。Windows 用はインストールとアンインストールを試しました。Linux 用と macOS 用は起動していません。Rust のプログラム用は作成しておらず、Apple の署名は試していません。
- MCPSoftMaker と一緒に試したのは Claude Code だけです。ほかのエージェントは、2026 年 12 月時点の開発元のドキュメントに従って起動します。今後変わる可能性があります。
- 公開する前に、生成されたコードを必ず確認してテストしてください。

## 付録 A. フレームワークとそのコマンド

| Id | フレームワーク | 言語 | 種類 | ライセンス | コマンド |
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
| `axum-askama` | Axum と Askama のページ | Rust | Web server | MIT / Apache-2.0 | `cargo run` |
| `axum` | Axum | Rust | Web API | MIT | `cargo run` |
| `avalonia-mobile` | Avalonia: Android, iPhone and computer | C# | Mobile application | MIT | `dotnet run --project src/App.Desktop` |
| `maui` | .NET MAUI: Android and iPhone | C# | Mobile application | MIT | `dotnet build src/App -t:Run -f net11.0-android` |
| `pwa` | Blazor WebAssembly: web application that the phone installs | C# | Mobile application | MIT | `dotnet run --project src/App` |
| `kivy` | Kivy: Android, iPhone and computer | Python | Mobile application | MIT | `python -m app.main` |
| `expo` | React Native with Expo: Android and iPhone | TypeScript | Mobile application | MIT | `npm start` |
| `android-java` | Android views | Java | Mobile application | Apache-2.0 | `gradle installDebug` |
| `dioxus` | Dioxus：Android、iPhone、パソコン | Rust | Mobile application | MIT / Apache-2.0 | `cargo run` |

`App` はプロジェクトの名前です。Python または Node.js のプロジェクトでは、先にパッケージをインストールします。RUN が自動的に行います。

## 付録 B. プラグ

### 画面またはページのプラグ

| フィールド | プラグ |
| --- | --- |
| Display | **Label**, **ProgressBar**, **Image**, **TextViewer**, **Heading** (ページまたはその一部の見出し), **Badge** (状態を示す短い言葉), **Avatar** (人または会社の小さな画像), **Note** (読むだけの助言や説明) |
| Action | **Button**, **FileDialog**, **AddButton** (追加する関数を開始), **SaveButton** (フォームを保存する関数を開始), **DeleteButton** (選んだ行を削除する関数を開始), **SearchButton** (行を探す関数を開始), **RefreshButton** (データを読み直す), **PrintButton** (印刷する関数を開始), **ExportButton** (ファイルを書く関数を開始) |
| Input | **TextBox**, **PasswordBox**, **TextArea**, **CheckBox**, **RadioButton**, **ComboBox**, **DatePicker**, **Slider** |
| Data | **ListBox**, **DataGrid**, **TreeView**, **Chart**, **FileViewer**, **SummaryTable** (合計のある短い表), **RecentList** (表の最新の行), **FavoriteList** (利用者が残すと決めた行) |
| Structure | **Panel**, **Tabs**, **Menu**, **StatusBar**, **CardPanel** (関連するものを囲む枠), **GroupBox** (同じ話題の欄と見出し), **Sidebar** (画面の横の領域), **Header** (画面の上の領域), **Toolbar** (よく使うボタンの領域), **DetailPane** (選んだ行を示す領域) |
| Service | **Scheduler**, **WebRequest**, **ServiceSwitch** (プログラムのサービスを切り替える), **ConnectionState** (サービスが応答するかを示す), **ServerAddress** (利用者が入力するサービスのアドレス), **SyncButton** (サービスに最新データを求める), **ServiceLog** (サービスの応答), **ServiceTable** (プログラムが使うサービスの表) |
| AI | **AiModel**, **AiChat**, **PromptBox** (AIへの質問や指示), **AnswerBox** (AIの答え), **AskButton** (質問をAIに送る), **ModelPicker** (回答するモデル), **AnswerHistory** (以前の質問と回答), **CreativitySlider** (回答の自由さ) |
| Finance | **PortfolioTable** (保有銘柄とその取得額、評価額、損益), **BudgetTable** (月ごとの予算と差額), **LedgerTable** (会計仕訳：借方は常に貸方と等しい), **LoanCalculator** (ローンの返済額と返済計画), **CurrencyConverter** (指定した日付のレートで換算した金額), **AmountInput** (入力中に確認される金額), **TransactionTable** (入出金), **ExpenseTable** (日付と種類のある支出) |
| Science | **FunctionPlot** (1 つ以上の関数の曲線。拡大縮小と、ポインター位置の値の表示), **ScatterPlot** (誤差範囲と近似曲線を伴う測定点), **Histogram** (データ系列の分布。階級数を指定), **Heatmap** (色で表した値の表。目盛り付き), **SurfacePlot** (ポインターで回転する 3 次元の曲面), **SpectrumPlot** (信号の各周波数の振幅), **FormulaEditor** (ユーザーが書き、入力中に確認される数式。解析されるだけで、コードとして実行されることはありません), **MatrixGrid** (ユーザーが入力する行列), **UnitConverter** (単位付きの値を正確に換算), **StatisticsPanel** (データ系列の要約：個数、平均、中央値、偏差、四分位数), **SimulationView** (時間とともに変化するモデルの描画：開始、一時停止、ステップ、速度), **SensorInput** (機器から読み取った測定値。時刻と単位付き), **MoleculeViewer** (MOL または PDB ファイルから読み取った 3 次元の分子) |
| Administration | **LoginForm** (名前とパスワード。エラーとサインインの進行状況を表示), **UserTable** (プログラムのユーザー：検索、追加、無効化), **RoleMatrix** (役割ごとの権限), **AuditLog** (誰が、何を、いつ行ったか。読み取り専用で、変更はできません), **CalendarView** (予定の入ったカレンダー：日、週、月), **ApprovalList** (承認または却下する申請。コメント付き), **DocumentList** (ドキュメントとそのバージョン、検索), **InvoiceEditor** (請求書または見積書：明細、税、合計), **EmployeeTable** (従業員とその記録), **StockTable** (在庫。最小値を下回ると警告), **SignatureBox** (ポインターまたは指で描く署名), **KpiTile** (重要な数値 1 つとその変化), **PrintPreview** (印刷または PDF 保存時のページ表示), **SettingsForm** (プログラムの設定。保存前に確認) |
| Video and audio | **VideoPlayer** (再生、一時停止、コマ送り、時間表示のある動画), **Timeline** (動画と音声のトラック：クリップの移動、カット、トリミング。再生ヘッド付き), **MediaBin** (サムネイルと長さが表示される、タイムラインにドラッグできるインポート済みファイル), **WaveformView** (音の波形。一部を選択するためのもの), **AudioMixer** (トラックごとの音量、バランス、ミュート、ソロ), **Equalizer** (各周波数帯のレベル), **LevelMeter** (音のレベル。大きすぎるときは表示で知らせます), **EffectsPanel** (選択したクリップのエフェクトとその設定), **TransitionsPanel** (2 つのクリップ間のトランジション), **ColorPanel** (画像の色。変更前と変更後の表示付き), **SubtitleEditor** (SRT または VTT で読み込み、保存する字幕), **RecorderPanel** (ユーザーが選び、見えている音源や映像を録画、録音します), **ExportPanel** (結果を書き出します。進行状況を表示し、停止できます) |
| Games | **GameCanvas** (ゲームを描画する領域。固定の時間間隔), **SpriteView** (アニメーションと移動範囲を持つ、動く画像), **TileMap** (タイルで作られたマップ。プレイヤーを止めるタイルを含みます), **Hud** (ゲームの上に描かれる情報), **HealthBar** (キャラクターの体力またはエネルギー), **Inventory** (プレイヤーの持ち物：使う、移動する、捨てる), **Minimap** (プレイヤーの位置を示す小さなマップ), **DialogueBox** (キャラクターのせりふとプレイヤーの返答), **VirtualJoystick** (タッチスクリーン上のジョイスティック), **GameMenu** (最初のメニューと一時停止メニュー), **LevelSelector** (レベル。まだロックされているものを含みます), **ScoreBoard** (ハイスコア) |
| Mathematics | **NumberInput** (利用者が入力する数値。入力中に確認します), **ResultBox** (計算の結果。読み取り専用です), **EquationEditor** (利用者が書き、本のように表示される方程式), **GeometryCanvas** (利用者が動かす点、直線、円、角), **VectorGrid** (利用者が記入するベクトル), **GraphCanvas** (点と線のグラフと最短経路), **PercentInput** (入力中に確認されるパーセント), **NumberSeries** (数の列、1行に1つ) |
| Physics | **QuantityInput** (物理量：数値と、ヒントに示す単位), **CircuitEditor** (電気回路：部品、配線、電圧、電流), **OscilloscopeView** (時間に対する信号。周期と振幅付き), **TrajectoryView** (動く物体の経路。速度と力付き), **OpticsBench** (レンズと鏡を通る光線), **InstrumentDial** (計器の目盛り。限界と警告付き), **MeasurementTable** (時刻のある測定値), **QuantitySlider** (2つの限界の間でマウスで変える量) |
| Biology | **SequenceEditor** (利用者が入力または貼り付けた DNA、RNA、タンパク質の配列), **SequenceAlignment** (整列した配列。違いを色で示します), **SpeciesTree** (種や配列の間の系統樹), **MicroscopeView** (縮尺付きの顕微鏡画像。細胞を測り、数えます), **PlateGrid** (ウェルプレート。各ウェルの試料と値付き), **PopulationPlot** (1 つ以上の個体群の時間に対する増殖), **SampleTable** (日付と由来のある試料), **SpeciesPicker** (表から選ぶ種) |
| Communication | **ConversationList** (利用者の会話。新しいものが先です), **MessageList** (会話のメッセージ。時間順です), **MessageBox** (利用者が書く複数行のメッセージ), **ContactPicker** (連絡先から選ぶ相手), **CallPanel** (音声またはビデオ通話。通話時間付き), **PresenceLight** (オンライン、取り込み中、離席中を示します), **SubjectBox** (メッセージの件名), **AttachmentList** (メッセージに付くファイル) |
| IoT | **SensorGauge** (最小値と最大値の間でのセンサーの値), **DeviceSwitch** (機器のランプ、モーター、リレーをオンまたはオフにします), **DeviceTable** (テーブルにある接続機器), **SerialConnection** (機器のシリアルまたは USB ポートを選んで接続します：Arduino、ESP32、GPS 受信機、計測器), **SerialMonitor** (機器が送る行。それぞれの行で関数を開始できます), **DevicePicker** (登録済みから選ぶ機器), **CommandBox** (機器に送る命令), **ThresholdSlider** (警報が始まる限界), **BatteryLevel** (機器に残る充電), **AlarmLight** (限界を超えたかを示す) |
| Maps | **MapView** (テーブルの GPS 地点を示す地図。ユーザーは移動、拡大、地点の選択、場所の目印ができます), **GpsInput** (ユーザーが入力する GPS 位置：緯度と経度を確認します), **PlacePicker** (保存済みから選ぶ場所), **PlaceList** (表にある保存済みの場所), **RouteTable** (旅程の区間と距離), **AddressInput** (利用者が入力する住所), **DistanceBox** (キロメートルでの距離), **RadiusSlider** (場所の周りを探す範囲) |

### モバイルアプリの追加プラグ

| フィールド | プラグ |
| --- | --- |
| Mobile | **AppBar** (上部のバー：戻る、タイトル、操作), **BottomTabs** (下部に並ぶ主な画面), **Drawer** (横からスライドするメニュー), **FloatingButton** (画面の主な操作), **SwipeList** (下に引くと更新され、項目をスライドすると操作が表示されるリスト), **CameraView** (カメラ。初めて使うときに許可を求めます), **BarcodeScanner** (QR コードまたはバーコードを読み取ります), **MotionSensor** (スマートフォンの動きと方向), **Notification** (通知。アプリが閉じているときも届きます), **BiometricLogin** (システムを通じた指紋または顔によるサインイン), **ShareButton** (テキストまたはファイルを別のアプリに送ります) |

### Web API のプラグ

| フィールド | プラグ |
| --- | --- |
| Endpoint | **GET**, **POST**, **PUT**, **PATCH**, **DELETE**, **HEAD**, **SEARCH**, **OPTIONS** |

## 付録 C. 関数のステップ

| フィールド | ステップ | 動作 |
| --- | --- | --- |
| General | Event | 関数を開始します：コントロールのイベント、リクエスト、プログラムの起動 |
| General | Read value | コントロールまたはリクエストのパラメーターを読み取ります |
| General | Set value | コントロールまたは応答を変更します |
| General | Open screen | 画面またはページを表示します |
| General | Close screen | 画面を閉じます |
| General | Read data | データベースまたはファイルを読み取ります |
| General | Write data | データを追加または変更します |
| General | Delete data | データを削除します |
| General | Condition | 経路を選びます：リンクに yes と no という名前を付けます |
| General | Loop | 次のステップを繰り返します |
| General | Calculate | 結果を計算します |
| General | Call API | Web サービスを呼び出します |
| General | Ask model | プロジェクトの AI モデルにテキストを送ります |
| General | Run agent | プロジェクトの AI エージェントにタスクを与えます |
| Science | Statistics | 平均、偏差、相関、検定 |
| Science | Solve equation | 方程式または連立方程式を解く値を求めます |
| Science | Fit curve | 測定点に最も近い曲線を求めます |
| Science | Transform signal | フィルター、スペクトル、平滑化 |
| Science | Simulate | モデルの次の状態を計算します |
| Science | Convert units | 値の単位を変更します |
| Science | Read measurements | 機器または測定ファイルを読み取ります |
| Science | Compute average | 値の平均：(First + Second) / 2 |
| Administration | Check permission | ユーザーに権限がない場合に停止します |
| Administration | Approve or refuse | 決定と、それを行った人を記録します |
| Administration | Write audit log | 誰が、何を、いつ行ったかを記録します |
| Administration | Create PDF | 印刷または送付する文書を作成します |
| Administration | Send email | ユーザーが確認した後にメッセージを送ります |
| Administration | Schedule task | 次のステップを後で、または定期的に実行します |
| Administration | Back up data | データをコピーし、コピーを確認します |
| Administration | Create task | 日付付きの作業を表に加える |
| Finance | Calculate loan | ローンの返済額と返済計画 |
| Finance | Convert currency | 指定した日付のレートを使います |
| Finance | Value portfolio | 保有銘柄の評価額、損益、リスク |
| Finance | Post entry | 会計仕訳を記録します：借方と貸方は等しい |
| Finance | Compute tax | 金額にかかる税：Amount * Rate / 100 |
| Finance | Compute discount | 割引後の価格：Price * (1 - Discount / 100) |
| Finance | Record payment | 支払いを表に加える |
| Finance | Find invoices | 条件に合う請求書を探す |
| Video and audio | Import media | 動画、音声、画像とそのプロパティを読み取ります |
| Video and audio | Cut clip | 元のファイルを変更せずに、クリップの一部を残します |
| Video and audio | Join clips | トランジションを付けてクリップを順番に並べます |
| Video and audio | Apply effect | クリップの画像または音を変更します |
| Video and audio | Mix audio | それぞれのレベルで音を合成します |
| Video and audio | Add subtitles | 時間を指定してテキストを追加します |
| Video and audio | Export media | 進行状況を表示しながら最終ファイルを書き出します |
| Video and audio | Add to playlist | 再生リストの表にファイルを加える |
| Games | Game loop | 時間間隔ごとに次のステップを繰り返します |
| Games | Read player input | キーボード、マウス、ゲームパッド、タッチ |
| Games | Move object | 速度に基づいて位置を変更します |
| Games | Detect collision | どのオブジェクトが互いに接触しているかを知らせます |
| Games | Create object | 敵、弾、アイテムを追加します |
| Games | Change score | 得点、ライフ、レベル |
| Games | Play sound | 音楽または効果音 |
| Games | Save game | プレイヤーの進行状況を保存します |
| Mobile | Take picture | スマートフォンのカメラまたはギャラリー |
| Mobile | Read position | スマートフォンの位置（ユーザーが許可した場合） |
| Mobile | Send notification | スマートフォンへのメッセージ。今すぐ、または後で |
| Mobile | Vibrate | 手に伝わる短い合図 |
| Mobile | Share | テキストまたはファイルを別のアプリに渡します |
| Mobile | Load from server | ウェブサービスの最新データを読む |
| Mobile | Save on the phone | ネットワークなしでも値を残す |
| Mobile | Show alert | 画面の上で利用者に知らせる |
| Security | Encrypt data | 古典暗号または後量子暗号で、テキストやバイト列を暗号化する |
| Security | Decrypt data | 暗号化されたデータを読み戻す |
| Security | Hash data | SHA-2 でデータのフィンガープリントを計算する |
| Security | Sign data | 秘密鍵でデータに署名する |
| Security | Check signature | 公開鍵に対して署名を検証する |
| Security | Exchange key | 相手と共有鍵を取り決める |
| Security | Key from password | PBKDF2 でパスワードから鍵を導出する |
| Security | Start TCP server | 任意の安全モード付きで、IPv4 と IPv6 で接続を待ち受ける |
| Security | Connect over TCP | 任意の安全モード付きで、サーバーへの接続を開く |
| Security | Send over TCP | 接続上でメッセージを送る |
| Security | Receive over TCP | 接続から次のメッセージを読む |
| Email | Open mailbox | SMTP、IMAP または POP3 でクライアントとしてメールボックスに接続 |
| Email | Fetch email | フィルターを使ってメールボックスからメッセージを読み取り |
| Email | Compose email | 本文と添付ファイルを持つメッセージを作成 |
| Email | Deliver email | 作成したメッセージを接続を通じて送信 |
| Email | Parse email | 受信したメッセージをその各部に解析 |
| Email | Filter email | 受信メッセージをルールで振り分け |
| Email | Start email server | IPv4 と IPv6 で SMTP のメッセージを受信 |
| Email | Receive email | サーバーが受信した次のメッセージを取得 |
| Mathematics | Evaluate formula | 前のステップで利用者が入力した数式を計算します |
| Mathematics | Derive or integrate | 関数の傾き、または曲線の下の面積 |
| Mathematics | Compute matrices | 大きさを確認してから、積、逆行列、行列式を求めます |
| Mathematics | Find shortest way | グラフの 2 点間の最も近い経路 |
| Mathematics | Draw random numbers | 2 つの限界の間の数。試行やゲームに使います |
| Mathematics | Compute percentage | 全体の一部：Part / Total * 100 |
| Mathematics | Round number | 桁を減らす：round(Price, 2) |
| Mathematics | Compare numbers | 最大または最小：max(First, Second) |
| Physics | Compute motion | 力から求める物体の次の位置と速度 |
| Physics | Compute circuit | 回路の各部分の電圧と電流 |
| Physics | Trace light | レンズと鏡を通る光の道筋 |
| Physics | Compute wave | 各場所、各時刻での波の高さ |
| Physics | Compute force | 質量×加速度：Mass * 9.81 |
| Physics | Compute energy | 動く物体のエネルギー：0.5 * Mass * Speed ^ 2 |
| Physics | Compute pressure | 面にかかる力：Force / Area |
| Physics | Convert temperature | 摂氏から華氏へ：Celsius * 9 / 5 + 32 |
| Biology | Read sequence | FASTA ファイルなど、DNA、RNA、タンパク質の配列を読みます |
| Biology | Align sequences | 2 つの配列に共通する部分を見つけます |
| Biology | Translate sequence | DNA を RNA に、そしてタンパク質に変えます |
| Biology | Count cells | 画像の細胞を数え、測ります |
| Biology | Compute growth | 増殖と限界から求める個体群の次の大きさ |
| Biology | Record observation | 見たことを日付と共に表に残す |
| Biology | Find sample | 条件に合う試料を探す |
| Biology | Compute concentration | 体積中の量：Mass / Volume |
| Communication | Send message | 暗号化された接続で、人やグループにメッセージを送ります |
| Communication | Receive messages | 会話の新しいメッセージを読みます |
| Communication | Start call | 利用者がマイクとカメラを許可した後、相手を呼び出します |
| Communication | Send file | 利用者が選んだファイルを、進み具合を示しながら送ります |
| Communication | Add contact | 連絡先の表に人を加える |
| Communication | Find contact | 連絡先の表で人を探す |
| Communication | Delete message | 選んだメッセージを消す |
| Communication | Invite by email | 招待状を入れてメールソフトを開く |
| IoT | List serial ports | コンピューターのシリアルと USB ポートの名前、1 行に 1 つ |
| IoT | Open serial port | 機器を接続します：Arduino、ESP32、GPS 受信機、はかり、計測器 |
| IoT | Close serial port | 機器を切断します |
| IoT | Send over serial | 機器に 1 行送ります。例：LED ON |
| IoT | Read serial line | 届いた行、または次の行 |
| IoT | Read sensor value | 機器が送った内容から数値を取ります。例：temp=21.5 |
| IoT | Send over MQTT | MQTT サーバーを通して接続機器にメッセージを送ります |
| IoT | Read from MQTT | 接続機器の次のメッセージを待ちます |
| IoT | Record measurement | センサーの値を表に残す |
| IoT | Read last measurements | 残された値を読む |
| IoT | Convert measurement | 生の値を単位へ：Raw * 3.3 / 4095 |
| IoT | Call device | ウェブアドレスを持つ機器に尋ねる |
| IoT | Switch device | MQTTサーバー経由で機器を切り替える |
| Maps | Read GPS position | GPS 受信機、行、または入力された位置の緯度と経度 |
| Maps | Distance between points | 地球の表面に沿った 2 つの GPS 位置の間のキロメートル |
| Maps | Show on map | 地図に位置の目印を付けて表示します |
| Maps | Save place | 位置を名前と共に表に残す |
| Maps | Find places | 条件に合う保存済みの場所を読む |
| Maps | Delete place | 選んだ場所を消す |
| Maps | Compute travel time | 移動の時間数：Distance / Speed |
| Maps | Convert distance | キロメートルからマイルへ：Kilometers * 0.621371 |
| General | Show message | ユーザーに知らせます |
| General | Instruction | その他のステップ。自分の言葉で記述します |

## 付録 D. オプションのコンポーネント

| 言語 | コンポーネント | ライセンス |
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
| C# | QuestPDF | **有料**：商用。条件付きで無料のコミュニティ版あり |
| C# | Telerik UI | **有料**：商用 |
| C# | DevExpress | **有料**：商用 |
| C# | Syncfusion | **有料**：商用。条件付きで無料のコミュニティ版あり |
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
| TypeScript | AG Grid Enterprise | **有料**：商用 |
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

## 付録 E. インターフェースの用語

インターフェースの用語の英語（画像と同じ）と、右上で日本語を選んだときの表示です。

| English | 日本語 |
| --- | --- |
| ACTIONS | 操作 |
| ADD OR CHANGE | 追加・変更 |
| ADD READY-MADE SCREENS | 既製の画面を追加 |
| ADD TO PROJECT | プロジェクトに追加 |
| ADD TO THE NEW PROJECT | 新しいプロジェクトに追加 |
| ADD TO THE PROJECT | プロジェクトに追加 |
| AGENTS | エージェント |
| AI | AI |
| ALL GROUPS | すべてのグループ |
| ANOTHER QUESTION | 別の質問 |
| APPLICATIONS | アプリケーション |
| ASK AI TO FIX | AI に修正を依頼 |
| Ask an AI for help | AIに助けてもらう |
| BACK | 戻る |
| Biology | 生物 |
| BROWSE | 参照 |
| CallPanel | 通話パネル |
| CANCEL | キャンセル |
| CHECK | 確認 |
| CircuitEditor | 回路エディター |
| CODE AGENT | コードAI |
| COLORS | 色 |
| CLAUDE TOOLS | CLAUDE ツール |
| CLOSE | 閉じる |
| Communication | 通信 |
| ContactPicker | 連絡先の選択 |
| CONTENT | 内容 |
| ConversationList | 会話の一覧 |
| CREATE ITS SCREENS | 画面を作成 |
| CREATE PROJECT | プロジェクトを作成 |
| CREATE REST API SERVER | REST API サーバーを作成 |
| CREATE THE FILE | ファイルを作成 |
| CREATE | 作成 |
| Dark blue | 暗い青 |
| Dark mode | ダークモード |
| DATA | データ |
| DECLINE AND QUIT | 拒否して終了 |
| DEFINITION | 定義 |
| DELETE FUNCTION | 関数を削除 |
| DELETE LINK | リンクを削除 |
| DELETE SCREEN | 画面を削除 |
| DELETE THE TABLE | テーブルを削除 |
| DELETE | 削除 |
| DESIGN | 設計 |
| DeviceSwitch | 機器スイッチ |
| DeviceTable | 機器の表 |
| DUPLICATE | 複製 |
| EASY | かんたん |
| EASY ASSISTANCE | かんたんアシスト |
| EquationEditor | 方程式エディター |
| EXAMPLES | 例 |
| EXECUTE | 実行 |
| EXPERT | 上級 |
| EXPORT DESIGN ONLY | 設計のみ書き出し |
| EXPORT | 書き出し |
| FILE | ファイル |
| FINALIZE | 仕上げ |
| FOLDER MISSING | フォルダーなし |
| FUNCTIONS | 関数 |
| GENERATE | 生成 |
| GeometryCanvas | 幾何の図 |
| GO TO THE NEXT PAGE | 次のページへ進む |
| GpsInput | GPS 入力 |
| GraphCanvas | グラフ図 |
| I ACCEPT | 同意する |
| IMPORT A PROGRAM | プログラムを取り込む |
| Light blue | 明るい青 |
| Light mode | ライトモード |
| MAKE SOMETHING ELSE HERE | ここで別のものを作る |
| Maps | 地図 |
| NEW MODEL | 新しいモデル |
| CARD | カード |
| PUT IT IN THE FIELD | 欄に入れる |
| SensorGauge | センサーゲージ |
| SerialConnection | シリアル接続 |
| SerialMonitor | シリアルモニター |
| Show the links | リンクを表示 |
| TRAIN AGAIN OR CHANGE | 再学習または変更 |
| PLUG IT IN A SCREEN | 画面に入れる |
| TOOL OF THE AGENTS | エージェントのツール |
| OPEN ITS PAGE | ページを開く |
| OPEN IT IN OLLAMA | OLLAMA で開く |
| VOTE | 投票 |
| Run the tests of the program first | 先にプログラムのテストを実行する |
| IMPORT A PROJECT | プロジェクトを取り込む |
| IMPORT THIS EXAMPLE | この例を取り込む |
| IMPORT | 取り込む |
| IN PROGRESS | 作業中 |
| INSTALL | インストール |
| InstrumentDial | 計器の目盛り |
| LAUNCH | 起動 |
| LEAVE FOR THE AGENT | エージェントに残す |
| LINKS | リンク |
| LIST INSTALLED | 一覧を表示 |
| LIVE PREVIEW | ライブプレビュー |
| LOCK | ロック |
| LOCKED | ロック中 |
| Mathematics | 数学 |
| MessageBox | メッセージ欄 |
| MessageList | メッセージ一覧 |
| MicroscopeView | 顕微鏡ビュー |
| MODELS | モデル |
| NEW DATABASE | 新しいデータベース |
| NEW FIELD | 新しいフィールド |
| NEW FUNCTION | 新しい関数 |
| NEW INDEX | 新しいインデックス |
| NEW PROJECT | 新しいプロジェクト |
| NEW TABLE | 新しいテーブル |
| NEW VERSION | 新しい版 |
| NEXT | 次へ |
| NO | いいえ |
| NumberInput | 数値入力欄 |
| OPEN EDITOR | エディターを開く |
| OPEN IN BROWSER | ブラウザーで開く |
| OPEN WORKSPACE | ワークスペースを開く |
| OPEN | 開く |
| OpticsBench | 光学台 |
| OscilloscopeView | オシロスコープ |
| PACKAGE | パッケージ |
| PALETTE | パレット |
| Physics | 物理 |
| PlateGrid | ウェルプレート |
| PopulationPlot | 個体群の曲線 |
| PresenceLight | 在席ランプ |
| PROJECT | プロジェクト |
| PROJECTS | プロジェクト |
| PROPERTIES | プロパティ |
| QuantityInput | 物理量入力欄 |
| QUICK CREATION | クイック作成 |
| READ THE FILE | ファイルを読む |
| REFRESH | 再読み込み |
| REMOVE | 取り除く |
| RENAME | 名前の変更 |
| ResultBox | 計算結果 |
| RUN | 実行 |
| RUNNING | 実行中 |
| SAVE | 保存 |
| SequenceAlignment | 配列の整列 |
| SequenceEditor | 配列エディター |
| SIMPLE | シンプル |
| SOURCE FOLDER | ソースフォルダー |
| SpeciesTree | 種の系統樹 |
| SQL OF THE DESIGN | 設計の SQL |
| SQL | SQL |
| START AGAIN | 最初からやり直す |
| START TRAINING | 学習を開始 |
| START WITH THIS SCREEN | この画面から始める |
| STOP | 停止 |
| STRUCTURE | 構造 |
| SYNCHRONIZE | 同期 |
| TEST | テスト |
| TrajectoryView | 軌道 |
| TRY THIS FUNCTION | この機能を試す |
| TRY THIS SCREEN | この画面を試す |
| TRY | 試す |
| UNLOCK | 解除 |
| UPDATE THE FILE | ファイルを更新 |
| VectorGrid | ベクトル表 |
| VIEW PAGE | ページを見る |
| VIEW PROCESS | プロセスを見る |
| VIEW SCREEN | 画面を見る |
| VIEW | 階層 |
| VIEWER | ビューアー |
| WHOLE DESIGN | 設計全体 |
| WIDE VIEW | 広い表示 |
| WORKING PROGRAM | 動作するプログラム |
| WRITE THE PROGRAM | プログラムを書く |
| WRITE WITH AI | AI で書く |
| YES | はい |
| AiChat | AI チャット |
| AiModel | AI モデル |
| AppBar | アプリバー |
| ApprovalList | 承認リスト |
| AudioMixer | 音声ミキサー |
| AuditLog | 監査ログ |
| BarcodeScanner | バーコード読取 |
| BiometricLogin | 生体認証 |
| BottomTabs | 下部タブ |
| BudgetTable | 予算表 |
| Button | ボタン |
| CalendarView | カレンダー |
| CameraView | カメラ |
| Chart | グラフ |
| CheckBox | チェックボックス |
| ColorPanel | カラーパネル |
| ComboBox | ドロップダウン |
| Condition | 条件 |
| CurrencyConverter | 通貨換算 |
| DataGrid | 表 |
| DatePicker | 日付選択 |
| DialogueBox | 会話ボックス |
| DocumentList | 文書リスト |
| Drawer | 引き出しメニュー |
| EffectsPanel | エフェクト |
| EmployeeTable | 従業員表 |
| Equalizer | イコライザー |
| Event | イベント |
| ExportPanel | 書き出しパネル |
| FileDialog | ファイル選択 |
| FileViewer | ファイル表示 |
| Finalize | 仕上げ |
| FloatingButton | フローティングボタン |
| FormulaEditor | 数式エディター |
| FunctionPlot | 関数グラフ |
| GameCanvas | ゲーム画面 |
| GameMenu | ゲームメニュー |
| GitHub repository | GitHub リポジトリ |
| HealthBar | 体力バー |
| Heatmap | ヒートマップ |
| Histogram | ヒストグラム |
| Hud | ゲーム情報 |
| Image | 画像 |
| Instruction | 命令 |
| Inventory | 持ち物 |
| InvoiceEditor | 請求書エディター |
| KpiTile | 指標タイル |
| Label | ラベル |
| LedgerTable | 仕訳帳 |
| LevelMeter | 音量メーター |
| LevelSelector | レベル選択 |
| ListBox | リスト |
| LoanCalculator | ローン計算 |
| LoginForm | サインインフォーム |
| Loop | 繰り返し |
| MCP server | MCP サーバー |
| MapView | 地図 |
| MatrixGrid | 行列 |
| MediaBin | 取り込んだ素材 |
| Menu | メニュー |
| Minimap | ミニマップ |
| MoleculeViewer | 分子表示 |
| MotionSensor | モーションセンサー |
| Notification | 通知 |
| Objects of the project | プロジェクトのオブジェクト |
| Opened by | 開く操作 |
| Panel | パネル |
| PasswordBox | パスワード入力 |
| PortfolioTable | ポートフォリオ表 |
| PrintPreview | 印刷プレビュー |
| ProgressBar | 進行状況バー |
| RadioButton | ラジオボタン |
| RecorderPanel | 録画パネル |
| RoleMatrix | 役割の表 |
| ScatterPlot | 散布図 |
| Scheduler | スケジューラー |
| ScoreBoard | スコア表 |
| SensorInput | センサー入力 |
| SettingsForm | 設定フォーム |
| ShareButton | 共有ボタン |
| SignatureBox | 署名欄 |
| SimulationView | シミュレーション表示 |
| Slider | スライダー |
| SpectrumPlot | スペクトル |
| SpriteView | スプライト |
| Start from | 開始点 |
| StatisticsPanel | 統計パネル |
| StatusBar | ステータスバー |
| StockTable | 在庫表 |
| SubtitleEditor | 字幕エディター |
| SurfacePlot | 3D 曲面 |
| SwipeList | スワイプリスト |
| Tabs | タブ |
| Text | テキスト |
| TextArea | 複数行テキスト |
| TextBox | テキスト入力 |
| TextViewer | テキスト表示 |
| TileMap | タイルマップ |
| Timeline | タイムライン |
| TransitionsPanel | トランジション |
| TreeView | ツリー |
| UnitConverter | 単位換算 |
| UserTable | ユーザー表 |
| VideoPlayer | 動画プレーヤー |
| VirtualJoystick | 仮想スティック |
| WaveformView | 波形 |
| WebRequest | Web リクエスト |
| What it does | 動作の説明 |
| Working programs | 動作するプログラム |

## 付録 F. プロパティ

名前、テキスト、大きさ以外の、各オブジェクトのプロパティ。空のプロパティは Claude Code が決めます。

| オブジェクト | PROPERTIES |
| --- | --- |
| デスクトップアプリの画面 | **Title** (タイトル), **Background color** (背景の色), **Color theme** (配色テーマ), **First screen** (最初の画面), **Sign-in required** (サインインが必要), **Role allowed** (許可する役割), **When it opens** (開くとき), **The user can resize it** (ユーザーが大きさを変更できる), **Place at the opening** (開くときの位置), **Maximized at the opening** (開くとき最大化), **Close button** (閉じるボタン), **Icon** (アイコン), **Background image** (背景画像), **Smallest width** (最小の幅), **Smallest height** (最小の高さ), **Scroll bars when needed** (必要なときのスクロールバー), **When it closes** (閉じるとき), **Ask before losing changes** (変更を失う前に確認), **Refresh every, in seconds** (更新の間隔（秒）), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
| 画面間のリンク | **How it opens** (開き方), **Close the first screen** (最初の画面を閉じる), **The user can go back** (ユーザーが戻れる), **Transition** (切り替え効果), **Values to pass, one per line** (渡す値、1 行に 1 つ), **Only when** (次の場合のみ), **Question before the action** (操作の前の質問), **Keyboard shortcut** (ショートカットキー), **Role allowed** (許可する役割), **Duration of the transition in milliseconds** (切り替えの長さ（ミリ秒）), **Values to bring back, one per line** (持ち帰る値（1 行に 1 つ）), **Load the second screen in advance** (2 番目の画面を先に読み込む), **Message when it is refused** (拒否されたときのメッセージ), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
| すべてのプラグ | **Font size** (文字の大きさ), **Bold** (太字), **Alignment** (配置), **Text color** (文字の色), **Background color** (背景の色), **When the window grows** (ウィンドウが大きくなるとき), **Visible** (表示), **Enabled** (有効), **Tooltip** (ツールチップ), **Tab order** (タブの順番), **Font** (フォント), **Italic** (斜体), **Border color** (枠線の色), **Border thickness** (枠線の太さ), **Rounded corners** (角の丸み), **Opacity in percent** (不透明度（パーセント）), **Inner margin** (内側の余白), **Pointer** (ポインター), **Visible only when** (次の場合のみ表示), **Enabled only when** (次の場合のみ有効), **Message when the value is refused** (値が拒否されたときのメッセージ), **Keep the value for the next start** (次回の起動まで値を保持), **Name for screen readers** (スクリーンリーダー用の名前), **Identifier for the tests** (テスト用の識別子), **Remarks for the developer** (開発者へのメモ) |
| Label<br>ラベル | **Data shown** (表示するデータ), **On several lines** (複数行に表示) |
| Button<br>ボタン | **Question before the action** (操作の前の質問), **Keyboard shortcut** (ショートカットキー), **Started by Enter** (Enter で実行), **Role allowed** (許可する役割) |
| TextBox<br>テキスト入力 | **Data shown** (表示するデータ), **Value at the start** (最初の値), **Hint in the empty field** (空欄のヒント), **Required** (必須), **Read only** (読み取り専用), **Maximum length** (最大の長さ), **Format to check** (確認する形式) |
| PasswordBox<br>パスワード入力 | **Hint in the empty field** (空欄のヒント), **Required** (必須), **Minimum length** (最小の長さ) |
| TextArea<br>複数行テキスト | **Data shown** (表示するデータ), **Value at the start** (最初の値), **Hint in the empty field** (空欄のヒント), **Required** (必須), **Read only** (読み取り専用), **Maximum length** (最大の長さ) |
| CheckBox<br>チェックボックス | **Data shown** (表示するデータ), **Checked at the start** (最初から選択) |
| RadioButton<br>ラジオボタン | **Data shown** (表示するデータ), **Checked at the start** (最初から選択), **Group** (グループ) |
| ComboBox<br>ドロップダウン | **Data shown** (表示するデータ), **Table** (テーブル), **Items, one per line** (項目、1 行に 1 つ), **Value at the start** (最初の値), **Required** (必須), **Other values allowed** (他の値も可能) |
| ListBox<br>リスト | **Table** (テーブル), **Items, one per line** (項目、1 行に 1 つ), **Several choices** (複数選択) |
| DataGrid<br>表 | **Table** (テーブル), **Columns, one per line** (列、1 行に 1 つ), **Sort by column** (列で並べ替え), **Filter** (フィルター), **Read only** (読み取り専用), **Several choices** (複数選択), **Rows per page** (1 ページの行数) |
| TreeView<br>ツリー | **Table** (テーブル), **Items, one per line** (項目、1 行に 1 つ), **Several choices** (複数選択) |
| DatePicker<br>日付選択 | **Data shown** (表示するデータ), **Required** (必須), **First date** (最初の日付), **Last date** (最後の日付) |
| Slider<br>スライダー | **Data shown** (表示するデータ), **Minimum** (最小), **Maximum** (最大), **Value at the start** (最初の値), **Step size** (刻み幅) |
| ProgressBar<br>進行状況バー | **Data shown** (表示するデータ), **Minimum** (最小), **Maximum** (最大), **Value at the start** (最初の値) |
| Image<br>画像 | **File** (ファイル), **Size of the image** (画像の大きさ), **Description for screen readers** (読み上げソフト用の説明) |
| Chart<br>グラフ | **Table** (テーブル), **Kind of chart** (グラフの種類), **Horizontal axis** (横軸), **Vertical axis** (縦軸), **Legend** (凡例), **Refresh every, in seconds** (更新の間隔（秒）) |
| TextViewer<br>テキスト表示 | **Data shown** (表示するデータ), **Copy button** (コピーボタン) |
| Tabs<br>タブ | **Items, one per line** (項目、1 行に 1 つ) |
| FileViewer<br>ファイル表示 | **File extensions allowed** (許可するファイル拡張子) |
| Scheduler<br>スケジューラー | **Repeat every, in seconds** (繰り返しの間隔（秒）), **Start with the program** (プログラムと同時に開始) |
| WebRequest<br>Web リクエスト | **Method** (メソッド), **Address** (アドレス), **Headers, one per line** (ヘッダー、1 行に 1 つ), **Time limit in seconds** (制限時間（秒）) |
| AiModel<br>AI モデル | **Model** (モデル), **Instructions** (指示), **Time limit in seconds** (制限時間（秒）) |
| AiChat<br>AI チャット | **Model** (モデル), **Instructions** (指示), **Keep the conversation** (会話を保持) |
| Finance<br>金融 | **Table** (テーブル), **Read only** (読み取り専用), **Currency** (通貨), **Decimals** (小数の桁数) |
| Science<br>科学 | **Table** (テーブル), **Unit** (単位), **Decimals** (小数の桁数), **Horizontal axis** (横軸), **Vertical axis** (縦軸), **Refresh every, in seconds** (更新の間隔（秒）) |
| Administration<br>管理業務 | **Table** (テーブル), **Read only** (読み取り専用), **Role allowed** (許可する役割), **Refresh every, in seconds** (更新の間隔（秒）) |
| Video and audio<br>動画と音声 | **File** (ファイル), **Start with the program** (プログラムと同時に開始), **Repeat** (繰り返す), **Volume in percent** (音量（パーセント）) |
| Games<br>ゲーム | **File** (ファイル), **Frames per second** (1 秒あたりのフレーム数) |
| SensorGauge<br>センサーゲージ | **Data shown** (表示するデータ), **Minimum** (最小), **Maximum** (最大), **Value at the start** (最初の値) |
| DeviceSwitch<br>機器スイッチ | **Data shown** (表示するデータ), **Checked at the start** (最初から選択) |
| DeviceTable<br>機器の表 | **Table** (テーブル), **Columns, one per line** (列、1 行に 1 つ), **Sort by column** (列で並べ替え), **Filter** (フィルター), **Read only** (読み取り専用), **Several choices** (複数選択), **Rows per page** (1 ページの行数) |
| SerialConnection<br>シリアル接続 | **Speed in bauds** (通信速度（ボー）), **Role allowed** (許可する役割) |
| MapView<br>地図 | **Table** (テーブル), **Latitude field** (緯度のフィールド), **Longitude field** (経度のフィールド), **Name field** (名前のフィールド), **Position at the start** (開始時の位置), **Line between the points** (地点を結ぶ線), **Map background** (地図の背景), **Address of another background** (別の背景のアドレス) |
| GpsInput<br>GPS 入力 | **Data shown** (表示するデータ), **Value at the start** (最初の値), **Hint in the empty field** (空欄のヒント), **Required** (必須), **Read only** (読み取り専用) |
| Menu<br>メニュー | **Items, one per line** (項目、1 行に 1 つ) |
| FileDialog<br>ファイル選択 | **File extensions allowed** (許可するファイル拡張子), **Several files** (複数のファイル) |
| Link<br>リンク | **Address** (アドレス), **Open in a new tab** (新しいタブで開く) |
| NavBar<br>ナビゲーションバー | **Items, one per line** (項目、1 行に 1 つ) |
| Form<br>フォーム | **Table** (テーブル), **Question before the action** (操作の前の質問) |
| FileUpload<br>ファイル送信 | **File extensions allowed** (許可するファイル拡張子), **Several files** (複数のファイル), **Maximum size in MB** (最大サイズ（MB）), **Required** (必須) |
| Mobile<br>モバイル | **Message when the permission is asked** (許可を求めるときのメッセージ) |
| Web API のリクエスト | **Sign-in required** (サインインが必要), **Role allowed** (許可する役割), **Request body** (リクエストの本文), **Response** (応答), **Success code** (成功コード), **Requests per minute** (1 分あたりのリクエスト数), **Keep the answer, in seconds** (応答を保持（秒）), **Time limit in seconds** (制限時間（秒）), **Format of the answer** (応答の形式), **Error answers** (エラー応答), **Query parameters, one per line** (クエリパラメーター（1 行に 1 つ）), **Maximum size in MB** (最大サイズ（MB）), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
| 関数 | **When it runs** (実行のタイミング), **Repeat every, in seconds** (繰り返しの間隔（秒）), **In the background** (バックグラウンドで), **Parameters, one per line** (パラメーター、1 行に 1 つ), **Result** (結果), **Message when it fails** (失敗時のメッセージ), **Time limit in seconds** (制限時間（秒）), **Role allowed** (許可する役割), **Only one at a time** (一度に 1 つだけ), **The user can stop it** (ユーザーが停止できる), **Undo everything when it fails** (失敗したらすべて元に戻す), **Example of a call and its result** (呼び出しの例とその結果), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
| すべてのステップ | **Keep the result as** (結果の保存名), **If it fails** (失敗した場合), **Number of tries** (試行回数), **Active** (有効にする), **Only when** (次の場合のみ), **Wait before, in milliseconds** (先に待つ時間（ミリ秒）), **Message when it fails** (失敗時のメッセージ), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
| Read value<br>値を読む | **Required** (必須) |
| Set value<br>値を設定 | **Value** (値) |
| Open screen<br>画面を開く | **Values to pass, one per line** (渡す値、1 行に 1 つ) |
| Read data<br>データを読む | **Table** (テーブル), **Condition** (条件), **Sort by** (並べ替えの基準), **Maximum number of rows** (最大行数) |
| Write data<br>データを書く | **Table** (テーブル), **What to write** (書き込む内容), **Values to pass, one per line** (渡す値、1 行に 1 つ) |
| Delete data<br>データを削除 | **Table** (テーブル), **Condition** (条件), **Question before the action** (操作の前の質問) |
| Condition<br>条件 | **Condition** (条件) |
| Loop<br>繰り返し | **For each** (それぞれについて), **Number of times** (回数), **Stop when** (停止の条件) |
| Calculate<br>計算 | **Formula** (数式), **Decimals** (小数の桁数) |
| Call API<br>API を呼ぶ | **Method** (メソッド), **Address** (アドレス), **Headers, one per line** (ヘッダー、1 行に 1 つ), **Request body** (リクエストの本文), **Time limit in seconds** (制限時間（秒）) |
| Ask model<br>モデルに質問 | **Question** (質問), **Time limit in seconds** (制限時間（秒）) |
| Run agent<br>エージェントを実行 | **Question** (質問), **Time limit in seconds** (制限時間（秒）) |
| Check permission<br>権限を確認 | **Role allowed** (許可する役割) |
| Send email<br>メールを送る | **To** (宛先), **Subject** (件名), **Question before the action** (操作の前の質問) |
| Schedule task<br>タスクを予約 | **Repeat every, in seconds** (繰り返しの間隔（秒）) |
| Compose email | **To** (宛先), **Subject** (件名) |
| Open serial port<br>シリアルポートを開く | **Port name** (ポート名), **Speed in bauds** (通信速度（ボー）) |
| Send over serial<br>シリアルで送る | **Text to send** (送る文字列) |
| Read serial line<br>シリアルの行を読む | **Time limit in seconds** (制限時間（秒）) |
| Read sensor value<br>センサーの値を読む | **Name of the value** (値の名前), **Time limit in seconds** (制限時間（秒）) |
| Send over MQTT<br>MQTT で送る | **Address** (アドレス), **Topic** (トピック), **Text to send** (送る文字列), **User name** (ユーザー名), **Environment variable of the password** (パスワードの環境変数), **Time limit in seconds** (制限時間（秒）) |
| Read from MQTT<br>MQTT から読む | **Address** (アドレス), **Topic** (トピック), **User name** (ユーザー名), **Environment variable of the password** (パスワードの環境変数), **Time limit in seconds** (制限時間（秒）) |
| Read GPS position<br>GPS 位置を読む | **Time limit in seconds** (制限時間（秒）) |
| Distance between points<br>地点間の距離 | **From** (始点), **To** (宛先) |
| Show on map<br>地図に表示 | **Position** (位置) |
| Show message<br>メッセージを表示 | **Message** (メッセージ), **Kind of message** (メッセージの種類) |
| ステップ間のリンク | **Followed when** (進む条件), **Condition** (条件), **Priority** (優先度), **Wait in milliseconds** (待ち時間（ミリ秒）), **Values to pass, one per line** (渡す値、1 行に 1 つ), **Active** (有効にする), **Remarks for the developer** (開発者へのメモ) |
| ファイル | **Back up** (バックアップ), **Copies to keep** (残すコピーの数), **Separator** (区切り文字), **Read only** (読み取り専用), **Create the tables** (テーブルの作成), **First rows to add** (最初に追加する行), **Text encoding** (テキストの文字コード), **Encrypted file** (暗号化されたファイル), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
| データベースサーバー | **Port** (ポート), **Schema** (スキーマ), **User name** (ユーザー名), **Environment variable of the password** (パスワードの環境変数), **Encrypted connection** (暗号化接続), **Maximum number of connections** (最大接続数), **Time limit in seconds** (制限時間（秒）), **Read only** (読み取り専用), **Create the tables** (テーブルの作成), **First rows to add** (最初に追加する行), **Text encoding** (テキストの文字コード), **Encrypted file** (暗号化されたファイル), **Write in the log** (ログに書く), **Remarks for the developer** (開発者へのメモ) |
