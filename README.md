# TokumeiKikakuLab

TokumeiKikakuLabは、アイデアの提案・共有・議論・評価を行うためのWebアプリケーションです。

## Requirements

- .NET 10 SDK
- SQLite
- インターネット接続
- OpenRouter API（AI分析機能を利用する場合）
- Microsoft Entra ID（Microsoft認証を利用する場合）

## Installation

1. 本リポジトリをクローン、またはZIPをダウンロードします。
2. プロジェクトのルートディレクトリを開きます。
3. 必要に応じて `appsettings.json` の設定を変更します。
4. NuGetパッケージを復元します。

```bash
dotnet restore
```

## Configuration

`appsettings.json` から各種設定を行います。

### Microsoft Authentication

Microsoft認証を利用する場合、以下の項目を自身のアプリケーション情報に合わせて設定してください。

- `AzureAd:TenantId`
- `AzureAd:ClientId`

### AI Analysis

AI分析機能にはOpenRouterを使用します。

利用する場合はOpenRouter APIキーを別途設定してください。APIキーをソースコードや公開設定ファイルに直接記載しないでください。

## Launch

Windows環境では、同梱の `Start.bat` を実行することでサーバーを起動できます。

通常は以下のアドレスからアクセスできます。

http://localhost:5200

また、コマンドラインから起動する場合は以下を実行してください。

```bash
dotnet run --urls "http://0.0.0.0:5200"
```

## Database

データベースにはSQLiteを使用しています。

初回起動時のデータベース生成は、アプリケーション側の自動生成処理によって行われます。

## License

利用条件については、同梱の `LICENSE.txt` を確認してください。
