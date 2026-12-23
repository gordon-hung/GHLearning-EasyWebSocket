# ghlearning-websocket-sample

[![.NET](https://github.com/gordon-hung/ghlearning-websocket-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-websocket-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-websocket-sample) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-websocket-sample/graph/badge.svg?token=rqKiWySfaW)](https://codecov.io/github/gordon-hung/ghlearning-websocket-sample)

**English** | [繁體中文](README.zh-TW.md)

A WebSocket server built on ASP.NET Core's native WebSocket support. It keeps track of connected users, lets an API push messages to one user or to everyone, can force users to disconnect, and monitors connections in a background service.

[WebSocket](https://wikipedia.org/wiki/WebSocket) ([RFC 6455](https://tools.ietf.org/html/rfc6455)) is a protocol that enables two-way persistent communication channels over TCP connections. It is used in apps that benefit from fast, real-time communication, such as chat, dashboards and games.

## Endpoints

| Method | Path | Description |
|---|---|---|
| `GET` (upgrade) | `/ws` | WebSocket connection endpoint |
| `POST` | `/api/Users/login` | Log in and receive a token (`TokenProvider`) |
| `POST` | `/api/Users/send/{userId}` | Send a message to one user |
| `POST` | `/api/Users/send-all` | Send a message to every connected user |
| `DELETE` | `/api/Users/force-disconnect/{userId}` | Disconnect one user |
| `DELETE` | `/api/Users/force-disconnect-all` | Disconnect every user |
| `GET` | `/metrics` | Prometheus metrics |

## Project structure

| Project | Responsibility |
|---|---|
| `GHLearning.WebSocketSample.Core` | `IUserConnection`, `IUserConnectionManager`, `IUserWebSocketService`, message models (`UserMessage`, risk and type) |
| `GHLearning.WebSocketSample.Application` | MediatR handlers: login, send to user, send to all, force disconnect |
| `GHLearning.WebSocketSample.Infrastructure` | Connection manager, receive handler, WebSocket service, token provider |
| `GHLearning.WebSocketSample.SharedKernel` | `ITokenProvider` |
| `GHLearning.WebSocketSample.WebSocketServer` | `UsersController`, `/ws` endpoint, `UserWebSocketMonitoringService` |
| `tests/*` | Application, infrastructure and WebSocket server tests (in-memory test server) |

## Configure the middleware

Add the WebSockets middleware in `Program.cs`:

```csharp
app.UseWebSockets();
```

The following settings can be configured:

* [KeepAliveInterval](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.websocketoptions.keepaliveinterval) - how often to send "ping" frames so proxies keep the connection open. Default: two minutes.
* [AllowedOrigins](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.websocketoptions.allowedorigins) - allowed `Origin` header values for WebSocket requests. All origins are allowed by default. See [WebSocket origin restriction](https://learn.microsoft.com/aspnet/core/fundamentals/websockets#websocket-origin-restriction).

```csharp
var webSocketOptions = new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromMinutes(2)
};

app.UseWebSockets(webSocketOptions);
```

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.WebSocketSample.WebSocketServer
```

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
