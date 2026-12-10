
namespace TennisScoreBoard.API.Contracts.Responses;

public record ScoreResponse(PlayerScoreResponse FirstPlayer, PlayerScoreResponse SecondPlayer, string? WinnerName);