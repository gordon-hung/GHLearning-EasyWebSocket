using MediatR;

namespace GHLearning.WebSocketSample.Application.Users.ForceDisconnectUser;
public record UserForceDisconnectUserRequest(
	string UserId) : IRequest;
