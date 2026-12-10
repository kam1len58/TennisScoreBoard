
namespace TennisScoreBoard.BLL.Models;

public record MatchScore(PlayerScore FirstPlayer, PlayerScore SecondPlayer, string? WinnerName);
