using System.Net;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text.Json;
using GHLearning.WebSocketSample.Application.Users.Login;
using GHLearning.WebSocketSample.Core.Users.Models;

namespace GHLearning.WebSocketSample.WebSocketServerTests;

/// <summary>
/// Connects real WebSocket clients to the in-memory test server, so no port is opened.
/// </summary>
public sealed class WebSocketServerTests : IDisposable
{
	private readonly CancellationTokenSource _timeout = new(TimeSpan.FromSeconds(20));
	private readonly IsolatedAppFactory _factory = new();
	private readonly HttpClient _client;

	public WebSocketServerTests() => _client = _factory.CreateClient();

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
		_timeout.Dispose();
	}

	private async Task<WebSocket> ConnectAsync(string account)
	{
		using var response = await _client.PostAsJsonAsync("/api/users/login", new UserLoginRequest(account, "password")).ConfigureAwait(true);
		var login = await response.Content.ReadFromJsonAsync<UserLoginResponse>().ConfigureAwait(true);
		return await _factory.Server.CreateWebSocketClient()
			.ConnectAsync(new Uri($"ws://localhost/ws?token={login!.Token}"), _timeout.Token)
			.ConfigureAwait(true);
	}

	/// <summary>
	/// Returns the next message, or null when the server closed the connection. Monitoring pings are skipped.
	/// </summary>
	private async Task<UserMessage?> ReceiveAsync(WebSocket webSocket)
	{
		var buffer = new byte[4096];
		while (true)
		{
			var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), _timeout.Token).ConfigureAwait(true);
			if (result.MessageType == WebSocketMessageType.Close)
			{
				return null;
			}

			var message = JsonSerializer.Deserialize<UserMessage>(buffer.AsSpan(0, result.Count))!;
			if (message.Message != "Ping")
			{
				return message;
			}
		}
	}

	[Fact]
	public async Task Message_ReachesOnlyTheAddressedUser()
	{
		using var first = await ConnectAsync("first");
		using var second = await ConnectAsync("second");

		await _client.PostAsJsonAsync("/api/users/send/first", new { Risk = "High", Message = "private" });
		await _client.PostAsJsonAsync("/api/users/send-all", new { Risk = "Low", Message = "everyone" });

		var privateMessage = await ReceiveAsync(first);
		Assert.Equal(("private", UserMessageType.Private, UserMessageRisk.High), (privateMessage!.Message, privateMessage.Type, privateMessage.Risk));
		Assert.Equal("everyone", (await ReceiveAsync(first))!.Message);
		Assert.Equal("everyone", (await ReceiveAsync(second))!.Message);
	}

	[Fact]
	public async Task ForceDisconnect_ClosesTheConnection()
	{
		using var first = await ConnectAsync("first");
		using var second = await ConnectAsync("second");

		// The server waits for the close handshake, so read while the request is running.
		var disconnectFirst = _client.DeleteAsync("/api/users/force-disconnect/first");
		Assert.Null(await ReceiveAsync(first));
		await first.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, _timeout.Token);
		Assert.Equal(HttpStatusCode.OK, (await disconnectFirst.ConfigureAwait(true)).StatusCode);
		Assert.Equal(WebSocketState.Open, second.State);

		var disconnectAll = _client.DeleteAsync("/api/users/force-disconnect-all");
		Assert.Null(await ReceiveAsync(second));
		await second.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, _timeout.Token);
		Assert.Equal(HttpStatusCode.OK, (await disconnectAll.ConfigureAwait(true)).StatusCode);
	}

	[Theory]
	[InlineData("/ws", HttpStatusCode.UpgradeRequired)]
	[InlineData("/live", HttpStatusCode.OK)]
	[InlineData("/healthz", HttpStatusCode.OK)]
	[InlineData("/openapi/v1.json", HttpStatusCode.OK)]
	public async Task HttpEndpoints_ReturnTheExpectedStatus(string path, HttpStatusCode expected)
	{
		using var response = await _client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}
}
