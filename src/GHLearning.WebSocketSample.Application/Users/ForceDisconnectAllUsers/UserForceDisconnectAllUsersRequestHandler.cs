using GHLearning.WebSocketSample.Core.Users;
using MediatR;

namespace GHLearning.WebSocketSample.Application.Users.ForceDisconnectAllUsers;

internal class UserForceDisconnectAllUsersRequestHandler(IUserWebSocketService userWebSocket) : IRequestHandler<UserForceDisconnectAllUsersRequest>
{
	public Task Handle(UserForceDisconnectAllUsersRequest request, CancellationToken cancellationToken)
		=> userWebSocket.ForceDisconnectAllUsersAsync(cancellationToken);
}
