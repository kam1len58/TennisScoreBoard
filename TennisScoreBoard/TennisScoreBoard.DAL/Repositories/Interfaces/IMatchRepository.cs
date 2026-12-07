using TennisScoreBoard.Models;

namespace TennisScoreBoard.DAL.Repositories.Interfaces;

public interface IMatchRepository
{
    Task<Match?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Match> AddAsync(Match match, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Match>> GetAsync(int limit, int offset, string? playerName, CancellationToken cancellationToken = default);

    Task<int> CountAsync(string? playerName, CancellationToken cancellationToken = default);
}
