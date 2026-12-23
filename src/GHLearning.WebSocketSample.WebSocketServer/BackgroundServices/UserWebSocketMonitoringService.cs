using GHLearning.WebSocketSample.Core.Users;

namespace GHLearning.WebSocketSample.WebSocketServer.BackgroundServices;

public class UserWebSocketMonitoringService(IUserWebSocketService userWebSocket) : BackgroundService
{
	protected override Task ExecuteAsync(CancellationToken stoppingToken)
		=> userWebSocket.MonitorConnectionsAsync(stoppingToken);
}
