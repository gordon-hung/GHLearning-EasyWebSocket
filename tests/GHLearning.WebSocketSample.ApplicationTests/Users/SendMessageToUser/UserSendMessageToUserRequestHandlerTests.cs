using GHLearning.WebSocketSample.Application.Users.SendMessageToUser;
using GHLearning.WebSocketSample.Core.Users;
using NSubstitute;

namespace GHLearning.WebSocketSample.ApplicationTests.Users.SendMessageToUser;

public class UserSendMessageToUserRequestHandlerTests
{
	[Fact]
	public async Task Handle_ShouldCallSendMessageToUserAsync_WhenRequested()
	{
		// Arrange
		var fakeUserWebSocketService = Substitute.For<IUserWebSocketService>();

		var request = new UserSendMessageToUserRequest(
			UserId: "userId",
			Risk: Core.Users.Models.UserMessageRisk.Low,
			Message: "message");

		var handler = new UserSendMessageToUserRequestHandler(
			fakeUserWebSocketService);

		// Act
		await handler.Handle(request, CancellationToken.None).ConfigureAwait(false);

		// Assert
		_ = fakeUserWebSocketService
			.Received()
			.SendMessageToUserAsync(
			userId: Arg.Is(request.UserId),
			risk: Arg.Is(request.Risk),
			message: Arg.Is(request.Message),
			cancellationToken: Arg.Any<CancellationToken>());
	}
}
