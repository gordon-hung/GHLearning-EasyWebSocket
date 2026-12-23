using GHLearning.WebSocketSample.Core.Users.Models;
using MediatR;

namespace GHLearning.WebSocketSample.Application.Users.SendMessageToAll;
public record UserSendMessageToAllRequest(
	UserMessageRisk Risk,
	string Message) : IRequest;
