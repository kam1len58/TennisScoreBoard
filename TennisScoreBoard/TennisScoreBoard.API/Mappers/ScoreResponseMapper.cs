using TennisScoreBoard.API.Contracts.Responses;
using TennisScoreBoard.BLL.Models;

namespace TennisScoreBoard.API.Mappers;

public static class ScoreResponseMapper
{
    public static ScoreResponse Map(MatchScore match)
        => new(
            new PlayerScoreResponse(
                match.FirstPlayer.Name,
                match.FirstPlayer.Points,
                match.FirstPlayer.Games,
                match.FirstPlayer.Sets,
                match.FirstPlayer.TieBreakPoints),
            new PlayerScoreResponse(
                match.SecondPlayer.Name,
                match.SecondPlayer.Points,
                match.SecondPlayer.Games,
                match.SecondPlayer.Sets,
                match.SecondPlayer.TieBreakPoints),
            match.WinnerName);
}