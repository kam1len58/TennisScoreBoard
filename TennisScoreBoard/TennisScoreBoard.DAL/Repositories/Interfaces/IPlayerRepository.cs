using TennisScoreBoard.Models;

namespace TennisScoreBoard.DAL.Repositories.Interfaces;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Player?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<Player> AddAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<int, Player>> GetByIdsAsync(
    IReadOnlyCollection<int> ids,
    CancellationToken cancellationToken = default);
}
