using GHLearning.WebSocketSample.Application.Users.ForceDisconnectAllUsers;
using GHLearning.WebSocketSample.Core.Users;
using NSubstitute;

namespace GHLearning.WebSocketSample.ApplicationTests.Users.ForceDisconnectAllUsers;

public class UserForceDisconnectAllUsersRequestHandlerTests
{
	[Fact]
	public async Task Handle_ShouldCallForceDisconnectAllUsersAsync_WhenRequested()
	{
		// Arrange
		var fakeUserWebSocketService = Substitute.For<IUserWebSocketService>();

		var handler = new UserForceDisconnectAllUsersRequestHandler(
			fakeUserWebSocketService);

		// Act
		await handler.Handle(new(), CancellationToken.None).ConfigureAwait(false);

		// Assert
		_ = fakeUserWebSocketService
			.Received()
			.ForceDisconnectAllUsersAsync(
			cancellationToken: Arg.Any<CancellationToken>());
	}
}
