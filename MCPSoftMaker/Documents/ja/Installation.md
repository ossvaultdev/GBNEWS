# MCPSoftMaker：インストールガイド

[English](../Installation.md) | [Français](../fr/Installation.md) | [Deutsch](../de/Installation.md) | [Italiano](../it/Installation.md) | [Español](../es/Installation.md) | [Português](../pt/Installation.md) | [中文](../zh/Installation.md) | **日本語** | [العربية](../ar/Installation.md) | [Русский](../ru/Installation.md) | [हिन्दी](../hi/Installation.md)

> 英語のインターフェースと英語のドキュメントが正式版です。翻訳は Claude が作成したもので、母語話者による確認は受けていません。

MCPSoftMaker は、ウィンドウを持つプログラムであり、Claude 用の MCP サーバーでもあります。インストールすると、Claude Code がそのツールでデザインを作成、変更できます。1 つのプログラムですべてがインストールされます。.NET も管理者権限も不要です。

**デモとライセンスキー。** これらのインストーラーには MCPSoftMaker の通常版が入っています。ライセンスキーがない場合はデモとして動作し、全機能を 10 分間使えます。その後、再び起動するまで 10 分待ちます。ウィンドウを閉じても 10 分は進み続け、MCP サーバーも同じ時間を共有します。プロジェクトは保存され、作成したプログラムに時間制限はありません。起動時にライセンスキーを入力すると、時間制限はなくなります。以前のプログラム「MCPSoftMaker Demo」がある場合は、アンインストールしてください。プロジェクトは残ります。

## 1. インストーラーをダウンロードする

| システム | インストーラー |
| --- | --- |
| Windows 10 または 11、64 ビット | [WINDOWS/MCPSoftMakerSetup.exe](../../Installation/WINDOWS/MCPSoftMakerSetup.exe) |
| グラフィカルデスクトップのある Linux、64 ビット (x64) | [LINUX/MCPSoftMakerSetup](../../Installation/LINUX/MCPSoftMakerSetup) |
| macOS、Apple シリコン（M1 以降） | [MACOS/MCPSoftMakerSetup-AppleSilicon](../../Installation/MACOS/MCPSoftMakerSetup-AppleSilicon) |
| macOS、Intel プロセッサ | [MACOS/MCPSoftMakerSetup-Intel](../../Installation/MACOS/MCPSoftMakerSetup-Intel) |

ファイルのページで **Download raw file** をクリックします。

ファイルを確認するには、SHA-256 を [SHA256SUMS](../../Installation/SHA256SUMS) の値と比べます。

## 2. インストーラーを起動する

### Windows

`MCPSoftMakerSetup.exe` をダブルクリックします。インストーラーは署名されていません。Windows が青い警告を表示したら、**詳細情報**、**実行** の順にクリックします。

### Linux

ターミナルで、ダウンロードしたフォルダーに移動して実行します：

```
chmod +x MCPSoftMakerSetup
./MCPSoftMakerSetup
```

Debian や Ubuntu でウィンドウが開かない場合は、必要なライブラリをインストールします：

```
sudo apt install libx11-6 libice6 libsm6 libfontconfig1 libicu-dev
```

### macOS

ターミナルで、ダウンロードしたフォルダーに移動して実行します。Apple がこのインストーラーを確認していないため、2 つ目のコマンドが必要です。Intel Mac では `AppleSilicon` を `Intel` に置き換えます。

```
chmod +x MCPSoftMakerSetup-AppleSilicon
xattr -d com.apple.quarantine MCPSoftMakerSetup-AppleSilicon
./MCPSoftMakerSetup-AppleSilicon
```

## 3. 手順に従う

1. 右上で言語を選びます。
2. **インストール** をクリックします。
3. 法的通知を読んで同意し、**次へ** をクリックします。
4. MCP サーバーを追加するには、**Claude Code** のチェックを付けたままにします。**Claude Desktop**、**Visual Studio Code**、**Visual Studio** も追加できます。
5. 持っていないプログラムのチェックは外します。たとえば Claude Code がない場合、最後にエラーが表示されますが、MCPSoftMaker はインストールされています。
6. 下の **インストール** をクリックし、**閉じる** をクリックします。

## 4. Claude から使う

1. Claude Code、または選んだほかのプログラムを再起動します。
2. ターミナルで `claude mcp list` を実行すると、`softmaker` が表示されるはずです。
3. Claude に「MCPSoftMaker を開いて」と頼みます。

あとからインストーラーを使わずに MCP サーバーを Claude Code に追加するには：

```
# Windows (PowerShell)
claude mcp add --scope user softmaker -- "$env:LOCALAPPDATA\Programs\MCPSoftMaker\MCPSoftMaker.exe" --mcp
# Linux
claude mcp add --scope user softmaker -- ~/.local/opt/mcpsoftmaker/MCPSoftMaker --mcp
# macOS
claude mcp add --scope user softmaker -- ~/"Applications/MCPSoftMaker.app"/Contents/MacOS/MCPSoftMaker --mcp
```

## 5. 更新、修復、削除

更新するには、MCPSoftMaker と、それを使用中の Claude Code セッションを閉じ、新しいインストーラーをダウンロードして **修復** をクリックします。同じボタンで、壊れたインストールも修復できます。

MCPSoftMaker を削除するには、インストーラーを起動して **アンインストール** をクリックします。Claude とエディターからも MCP サーバーが削除されます。

どの場合も、プロジェクトとその一覧は残ります。
