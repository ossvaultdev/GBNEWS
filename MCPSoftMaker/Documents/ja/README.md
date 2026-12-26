# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | [Español](../es/README.md) | [Português](../pt/README.md) | [中文](../zh/README.md) | **日本語** | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> 英語のインターフェースと英語のドキュメントが正式版です。翻訳は Claude が作成したもので、母語話者による確認は受けていません。

MCPSoftMaker は、グラフィカルなプログラムであり、Claude Code 用の MCP サーバーでもあります。ビジュアル画面でプログラムを描くと、Claude Code がディスク上の実際のプロジェクトにソースコードを書きます。Windows、Linux、macOS で動作します。

![MCPSoftMaker で描いたショップ：デザイン、パレット、プロパティ](design.png)

| ドキュメント | 内容 |
| --- | --- |
| [ユーザーガイド](UserGuide.md) ([PDF](UserGuide.pdf)) | プログラムのインストール方法と使い方を順を追って説明 |
| [リファレンスガイド](Guide.md) ([PDF](Guide.pdf)) | すべてのページ、オプション、形式、制限 |
| [サンプル](../../Examples/README.md) | インポートできる 53 個のプロジェクト（英語） |
| [すべての言語](../README.md) | 11 言語のドキュメント |

## 画像で見る概要

**1. 例から始めるか、新しいプロジェクトから始めます。** 18 個の例はテスト付きの完全なプログラムで、35 個は変更して書かせるための設計です。

![EXAMPLES ページ](../images/examples.png)

**2. 画面を描き、何が起こるかを記述します。** 関数はステップの連なりで、条件には 2 つの経路があります。

![FUNCTIONS ページ](../images/functions.png)

**3. Claude Code にプログラムを書くよう依頼します。** デザインを読み、コードを書き、ビルドしてテストします。

![CLAUDE CODE ページ](../images/claude-code.png)

**4. 実行、テスト、ファイナライズします。** プロジェクトの最初の 1 分から、いつでも行えます。

![RUN ページ](../images/run.png)

**5. 完成したプログラムを使います。** クリック 1 回で起動し、Web プログラムは出力を表示します。

![APPLICATIONS ページ](../images/applications.png)

**6. すべてのプロジェクトを管理します。** 複製、名前の変更、1 つのファイルへのエクスポート、インポート、削除ができます。

![PROJECTS ページ](../images/projects.png)

## 機能

- **新規プロジェクト**：C#、Python、TypeScript、JavaScript、Java、Rust または C++ によるデスクトップアプリケーション、Web サーバー、Web API、モバイルアプリケーション。各フレームワークはそのライセンスを表示し、有料コンポーネントには印が付きます。テスト、GitHub Actions、Dockerfile、ライセンス、README は任意または同梱です。
- **プログラムをインポート**：MCPSoftMaker の外で書かれたプログラムを取り込みます。言語とフレームワークを認識し、MCPSoftMaker がビルドできるか確認し、検証ウィンドウを表示し、あなたの確認後に新しいプロジェクトへコピーし、Git リポジトリを作成し、GitHub へプッシュできます。ビルド成果物、キャッシュ、機密を含み得るファイルは除外されます。
- **Claude Code のあり・なしどちらでも**：設計、スキャフォールディング、自分のエディターでの編集、実行、エクスポート、インポートはすべて Claude Code なしで動作します。CLAUDE CODE ページから MCPSoftMaker にプログラムを書かせるときにのみ必要です。
- **ローカル優先**：プロジェクトは Git リポジトリのあるローカルフォルダーに置かれます。既存の GitHub リポジトリを接続して同期できます。
- **デモ版と完全版**：MCPSoftMaker は無料のデモとして起動します。ストアで購入したライセンスキーがその場で完全版を解除し、プログラムの最終化とエクスポートには完全版が必要です。法的通知がインストーラーと初回起動時に表示され、使用前に同意する必要があります。
- **エディター**：Visual Studio Code、Cursor、Visual Studio、Rider を検出し、Visual Studio Code と Cursor には言語の拡張機能をインストールします。
- **ワークスペース**：プロジェクトごとに 1 つあり、グループに分けられます。ツリーにプロジェクト全体が表示されます。ワークスペースはロックできます。
- **DESIGN**：プラグ（コントロールまたはエンドポイント）を画面にドラッグし、移動やサイズ変更をしてから、オレンジ色の点を別のプラグまでドラッグしてリンクします。
- **LINKS**：ウィンドウ、MDI 子ウィンドウ、ワークスペース、ダイアログ、ページ、リソースと、それらのリンクを示すマップ。
- **FUNCTIONS**：互いに、またプロジェクトのオブジェクトとリンクされたステップ。
- **DATA**：SQLite、PostgreSQL、SQL Server、MySQL、JSON、CSV、XML とそのテーブル。SQLite とファイルの保存先はプロジェクトフォルダー内に作成できます。
- **MODELS**：小さなテキスト生成モデルやテキスト分類モデルをお使いのコンピューターで訓練するか、既存の Ollama モデル（LLM またはマルチモーダル）を追加するウィザード（Scenario、Data、Train、Evaluate、Use）。
- **AGENTS**：Claude または Ollama を使う、プログラム用の単純または再帰的な AI エージェント。
- **CLAUDE TOOLS**：Claude Code 用のスキル、サブエージェント、フック、MCP サーバー。
- **CLAUDE CODE**：デザインと依頼内容を Claude Code に送ります。
- **RUN**：いつでもプログラムを起動してテストし、Python と Node.js のプロジェクトのパッケージをインストールし、Web プログラムをブラウザーで開きます。失敗した場合は、クリック 1 回で Claude Code への修正依頼を準備します。
- **APPLICATIONS**：ファイナライズしたプログラムとそのバージョンやメモ。起動、停止、更新、削除ができます。
- **PROJECTS**：データベースのプロジェクトの複製、名前の変更、エクスポート、インポート、削除。エクスポートしたプロジェクトは 1 つの `.softmaker` ファイルで、ソースコードを含めるかどうかを選べます。機密情報と Git が無視するファイルは含まれません。
- **11 言語**：インターフェースは最初は英語です。右上のリストで、フランス語、ドイツ語、イタリア語、スペイン語、ポルトガル語、中国語、日本語、アラビア語、ロシア語、ヒンディー語に切り替えられ、どのページも同じレイアウトのままです。
- **EXAMPLES**：すべてのフレームワークをカバーする 53 個のプロジェクト。[Examples](../../Examples/README.md) フォルダーにあります。

### デスクトップアプリ

| 言語 | フレームワーク |
| --- | --- |
| C# | Avalonia, .NET MAUI (Windows and Mac), WPF, Windows Forms |
| Python | Tkinter, PySide6, wxPython |
| TypeScript | Electron |
| Java | Swing, JavaFX |
| Rust | egui, Iced |
| C++ | Qt Widgets (CMake), wxWidgets (CMake) |

WPF と Windows Forms のプログラムは Windows でのみ起動します。Linux と macOS でもビルドはできます。.NET MAUI プロジェクトには追加のインストールが 1 つ必要で、管理者権限が求められます：`dotnet workload install maui-windows`。

### Web サイトと Web API

| 言語 | Web サイト | Web API |
| --- | --- | --- |
| C# | Blazor Server, Razor Pages, MVC | Minimal API, Controllers, FastEndpoints |
| Python | Django、Flask（Jinja2）、FastAPI（Jinja2）、Bottle | FastAPI, Litestar |
| TypeScript or JavaScript | React（TSX または JSX）、Vue（Vite）、Express（EJS） | Express, Fastify |
| Java | Spring Boot（Thymeleaf） | Spring Boot REST, Javalin |
| Rust | Axum と Askama | Axum |
| C++ | Drogon（CSP ページ、CMake） | Crow (CMake) |

- **Django** には管理サイトと SQLite が付属します。実際のサーバーでは `DJANGO_SECRET_KEY`、`DJANGO_ALLOWED_HOSTS` を設定し、HTTPS を使う場合は `DJANGO_TRUSTED_ORIGINS` も設定してください。
- **React** は Vite を使います。ページはブラウザーで動作し、データは Web API から取得します。Dockerfile は nginx でページを配信します。

### モバイルアプリ

| フレームワーク | 言語 | 動作環境 |
| --- | --- | --- |
| Avalonia | C# | Android、iPhone、コンピューター |
| .NET MAUI | C# | Android と iPhone |
| Blazor PWA | C# | どのスマートフォンのブラウザーでも動作し、アプリストアは不要 |
| Kivy | Python | Android と iPhone |
| Expo | TypeScript | Android と iPhone |
| Android | Java | Android |
| Dioxus | Rust | Android、iPhone、コンピューター |

スマートフォン用のコマンドは各プロジェクトの README にあります。Android には Android SDK と Java が、iPhone には Xcode を入れた Mac が必要です。

### 分野別のプラグと既製の画面

DESIGN と FUNCTIONS のパレットには、科学、管理業務、金融、動画と音声、ゲーム、メール、モバイル用のプラグとステップがあります。**ADD READY-MADE SCREENS** は、ひとつの分野全体の画面、リンク、関数を描きます。これらはデザインであり、コードはその後 Claude Code が書きます。

### プロジェクトに追加される C# コード

このコードには MCPSoftMaker も Windows も必要ありません。他の言語のプログラムは REST サーバーを通じて呼び出します。

| プロジェクト | 内容 |
| --- | --- |
| `<Name>.Models` | 訓練済みモデルと Ollama クライアント。パッケージは不要 |
| `<Name>.Finance` | LM Market Pulse の機能：価格、指標、予測、ニュース、経済データ系列、配当、株式分割 |
| `<Name>.Agents` | AI エージェントとその制限（ターン、階層、エージェント、トークン、分）および承認 |
| `<Name>.Api` | モデル、金融機能、エージェント用の REST サーバー |
| `<Name>.Security` | 自前のセキュリティライブラリ：各種暗号、TCP、そして後量子の ML-KEM を、パッケージなしで |

Claude エージェントは Claude API を使い、料金は Claude Code とは別に請求されます：

```
ant auth login   # or set ANTHROPIC_API_KEY, ant CLI: https://platform.claude.com/docs/en/cli-sdks-libraries/cli/quickstart
```

既定のモデル Claude Opus 5.6 には 30 日間のデータ保持が必要です。Claude が依頼を断った場合は、代替モデルが答えることがあります。

### セキュリティ、暗号化、通信

プロジェクトには自前のセキュリティライブラリを付けられます。**外部パッケージなし**で、C# 用と Rust 用に書かれています。これは `<Name>.Security` としてプロジェクトにコピーされ（Rust では `security` モジュール）、DESIGN と FUNCTIONS のパレットにセキュリティの手順（暗号化、復号、ハッシュ、署名、署名の検証、鍵の交換、パスワードからの鍵の導出、さらに TCP サーバー、接続、送信、受信）が加わります。

| 部分 | 内容 |
| --- | --- |
| 暗号 | AES-256-GCM と ChaCha20-Poly1305（認証付き）、PBKDF2 パスワード、SHA-2、HMAC。C# ではさらに RSA-OAEP、ECDH、ECDSA |
| 後量子 | ML-KEM-768（FIPS 203）。自前の Keccak の上にゼロから書かれ、速い暗号と結ぶ封筒を備えます。C# と Rust のビルドはバイト単位で一致します |
| 通信 | IPv4 と IPv6 を同時に扱う TCP クライアントとサーバー。任意の安全モード付きで、C# では TLS、Rust では ML-KEM を鍵とするチャネルです |

C# の一般的な暗号は、プラットフォームに組み込まれた、検証済みの暗号技術を使います。後量子の ML-KEM とハッシュは自前なので、プログラムは外部の何にも依存しません。自前の暗号技術はこの製品のために提供されます。重要度の高い用途の前には監査してください。

C# プロジェクトは、最終化の際に**難読化して保護**することもできます：

- **難読化**はプログラムの平文の文字列を隠します。作業はコピー上で行われるので、あなた自身のソースは決して変更されず、文字列が呼び出しになれない箇所（定数、属性、`case` ラベル、補間文字列・逐語文字列・生文字列）はそのまま残されます。
- **改ざん防止**は、堅牢化した Release 版（シンボルなし、デバッガー対応なし）をビルドし、完成したプログラムがデバッガーの下での実行を拒むようにし、さらに自身のハッシュで封印して、後からのファイル変更に気づけるようにします。マネージドプログラムは本当の秘密を守れないので、これらは気軽な改ざんや通常のデバッグを止めますが、根気強いリバースエンジニアは止められません。

オプションはプロジェクトの作成時に選ぶか、後から `add_security` ツールで追加してください。

### メール

FUNCTIONS パレットには **Email** グループがあり、プログラムはメールをクライアント、サーバー、またはその両方として扱えます。メールボックスを開いて SMTP で送信し、IMAP または POP3 で取得して読み、添付ファイル付きのメッセージを作成し、IPv4 と IPv6 で SMTP を受信するサーバーを動かし、受信したメールを解析してルールで振り分けて処理します。Claude Code はこれらをプロジェクトのメールライブラリ（C# なら MailKit など）で書きます。デザインは意図と名前だけを記録し、アカウントやパスワードは決して記録しません。

## はじめに

.NET 11 SDK と Git が必要です。アカウントにサインインした Claude Code（またはその Visual Studio Code 拡張機能）は、MCPSoftMaker にプログラムを書かせるときにのみ必要で、それ以外はすべてなしで動作します。各フレームワークには、Python、Node.js、Java、Rust、または C++ プロジェクト向けの CMake と C++ コンパイラーなど、独自のツールも必要です。

これらのコマンドは Windows、Linux、macOS で共通です：

```
git clone https://github.com/ossvaultdev/GBNEWS.git
cd GBNEWS
dotnet run --project MCPSoftMaker/src/MCPSoftMaker
```

Windows で、デスクトップにアイコンを作成してプログラムをインストールするには：

```
powershell -ExecutionPolicy Bypass -File MCPSoftMaker/install.ps1
```

Linux、macOS、その他の Unix システムで、アプリケーションの一覧にアイコンを作成してインストールするには：

```
./MCPSoftMaker/install.sh
```

### グラフィカルインストーラー

ソースからビルドしない人のために、[Install](../../Install/README.md) フォルダーには C# と Avalonia で書かれたウィザード形式のインストーラーがあり、Windows、Linux、macOS で動作します。現在のユーザー向けに MCPSoftMaker をインストール、修復、アンインストールでき、右上に十一言語用の言語セレクターがあり、MCPSoftMaker のツールを Claude Code、Claude Desktop、Visual Studio Code、Visual Studio に登録できます。各ビルドにはそれぞれのオペレーティングシステム向けにコンパイルされた MCPSoftMaker プログラムが同梱されているため、ユーザーは他に何も必要ありません。

## Claude Code からの使用

このリポジトリでは、`.mcp.json` が `softmaker` サーバーを宣言しています。一度ビルドし、Claude Code を再起動してサーバーを承認してから、`/softmaker` と入力します：

```
dotnet build MCPSoftMaker/src/MCPSoftMaker -c Release
```

どのフォルダーからでも使えるようにするには、Windows では `install.ps1 -ClaudeCode`、Linux と macOS では `install.sh --claude-code` でインストールします。

Claude は、インターフェースを開く、サンプルをインポートする、プロジェクトを作成、複製、エクスポートする、画面、コントロール、リンク、データソース、関数、既製の画面、モデル、エージェント、REST サーバー、Claude Code ツールを追加する、デザインを読む、**LEAVE FOR CLAUDE CODE** で保存した依頼を処理する、といったことができます。開いているインターフェースには 2 秒以内に変更が表示されます。

## Claude Code ができること

**GENERATE** は、お使いのアカウントとその使用制限のもとで、プロジェクトフォルダー内で Claude Code を実行します。ファイルを編集し、その言語のビルド、テスト、パッケージのコマンドを実行できます。その他のコマンドは拒否されます。公開する前にコードを確認してください。

## 制限

- MCPSoftMaker は GitHub Actions により Windows、Linux（Ubuntu）、macOS でビルド、インストール、テストされています。macOS では、各言語でレイアウトが同じかを確認するテスト（システムの文字計測に依存します）以外は、すべてのテストが実行されます。Linux と macOS では、ウィンドウを実際に手で操作した人はまだいません。FreeBSD など他の Unix システムには専用の .NET 11 が必要で、試していません。
- Linux と macOS では、**STOP** はウィンドウを持つファイナライズ済みプログラムを、保存の確認なしにすぐ終了します。
- RUN と FINALIZE は C#、Python、Rust のプロジェクトでテスト済みです。Node.js と Java のコマンドは RUN からは試していません。スマートフォン用アプリはファイナライズできません。
- Claude Code が 35 個の設計例から書くプログラムはテストされていません。
- インポートしたプロジェクトには他の人が書いたコードが含まれている可能性があります。作成者を信頼できる場合にのみ実行してください。
- GitHub リポジトリはあらかじめ存在している必要があります。MCPSoftMaker は作成しません。
- 同期の競合が強制的に処理されることはありません。同期は取り消され、エディターで解決する必要があります。
- デザインがソースコードから読み戻されることはありません。コードに加えた変更はインターフェースに表示されません。
- C#、Django、Flask、FastAPI、React、Express、Swing、Spring Boot のプロジェクト、Tkinter、PySide6、Electron、Avalonia モバイルのデスクトップ版、PWA、Expo、Rust のプロジェクトは、ビルドまたはテスト済みです。Kivy のウィンドウと Android Java プロジェクトはまだ実行していません。
- Dockerfile と GitHub Actions のワークフローはまだ実行していません。
- スマートフォンにインストールしたアプリはまだありません。Android、iPhone、モバイル MAUI のコードはコンパイルできますが、インストール用パッケージは作成していません。
- コンピューター用の .NET MAUI は Windows でビルドして起動しましたが、Mac では試していません。
- エージェントは、実際のサービスではなく、模擬の Claude サーバーと Ollama サーバーでテストしました。
- 訓練した小さなモデルは文章の文体をまねるだけで、事実は知りません。マルチモーダルモデルは Ollama を通じて使うもので、作成はしません。
- 予測は金融上の助言ではありません。
- REST サーバーはローカルコンピューターにのみ応答し、サインイン機能はありません。公開する前に、HTTPS とともに追加してください。
- サーバー型データベースはデザインに記述し、接続は Claude Code が書きます。

## 保存とセキュリティ

ワークスペースは、データフォルダーの `softmaker.db`（SQLite）に保存されます：

| システム | データフォルダー |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux とその他の Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

別のファイルを使うには `MCPSOFTMAKER_DB` を設定します。ファイナライズした C# と Rust のプログラムは、その隣の `apps` フォルダーにあります。依頼やデータソースにパスワードを書かないでください。どちらも暗号化されません。デザインはプロジェクト内の `.softmaker/DESIGN.md` にも書き出されるため、GitHub リポジトリに送信されます。

## 構成

- `src/MCPSoftMaker.Core`：メタデータ、プロジェクトファイル、パッケージ、実行、アプリ、モデル、エージェント、金融、Git、エディター、Claude Code。`Portable` と `Templates` には、プロジェクトにコピーするコードがあります。
- `src/MCPSoftMaker`：Avalonia のインターフェースと、`--mcp` で起動する MCP サーバー。
- `Examples`：サンプルごとに 1 つのフォルダー。プログラムの隣にコピーされます。
- `Install`：Windows、Linux、macOS 向けのグラフィカルなウィザードインストーラー。
- `WebServer`：MCPSoftMaker を販売するための C# Razor 製ウェブサイトで、Windows または Linux サーバー向けです。
- `Documents`：11 言語のドキュメント。翻訳ごとに 1 つのフォルダーがあります。`python build.py` が PDF ファイルを作成します。
- `tests/MCPSoftMaker.Tests`：コア、パッケージ、インターフェース（模擬マウス）、MCP サーバー、生成されたコード、サンプル。`Screenshots.cs` はガイドの画像を描き直します。

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

`GeneratedCodeTests` と `ExampleRunTests` は実際のプロジェクトをビルドして実行するため、数分かかります。後者には Python 3 が、その Rust のサンプルには Rust が必要です。GitHub Actions はすべてのテストを Windows、Linux、macOS で実行します。短時間のテストだけを実行するには、`--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"` を追加します。
