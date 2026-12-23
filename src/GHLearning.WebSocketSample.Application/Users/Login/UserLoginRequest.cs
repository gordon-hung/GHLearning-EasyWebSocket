using MediatR;

namespace GHLearning.WebSocketSample.Application.Users.Login;
public record UserLoginRequest(
	string Account,
	string Password) : IRequest<UserLoginResponse>;
