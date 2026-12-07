
namespace TennisScoreBoard.BLL.Models;

public record PlayerScore(string Name, string? Points, int Games, int Sets, int? TieBreakPoints);
