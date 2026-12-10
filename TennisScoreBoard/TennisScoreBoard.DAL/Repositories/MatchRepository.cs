using Dapper;
using Npgsql;
using TennisScoreBoard.DAL.Repositories.Interfaces;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.DAL.Repositories;

public class MatchRepository(NpgsqlDataSource dataSource) : IMatchRepository
{
    public async Task<Match> AddAsync(Match match, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleAsync<Match>(
            new CommandDefinition("""  
                INSERT INTO matches (player1, player2, winner) 
                VALUES (@Player1, @Player2, @Winner)
                RETURNING id, player1, player2, winner
                """, match, cancellationToken: cancellationToken));
    }

    public async Task<int> CountAsync(string? playerName, CancellationToken cancellationToken = default)
    {
        var sql = """
            SELECT count(*)::int
            FROM matches m
            JOIN players p1 ON p1.id = m.player1
            JOIN players p2 ON p2.id = m.player2
            """;

        var parameters = new DynamicParameters();

        if (playerName is not null)
        {
            sql += " WHERE p1.name = @playerName OR p2.name = @playerName";
            parameters.Add("playerName", playerName);
        }

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Match>> GetAsync(int limit, int offset, string? playerName, CancellationToken cancellationToken = default)
    {
        var sql = """
            SELECT m.id, m.player1, m.player2, m.winner
            FROM matches m
            JOIN players p1 ON p1.id = m.player1
            JOIN players p2 ON p2.id = m.player2
            """;

        var parameters = new DynamicParameters();
        parameters.Add("limit", limit);
        parameters.Add("offset", offset);

        if (playerName is not null)
        {
            sql += " WHERE p1.name = @playerName OR p2.name = @playerName";
            parameters.Add("playerName", playerName);
        }

        sql += " ORDER BY m.id DESC LIMIT @limit OFFSET @offset";

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        var matches = await connection.QueryAsync<Match>(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));

        return matches.AsList();
    }

    public async Task<Match?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Match>(
            new CommandDefinition("SELECT id, player1, player2, winner FROM matches WHERE id = @id", new { id }, cancellationToken: cancellationToken));
    }
}
