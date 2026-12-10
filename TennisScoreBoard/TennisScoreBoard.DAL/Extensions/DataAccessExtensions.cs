using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using TennisScoreBoard.DAL.Repositories;
using TennisScoreBoard.DAL.Repositories.Interfaces;

namespace TennisScoreBoard.DAL.Extensions;

public static class DataAccessExtensions
{
    public static IServiceCollection AddDataAccess(
        this IServiceCollection services,
        string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'TennisScoreBoard' is not configured. " +
                "Set it via user-secrets: " +
                "dotnet user-secrets set \"ConnectionStrings:TennisScoreBoard\" \"Host=...;Port=...;Database=...;Username=...;Password=...\" " +
                "or via environment variable ConnectionStrings__TennisScoreBoard.");
        }

        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<IPlayerRepository, PlayerRepository>();
        services.AddSingleton<IMatchRepository, MatchRepository>();

        return services;
    }
}
