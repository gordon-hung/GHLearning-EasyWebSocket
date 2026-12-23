# ghlearning-websocket-sample

[![.NET](https://github.com/gordon-hung/ghlearning-websocket-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-websocket-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-websocket-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-websocket-sample/graph/badge.svg?token=rqKiWySfaW)](https://codecov.io/github/gordon-hung/ghlearning-websocket-sample)

[English](README.md) | **繁體中文**

以 ASP.NET Core 原生 WebSocket 支援打造的 WebSocket 伺服器。它會追蹤已連線的使用者，讓 API 可以推送訊息給單一使用者或所有人、強制使用者斷線，並以背景服務監控連線。

[WebSocket](https://wikipedia.org/wiki/WebSocket)（[RFC 6455](https://tools.ietf.org/html/rfc6455)）是在 TCP 連線上提供雙向持續通訊通道的協定，適用於需要快速即時通訊的應用，例如聊天、儀表板與遊戲。

## 端點

| 方法 | 路徑 | 說明 |
|---|---|---|
| `GET`（升級） | `/ws` | WebSocket 連線端點 |
| `POST` | `/api/Users/login` | 登入並取得 token（`TokenProvider`） |
| `POST` | `/api/Users/send/{userId}` | 傳送訊息給單一使用者 |
| `POST` | `/api/Users/send-all` | 傳送訊息給所有已連線使用者 |
| `DELETE` | `/api/Users/force-disconnect/{userId}` | 強制單一使用者斷線 |
| `DELETE` | `/api/Users/force-disconnect-all` | 強制所有使用者斷線 |
| `GET` | `/metrics` | Prometheus 指標 |

## 專案結構

| 專案 | 職責 |
|---|---|
| `GHLearning.WebSocketSample.Core` | `IUserConnection`、`IUserConnectionManager`、`IUserWebSocketService`、訊息模型（`UserMessage`、風險與類型） |
| `GHLearning.WebSocketSample.Application` | MediatR 處理器：登入、傳送給使用者、傳送給所有人、強制斷線 |
| `GHLearning.WebSocketSample.Infrastructure` | 連線管理、接收處理、WebSocket 服務、token provider |
| `GHLearning.WebSocketSample.SharedKernel` | `ITokenProvider` |
| `GHLearning.WebSocketSample.WebSocketServer` | `UsersController`、`/ws` 端點、`UserWebSocketMonitoringService` |
| `tests/*` | 應用層、基礎設施層與 WebSocket 伺服器測試（記憶體內測試伺服器） |

## 設定中介軟體

在 `Program.cs` 加入 WebSockets 中介軟體：

```csharp
app.UseWebSockets();
```

可設定以下項目：

* [KeepAliveInterval](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.websocketoptions.keepaliveinterval)：傳送「ping」框架的頻率，確保代理伺服器維持連線，預設兩分鐘。
* [AllowedOrigins](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.websocketoptions.allowedorigins)：WebSocket 請求允許的 `Origin` 標頭值，預設允許所有來源。請參考 [WebSocket 來源限制](https://learn.microsoft.com/aspnet/core/fundamentals/websockets#websocket-origin-restriction)。

```csharp
var webSocketOptions = new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromMinutes(2)
};

app.UseWebSockets(webSocketOptions);
```

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.WebSocketSample.WebSocketServer
```

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
