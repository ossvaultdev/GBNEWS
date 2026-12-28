# MCPSoftMaker

[English](../../README.md) | [Français](../fr/README.md) | [Deutsch](../de/README.md) | [Italiano](../it/README.md) | [Español](../es/README.md) | [Português](../pt/README.md) | [中文](../zh/README.md) | **日本語** | [العربية](../ar/README.md) | [Русский](../ru/README.md) | [हिन्दी](../hi/README.md)

> 英語のインターフェースと英語のドキュメントが正式版です。翻訳は Claude が作成したもので、母語話者による確認は受けていません。

MCPSoftMaker は、グラフィカルなプログラムであり、Claude Code 用の MCP サーバーでもあります。ビジュアル画面でプログラムを描くと、Claude Code がディスク上の実際のプロジェクトにソースコードを書きます。Windows、Linux、macOS で動作します。

![MCPSoftMaker で描いたショップ：デザイン、パレット、プロパティ](design.png)

| ドキュメント | 内容 |
| --- | --- |
| [インストールガイド](Installation.md) ([PDF](Installation.pdf)) | プログラムをダウンロードしてインストールし、Claude に接続する方法 |
| [ユーザーガイド](UserGuide.md) ([PDF](UserGuide.pdf)) | プログラムのインストール方法と使い方を順を追って説明 |
| [リファレンスガイド](Guide.md) ([PDF](Guide.pdf)) | すべてのページ、オプション、形式、制限 |
| [サンプル](../../Examples/README.md) | インポートできる 77 個のプロジェクト（英語） |
| [すべての言語](../README.md) | 11 言語のドキュメント |

**デモ版。** これらのインストーラーには MCPSoftMaker のデモ版が入っています。全機能を 10 分間使えます。その後、再び起動するまで 10 分待ちます。ウィンドウを閉じても 10 分は進み続け、MCP サーバーも同じ時間を共有します。プロジェクトは保存され、作成したプログラムに時間制限はありません。

## 数分でプログラムを作成：Claude Code があってもなくても

プログラムが管理するものを書き、書きながら画面を見て、試し、RUN をクリックします。C# のフレームワークと Python（Tkinter, Flask, Bottle, FastAPI）では MCPSoftMaker が自分でソースコードを書きます。残りやさらに先は、Claude Code またはあなたが書けます。

- **QUICK CREATION**：管理するものを 1 行に 1 つ、`Customers: Name, Email` のように書きます。テーブル、そのリンク、画面またはルート、機能がすぐに作られます。
- **プレビュー**：右下の VIEW SCREEN、VIEW PAGE、VIEW PROCESS が、コードができる前にサンプル行で設計を動かします。
- **WRITE THE PROGRAM**：AI なしで、設計が本物の C# または Python のコードになります。あなた自身のコードは決して変更しません。
- **別の言語**：RUN では、C# のウィンドウを Python で動かすように、同じ設計を同じ種類のほかの言語でも起動できます。
- **PACKAGE**：Windows、Linux、macOS 用のインストーラーを作ります。希望すれば署名付きで、ページは MCPSoftMaker のものと同じです。
- **最初の画面**：RUN でも最初に開く画面を選びます。VIEW はその画面からプロジェクトのツリーを描き直します。
- **DEFINITION**：オブジェクトのダブルクリックまたは右クリックで、それが何か、リンク、すべてのプロパティと操作を表示します。
- **複数のデータベース**：テーブル間のリンク、読み取りを速くするインデックス、すべてを描く VIEWER。
- **既製の画面**：金融、システム、ネットワーク、OS、通信など 12 分野の 127 セット。ポインターを置くと画像が見えます。12 の分野それぞれに、少なくとも 10 組あります。
- **科学とメッセージ**：数学、物理、生物、通信のためのプラグ、ステップ、既製の画面。数式は実際に計算します。
- **4 つのテーマ**：ライト、ダーク、水色、紺色。右上の小さな絵で選びます。
- **機器と地図**：USB、シリアルポート、MQTT でセンサーを読み取り、基板を操作します。最初は模擬機器で始められます。GPS の点を地図に表示し、距離を測ります。
- **DELETE**：確認のあと、プロジェクト、そのフォルダー、GitHub リポジトリを削除します。

![VIEW SCREEN](../images/preview.png)

![VIEW SCREEN](../images/devices-preview.png)

*プレビューの例 SensorStation。模擬機器を使用。地図：© OpenStreetMap contributors。*

## 画像で見る概要

**1. 例から始めるか、新しいプロジェクトから始めます。** 30 個の例はテスト付きの完全なプログラムで、47 個は変更して書かせるための設計です。

![EXAMPLES ページ](../images/examples.png)

**2. 画面を描き、何が起こるかを記述します。** 関数はステップの連なりで、条件には 2 つの経路があります。

![FUNCTIONS ページ](../images/functions.png)

**3. Claude Code にプログラムを書くよう依頼します。** デザインを読み、コードを書き、ビルドしてテストします。

![CODE AGENT ページ](../images/claude-code.png)

**4. 実行、テスト、ファイナライズします。** プロジェクトの最初の 1 分から、いつでも行えます。

![RUN ページ](../images/run.png)

**5. ほかの人に渡す。** PACKAGE がインストーラーを作ります。希望すれば署名も付きます。

![PACKAGE](../images/package.png)

**6. 完成したプログラムを使います。** クリック 1 回で起動し、Web プログラムは出力を表示します。

![APPLICATIONS ページ](../images/applications.png)

**7. すべてのプロジェクトを管理します。** 複製、名前の変更、1 つのファイルへのエクスポート、インポート、削除ができます。

![PROJECTS ページ](../images/projects.png)

## 機能

- **新規プロジェクト**：C#、Python、TypeScript、JavaScript、Java、Rust または C++ によるデスクトップアプリケーション、Web サーバー、Web API、モバイルアプリケーション。各フレームワークはそのライセンスを表示し、有料コンポーネントには印が付きます。テスト、GitHub Actions、Dockerfile、ライセンス、README は任意または同梱です。
- **プログラムをインポート**：MCPSoftMaker の外で書かれたプログラムを取り込みます。言語とフレームワークを認識し、MCPSoftMaker がビルドできるか確認し、検証ウィンドウを表示し、あなたの確認後に新しいプロジェクトへコピーし、Git リポジトリを作成し、GitHub へプッシュできます。ビルド成果物、キャッシュ、機密を含み得るファイルは除外されます。画面、リンク、関数、データ、モデルはコードから読み取られ、MCPSoftMaker に描かれます。
- **Claude Code のあり・なしどちらでも**：設計、スキャフォールディング、自分のエディターでの編集、実行、エクスポート、インポートはすべて Claude Code なしで動作します。CODE AGENT ページから MCPSoftMaker にプログラムを書かせるときにのみ必要です。
- **ローカル優先**：プロジェクトは Git リポジトリのあるローカルフォルダーに置かれます。既存の GitHub リポジトリを接続して同期できます。
- **エディター**：Visual Studio Code、Cursor、Visual Studio、Rider を検出し、Visual Studio Code と Cursor には言語の拡張機能をインストールします。
- **ワークスペース**：プロジェクトごとに 1 つあり、グループに分けられます。ツリーにプロジェクト全体が表示されます。ワークスペースはロックできます。
- **EASY、SIMPLE、EXPERT**：右上の 3 つのボタンで表示を選びます。EASY はプログラムを作ったことがない人のための表示です。各ページが自分の役割を説明し、**EASY ASSISTANCE** が質問を 1 つずつしながら一緒に作ります。例があり、AI があればその助けも受けられます。初回起動時の表示である SIMPLE は、小さなプログラムに必要なものだけを表示します。EXPERT はすべてのページと選択肢を表示します。
- **DESIGN**：プラグ（コントロールまたはエンドポイント）を画面にドラッグし、移動やサイズ変更をしてから、オレンジ色の点を別のプラグまでドラッグしてリンクします。
- **LINKS**：ウィンドウ、MDI 子ウィンドウ、ワークスペース、ダイアログ、ページ、リソースと、それらのリンクを示すマップ。
- **FUNCTIONS**：互いに、またプロジェクトのオブジェクトとリンクされたステップ。
- **プロパティと操作**：画面、プラグ、リンク、関数、ステップ、データにはそれぞれのプロパティがあり、Claude Code がコードを書く前に設定できます。ACTIONS メニューは、複製、整列、リンクの反転、ステップの挿入、整理などのよくある作業をすぐに行います。
- **DATA**：SQLite、PostgreSQL、SQL Server、MySQL、JSON、CSV、XML とそのテーブル。SQLite とファイルの保存先はプロジェクトフォルダー内に作成できます。エディターでテーブルを作り、ファイルの行を表示して変更し、SQL コマンドを実行できます。
- **MODELS**：お使いのコンピューターで小さなモデルを訓練するウィザード（Scenario、Data、Train、Evaluate、Use）。テキスト生成、テキスト分類、質問と回答、数値の予測、テキストのグループ分けができます。Ollama のモデルや、Microsoft などの 24 個のマイクロモデルも使え、モデルの再訓練や、複数のモデルを 1 つにまとめることもできます。
- **AGENTS**：Claude または Ollama を使う、プログラム用の単純または再帰的な AI エージェント。
- **CLAUDE TOOLS**：Claude Code 用のスキル、サブエージェント、フック、MCP サーバー。
- **CODE AGENT**：デザインと依頼内容を Claude Code に送ります。
- **エージェントの選択**：左のリストで、コードを書くエージェントをいつでも選べます。Claude Code、Codex (ChatGPT)、Mistral Vibe、GitHub Copilot、Gemini CLI、Cursor とほか 16 種類、自分のコマンド、または ChatGPT や Le Chat などのウェブページです。
- **COLORS**（色）：用意されたテーマ、または背景・文字・ボタンの好きな色を、プラグ 1 つ、1 画面、プログラム全体に、ウィンドウでもウェブページでも設定できます。
- **RUN**：いつでもプログラムを起動してテストし、Python と Node.js のプロジェクトのパッケージをインストールし、Web プログラムをブラウザーで開きます。失敗した場合は、クリック 1 回で Claude Code への修正依頼を準備します。
- **APPLICATIONS**：ファイナライズしたプログラムとそのバージョンやメモ。起動、停止、更新、削除ができます。
- **PROJECTS**：データベースのプロジェクトの複製、名前の変更、エクスポート、インポート、削除。エクスポートしたプロジェクトは 1 つの `.softmaker` ファイルで、ソースコードを含めるかどうかを選べます。機密情報と Git が無視するファイルは含まれません。
- **11 言語**：インターフェースは最初は英語です。右上のリストで、フランス語、ドイツ語、イタリア語、スペイン語、ポルトガル語、中国語、日本語、アラビア語、ロシア語、ヒンディー語に切り替えられ、どのページも同じレイアウトのままです。
- **EXAMPLES**：すべてのフレームワークをカバーする 77 個のプロジェクト。[Examples](../../Examples/README.md) フォルダーにあります。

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

![DESIGN: Physics](../images/science.png)

![DESIGN: 色](../images/colors.png)

### プロジェクトに追加される C# コード

このコードには MCPSoftMaker も Windows も必要ありません。他の言語のプログラムは REST サーバーを通じて呼び出します。

| プロジェクト | 内容 |
| --- | --- |
| `<Name>.Models` | 訓練済みモデルと Ollama クライアント。パッケージは不要 |
| `<Name>.Agents` | AI エージェントとその制限（ターン、階層、エージェント、トークン、分）および承認 |
| `<Name>.Api` | モデルとエージェント用の REST サーバー |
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

[Installation](../../Installation) フォルダーからお使いのシステムのインストーラーをダウンロードし、[インストールガイド](Installation.md)に従います。ソースコードは非公開のリポジトリにあります。

## Claude Code からの使用

Claude は、インターフェースを開く、サンプルをインポートする、プロジェクトを作成、複製、エクスポートする、画面、コントロール、リンク、データソース、関数、既製の画面、モデル、エージェント、REST サーバー、Claude Code ツールを追加する、デザインを読む、**LEAVE FOR THE AGENT** で保存した依頼を処理する、といったことができます。開いているインターフェースには 2 秒以内に変更が表示されます。

## Claude Code ができること

**GENERATE** は、お使いのアカウントとその使用制限のもとで、プロジェクトフォルダー内で Claude Code を実行します。ファイルを編集し、その言語のビルド、テスト、パッケージのコマンドを実行できます。その他のコマンドは拒否されます。公開する前にコードを確認してください。

## 制限

- MCPSoftMaker は GitHub Actions により Windows、Linux（Ubuntu）、macOS でビルド、インストール、テストされています。macOS では、各言語でレイアウトが同じかを確認するテスト（システムの文字計測に依存します）以外は、すべてのテストが実行されます。Linux と macOS では、ウィンドウを実際に手で操作した人はまだいません。FreeBSD など他の Unix システムには専用の .NET 11 が必要で、試していません。
- Linux と macOS では、**STOP** はウィンドウを持つファイナライズ済みプログラムを、保存の確認なしにすぐ終了します。
- RUN と FINALIZE は C#、Python、Rust のプロジェクトでテスト済みです。Node.js と Java のコマンドは RUN からは試していません。スマートフォン用アプリはファイナライズできません。
- MCPSoftMaker が自分で書くプログラムは、C# のフレームワークでビルドして試しました。モバイル版はコンピューターでのみ試しました。
- Claude Code が 47 個の設計例から書くプログラムはテストされていません。
- インポートしたプロジェクトには他の人が書いたコードが含まれている可能性があります。作成者を信頼できる場合にのみ実行してください。
- GitHub リポジトリはあらかじめ存在している必要があります。MCPSoftMaker は作成しません。
- 同期の競合が強制的に処理されることはありません。同期は取り消され、エディターで解決する必要があります。
- 設計は、プログラムの取り込み時にコードから読み取られます。その後のコードの変更は画面に表示されません。
- C#、Django、Flask、FastAPI、React、Express、Swing、Spring Boot のプロジェクト、Tkinter、PySide6、Electron、Avalonia モバイルのデスクトップ版、PWA、Expo、Rust のプロジェクトは、ビルドまたはテスト済みです。Kivy のウィンドウと Android Java プロジェクトはまだ実行していません。
- Dockerfile と GitHub Actions のワークフローはまだ実行していません。
- スマートフォンにインストールしたアプリはまだありません。Android、iPhone、モバイル MAUI のコードはコンパイルできますが、インストール用パッケージは作成していません。
- コンピューター用の .NET MAUI は Windows でビルドして起動しましたが、Mac では試していません。
- エージェントは、実際のサービスではなく、模擬の Claude サーバーと Ollama サーバーでテストしました。
- 訓練した小さなモデルは文章の文体をまねるだけで、事実は知りません。マルチモーダルモデルは Ollama を通じて使うもので、作成はしません。
- REST サーバーはローカルコンピューターにのみ応答し、サインイン機能はありません。公開する前に、HTTPS とともに追加してください。
- サーバー型データベースはデザインに記述し、接続は Claude Code が書きます。
- MCPSoftMaker が書く Python のプログラムは、Windows と Python 3.13 で試しました。
- PACKAGE のインストーラーは、3 つのシステム用を Windows で作成しました。Windows 用はインストールとアンインストールを試しました。Linux 用と macOS 用は起動していません。Rust のプログラム用は作成しておらず、Apple の署名は試していません。

## 保存とセキュリティ

ワークスペースは、データフォルダーの `softmaker.db`（SQLite）に保存されます：

| システム | データフォルダー |
| --- | --- |
| Windows | `%LOCALAPPDATA%\MCPSoftMaker` |
| Linux とその他の Unix | `~/.local/share/MCPSoftMaker` |
| macOS | `~/Library/Application Support/MCPSoftMaker` |

別のファイルを使うには `MCPSOFTMAKER_DB` を設定します。ファイナライズした C# と Rust のプログラムは、その隣の `apps` フォルダーにあります。依頼やデータソースにパスワードを書かないでください。どちらも暗号化されません。デザインはプロジェクト内の `.softmaker/DESIGN.md` にも書き出されるため、GitHub リポジトリに送信されます。

## 構成

- `src/MCPSoftMaker.Core`：メタデータ、プロジェクトファイル、パッケージ、実行、アプリ、モデル、エージェント、Git、エディター、Claude Code。`Portable` と `Templates` には、プロジェクトにコピーするコードがあります。
- `src/MCPSoftMaker`：Avalonia のインターフェースと、`--mcp` で起動する MCP サーバー。
- `Examples`：サンプルごとに 1 つのフォルダー。プログラムの隣にコピーされます。
- `Install`：Windows、Linux、macOS 向けのグラフィカルなウィザードインストーラー。
- `Documents`：11 言語のドキュメント。翻訳ごとに 1 つのフォルダーがあります。`python build.py` が PDF ファイルを作成します。
- `tests/MCPSoftMaker.Tests`：コア、パッケージ、インターフェース（模擬マウス）、MCP サーバー、生成されたコード、サンプル。`Screenshots.cs` はガイドの画像を描き直します。

```
dotnet test MCPSoftMaker/tests/MCPSoftMaker.Tests
```

`GeneratedCodeTests` と `ExampleRunTests` は実際のプロジェクトをビルドして実行するため、数分かかります。後者には Python 3 が、その Rust のサンプルには Rust が必要です。GitHub Actions はすべてのテストを Windows、Linux、macOS で実行します。短時間のテストだけを実行するには、`--filter "FullyQualifiedName!~GeneratedCode&FullyQualifiedName!~ExampleRun"` を追加します。
