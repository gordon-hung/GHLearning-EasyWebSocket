using System.ComponentModel.DataAnnotations;
using GHLearning.WebSocketSample.Core.Users.Models;

namespace GHLearning.WebSocketSample.WebSocketServer.ViewModels.Users;

public record UserSendToUserViewModel
{
	[Required]
	public UserMessageRisk Risk { get; init; } = UserMessageRisk.Low;
	[Required]
	public string Message { get; init; } = default!;
}
