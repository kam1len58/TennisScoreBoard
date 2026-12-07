using TennisScoreBoard.API.Contracts.Responses;
using TennisScoreBoard.BLL.Models;

namespace TennisScoreBoard.API.Mappers;

public static class MatchListResponseMapper
{
    public static MatchListResponse Map(CompletedMatchesPage page)
    {
        var matches = page.Matches
            .Select(match => new MatchListItemResponse(
                match.FirstPlayerName,
                match.SecondPlayerName,
                match.WinnerName))
            .ToList();

        return new MatchListResponse(matches, page.CurrentPage, page.TotalPages);
    }
}