
namespace TennisScoreBoard.API.Contracts.Responses;

public record MatchListResponse(IReadOnlyList<MatchListItemResponse> Matches, int CurrentPage, int TotalPages);
