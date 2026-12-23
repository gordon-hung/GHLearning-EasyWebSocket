using GHLearning.WebSocketSample.Core.Users.Models;
using MediatR;

namespace GHLearning.WebSocketSample.Application.Users.SendMessageToUser;
public record UserSendMessageToUserRequest(
	string UserId,
	UserMessageRisk Risk,
	string Message) : IRequest;
