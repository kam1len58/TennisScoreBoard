using Dapper;
using Npgsql;
using TennisScoreBoard.DAL.Repositories.Interfaces;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.DAL.Repositories;

public class PlayerRepository(NpgsqlDataSource dataSource) : IPlayerRepository
{
    public async Task<Player> AddAsync(string name, CancellationToken cancellationToken = default)
    {
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        var inserted = await connection.QuerySingleOrDefaultAsync<Player>(
            new CommandDefinition("""
                INSERT INTO players (name) VALUES (@name)
                ON CONFLICT DO NOTHING
                RETURNING id, name
                """, new { name }, cancellationToken: cancellationToken));

        if (inserted is not null)
            return inserted;

        return await connection.QuerySingleAsync<Player>(
            new CommandDefinition("SELECT id, name FROM players WHERE name = @name", new { name }, cancellationToken: cancellationToken));
    }

    public async Task<Player?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Player>(
            new CommandDefinition("SELECT id, name FROM players WHERE id = @id", new { id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyDictionary<int, Player>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return new Dictionary<int, Player>();

        const string sql = "SELECT id, name FROM players WHERE id = ANY(@ids)";

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var players = await connection.QueryAsync<Player>(
            new CommandDefinition(sql, new { ids = ids.ToArray() }, cancellationToken: cancellationToken));

        return players.ToDictionary(player => player.Id);
    }

    public async Task<Player?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Player>(
            new CommandDefinition("SELECT id, name FROM players WHERE name = @name LIMIT 1", new { name }, cancellationToken: cancellationToken));
    }
}
