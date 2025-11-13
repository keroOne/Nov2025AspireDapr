# AspireDaprApp

.NET 10、.NET Aspire、Dapr を統合した簡易Eコマースマイクロサービスアプリケーションです。

## プロジェクト構成

- **AspireDaprApp.AppHost**: アプリケーションのオーケストレーションプロジェクト
- **AspireDaprApp.ServiceDefaults**: 共有サービス設定と OpenTelemetry 設定
- **AspireDaprApp.Web**: Blazor Server Webフロントエンド（商品一覧・注文フォーム）
- **AspireDaprApp.OrderService**: 注文サービス（Dapr State Store、Pub/Sub統合）
- **AspireDaprApp.InventoryService**: 在庫管理サービス（Dapr State Store、Pub/Sub統合）

## アーキテクチャ

```
[Web] → [OrderService] → (Pub/Sub) → [InventoryService]
         ↓
    [State Store]
    (注文データ保存)
```

### データフロー

1. **Webフロントエンド**: 商品一覧を表示し、注文を受け付けます
2. **OrderService**: 注文を受付、Dapr State Storeに保存し、Pub/Subでイベントを発行します
3. **InventoryService**: Pub/Subで注文イベントを受信し、在庫を更新します

## 前提条件

- .NET 10 SDK
- Docker Desktop（Dapr コンポーネント用のRedis）
- Dapr CLI v1.16以降

## セットアップ

### 1. Dapr のインストールと初期化

```bash
# Dapr CLIのインストール（Windowsの場合）
powershell -Command "iwr -useb https://raw.githubusercontent.com/dapr/cli/master/install/install.ps1 | iex"

# Daprの初期化
dapr init
```

### 2. Redis の起動（状態管理・Pub/Sub用）

```bash
docker run -d -p 6379:6379 --name redis redis:alpine
```

### 3. プロジェクトのビルド

```bash
dotnet build
```

### 4. アプリケーションの実行

```bash
dotnet run --project src/AspireDaprApp.AppHost
```

Aspireダッシュボードが自動的に開き、すべてのサービスが起動します。

## Dapr コンポーネント

プロジェクトには以下のDaprコンポーネント設定が含まれています：

- **statestore** (`dapr/components/statestore.yaml`): Redis ベースの状態管理ストア
  - 注文データの保存
  - 在庫データの保存
- **pubsub** (`dapr/components/pubsub.yaml`): Redis ベースのPub/Sub
  - 注文イベントの配信

## API エンドポイント

### OrderService

- `POST /api/orders`: 注文を作成
- `GET /api/orders/{id}`: 注文を取得
- `GET /api/orders`: すべての注文を取得

### InventoryService

- `GET /api/inventory/products`: 商品一覧を取得
- `GET /api/inventory/products/{id}`: 商品を取得
- `GET /api/inventory/stock/{productId}`: 在庫数を取得
- `POST /api/inventory/stock`: 在庫数を設定

## 機能

### 実装済み機能

- ✅ 商品一覧表示
- ✅ カート機能
- ✅ 注文受付
- ✅ Dapr State Storeによる状態管理
- ✅ Dapr Pub/Subによるイベント駆動アーキテクチャ
- ✅ 在庫管理（注文時の自動減算）

### 今後の拡張案

- 決済サービス（スタブ実装）
- 出荷・入庫機能
- 注文履歴表示
- 商品詳細ページ

## 開発

各サービスは独立して実行できますが、`AspireDaprApp.AppHost` プロジェクトから実行することを推奨します。これにより、サービス間の接続と Dapr 統合が自動的に管理されます。

### 個別サービスの実行

各サービスを個別に実行する場合、Daprサイドカーを起動する必要があります：

```bash
# OrderService
dapr run --app-id orderservice --app-port 5001 --components-path ./dapr/components -- dotnet run --project src/AspireDaprApp.OrderService

# InventoryService
dapr run --app-id inventoryservice --app-port 5002 --components-path ./dapr/components -- dotnet run --project src/AspireDaprApp.InventoryService
```

## トラブルシューティング

### Redis接続エラー

Redisが起動していることを確認してください：
```bash
docker ps | grep redis
```

### Daprコンポーネントが見つからない

`dapr/components` ディレクトリが存在し、コンポーネントファイルが正しく配置されていることを確認してください。

## ライセンス

このプロジェクトは学習・検証目的で作成されています。
