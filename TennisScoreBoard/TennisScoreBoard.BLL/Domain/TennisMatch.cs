using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.BLL.Models;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.BLL.Domain;

public class TennisMatch(Player firstPlayer, Player secondPlayer)
{
    private readonly object _sync = new();

    private readonly (Player First, Player Second) _players =
        PlayerGuard.EnsureDifferent(firstPlayer, secondPlayer);

    private readonly List<TennisSet> _sets =
        [new TennisSet(firstPlayer, secondPlayer)];

    public Guid Id { get; } = Guid.CreateVersion7();

    public Player FirstPlayer => _players.First;
    public Player SecondPlayer => _players.Second;

    public IReadOnlyList<TennisSet> Sets
    {
        get
        {
            lock (_sync)
                return _sets.ToArray();
        }
    }

    public TennisSet CurrentSet => _sets[^1];

    public bool IsFinished
    {
        get
        {
            lock (_sync)
                return WinnerCore is not null;
        }
    }

    public Player? Winner
    {
        get
        {
            lock (_sync)
                return WinnerCore;
        }
    }

    public int FirstPlayerSets
    {
        get
        {
            lock (_sync)
                return SetsWonByCore(FirstPlayer);
        }
    }

    public int SecondPlayerSets
    {
        get
        {
            lock (_sync)
                return SetsWonByCore(SecondPlayer);
        }
    }

    public int SetsWonBy(Player player)
    {
        lock (_sync)
            return SetsWonByCore(player);
    }

    public MatchScore GetScore()
    {
        lock (_sync)
            return BuildScoreCore();
    }

    public (MatchScore Score, bool JustFinished) AddPoint(Player player)
    {
        lock (_sync)
        {
            if (WinnerCore is not null)
                throw new MatchAlreadyFinishedException();

            var set = _sets[^1];

            set.AddPoint(player);

            if (set.IsFinished && WinnerCore is null)
                _sets.Add(new TennisSet(firstPlayer, secondPlayer));

            return (BuildScoreCore(), WinnerCore is not null);
        }
    }

    private Player? WinnerCore
    {
        get
        {
            if (SetsWonByCore(FirstPlayer) == 2)
                return FirstPlayer;

            if (SetsWonByCore(SecondPlayer) == 2)
                return SecondPlayer;

            return null;
        }
    }

    private int SetsWonByCore(Player player) => _sets.Count(set => set.Winner?.Id == player.Id);

    private MatchScore BuildScoreCore()
        => new(
            new PlayerScore(
                FirstPlayer.Name,
                _sets[^1].FirstPlayerPoints,
                _sets[^1].FirstPlayerGames,
                SetsWonByCore(FirstPlayer),
                _sets[^1].FirstPlayerTieBreakPoints),
            new PlayerScore(
                SecondPlayer.Name,
                _sets[^1].SecondPlayerPoints,
                _sets[^1].SecondPlayerGames,
                SetsWonByCore(SecondPlayer),
                _sets[^1].SecondPlayerTieBreakPoints),
            WinnerCore?.Name);
}
