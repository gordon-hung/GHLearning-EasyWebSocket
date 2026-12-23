using GHLearning.WebSocketSample.Application.Users.SendMessageToAll;
using GHLearning.WebSocketSample.Core.Users;
using NSubstitute;

namespace GHLearning.WebSocketSample.ApplicationTests.Users.SendMessageToAll;

public class UserSendMessageToAllRequestHandlerTests
{
	[Fact]
	public async Task Handle_ShouldCallSendMessageToAllAsync_WhenRequested()
	{
		// Arrange
		var fakeUserWebSocketService = Substitute.For<IUserWebSocketService>();

		var request = new UserSendMessageToAllRequest(
			Risk: Core.Users.Models.UserMessageRisk.Low,
			Message: "message");

		var handler = new UserSendMessageToAllRequestHandler(
			fakeUserWebSocketService);

		// Act
		await handler.Handle(request, CancellationToken.None).ConfigureAwait(false);

		// Assert
		_ = fakeUserWebSocketService
			.Received()
			.SendMessageToAllAsync(
			risk: Arg.Is(request.Risk),
			message: Arg.Is(request.Message),
			cancellationToken: Arg.Any<CancellationToken>());
	}
}
