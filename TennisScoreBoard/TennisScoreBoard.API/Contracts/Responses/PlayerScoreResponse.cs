
namespace TennisScoreBoard.API.Contracts.Responses;

public record PlayerScoreResponse(string Name, string? Points, int Games, int Sets, int? TieBreakPoints);
