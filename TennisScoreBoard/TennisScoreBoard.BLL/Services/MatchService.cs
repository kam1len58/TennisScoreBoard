using System.Collections.Concurrent;
using TennisScoreBoard.BLL.Domain;
using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.BLL.Models;
using TennisScoreBoard.BLL.Validators;
using TennisScoreBoard.DAL.Repositories.Interfaces;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.BLL.Services;

public class MatchService(
    IPlayerRepository playerRepository,
    IMatchRepository matchRepository,
    IMatchValidator matchValidator) : IMatchService
{
    private const int PageSize = 10;
    private readonly ConcurrentDictionary<Guid, TennisMatch> _matches = new();

    public async Task<MatchScore> AddPointAsync(Guid id, string playerName, CancellationToken cancellationToken = default)
    {
        if (!_matches.TryGetValue(id, out var match))
            throw new MatchNotFoundException(id);

        var player = match.FirstPlayer.Name == playerName
            ? match.FirstPlayer
            : match.SecondPlayer.Name == playerName
                ? match.SecondPlayer
                : throw new PlayerNotInMatchException(playerName);

        MatchScore score;
        bool justFinished;

        try
        {
            (score, justFinished) = match.AddPoint(player);
        }
        catch (MatchAlreadyFinishedException)
        {
            return match.GetScore();
        }

        if (!justFinished)
            return score;

        var winner = match.Winner
            ?? throw new InvalidMatchStateException("Finished match must have a winner.");

        var completedMatch = new Match(
            0,
            match.FirstPlayer.Id,
            match.SecondPlayer.Id,
            winner.Id
        );

        await matchRepository.AddAsync(completedMatch, cancellationToken);
        _matches.TryRemove(id, out _);

        return score;
    }

    public async Task<Guid> CreateAsync(string firstPlayerName, string secondPlayerName, CancellationToken cancellationToken)
    {
        var (first, second) = matchValidator.ValidateCreateMatch(firstPlayerName, secondPlayerName);

        var firstPlayer = await GetOrCreatePlayerAsync(first, cancellationToken);
        var secondPlayer = await GetOrCreatePlayerAsync(second, cancellationToken);

        var match = new TennisMatch(firstPlayer, secondPlayer);
        _matches[match.Id] = match;

        return match.Id;
    }

    public async Task<CompletedMatchesPage> GetMatchesAsync(int page, string? playerName, CancellationToken cancellationToken = default)
    {
        if (page < 0)
            throw new InvalidPageException();

        var offset = page * PageSize;

        var matches = await matchRepository.GetAsync(
            PageSize, offset, playerName, cancellationToken);

        var totalCount = await matchRepository.CountAsync(playerName, cancellationToken);
        var totalPages = (totalCount + PageSize - 1) / PageSize;

        var playerIds = matches
            .SelectMany(match => new[] { match.Player1, match.Player2, match.Winner })
            .Distinct()
            .ToArray();

        var players = await playerRepository.GetByIdsAsync(playerIds, cancellationToken);

        var completed = matches
            .Select(match => new CompletedMatch(
                match.Id,
                players[match.Player1].Name,
                players[match.Player2].Name,
                players[match.Winner].Name
                ))
            .ToList();

        return new CompletedMatchesPage(completed, page, totalPages);
    }

    public MatchScore GetScore(Guid id)
    {
        if (!_matches.TryGetValue(id, out var match))
            throw new MatchNotFoundException(id);

        return match.GetScore();
    }

    private async Task<Player> GetOrCreatePlayerAsync(string name, CancellationToken cancellationToken)
        => await playerRepository.GetByNameAsync(name, cancellationToken)
            ?? await playerRepository.AddAsync(name, cancellationToken);
}
