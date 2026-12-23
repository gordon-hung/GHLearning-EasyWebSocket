using GHLearning.WebSocketSample.Application.Users.Login;
using GHLearning.WebSocketSample.SharedKernel.Abstractions.Authentication;
using NSubstitute;

namespace GHLearning.WebSocketSample.ApplicationTests.Users.Login;

public class UserLoginRequestHandlerTests
{
	[Fact]
	public async Task Handle_ShouldCallForceDisconnectUserAsync_WhenRequested()
	{
		// Arrange
		var fakeTokenProvider = Substitute.For<ITokenProvider>();

		var request = new UserLoginRequest(
			Account: "account",
			Password: "password");

		var handler = new UserLoginRequestHandler(
			fakeTokenProvider);

		var token = "generated";
		_ = fakeTokenProvider
			.GenerateToken(
			account: Arg.Is(request.Account))
			.Returns(token);

		// Act
		var actual = await handler.Handle(request, CancellationToken.None).ConfigureAwait(false);

		// Assert
		Assert.NotNull(actual);
		Assert.Equal(token, actual.Token);
	}
}
