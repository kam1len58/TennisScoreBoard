using TennisScoreBoard.BLL.Models;

namespace TennisScoreBoard.BLL.Services;

public interface IMatchService
{
    Task<Guid> CreateAsync(string firstPlayerName, string secondPlayerName, CancellationToken cancellationToken = default);

    MatchScore GetScore(Guid id);

    Task<MatchScore> AddPointAsync(Guid id, string playerName, CancellationToken cancellationToken = default);

    Task<CompletedMatchesPage> GetMatchesAsync(int page, string? playerName, CancellationToken cancellationToken = default);
}