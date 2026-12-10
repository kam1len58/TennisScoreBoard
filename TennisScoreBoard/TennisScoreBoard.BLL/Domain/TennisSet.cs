using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.BLL.Domain;

public class TennisSet(Player firstPlayer, Player secondPlayer)
{
    private readonly (Player First, Player Second) _players =
        PlayerGuard.EnsureDifferent(firstPlayer, secondPlayer);

    private int _firstGames;
    private int _secondGames;
    private TennisGame? _currentGame = new(firstPlayer, secondPlayer);
    private TieBreak? _currentTieBreak;

    public Player FirstPlayer => _players.First;
    public Player SecondPlayer => _players.Second;

    public int FirstPlayerGames => _firstGames;
    public int SecondPlayerGames => _secondGames;

    public bool IsTieBreak => _currentTieBreak is not null;
    public bool IsFinished => Winner is not null;

    public Player? Winner
    {
        get
        {
            if (_firstGames >= 6 && _firstGames - _secondGames >= 2)
                return FirstPlayer;

            if (_secondGames >= 6 && _secondGames - _firstGames >= 2)
                return SecondPlayer;

            if (_firstGames == 7 && _secondGames == 6)
                return FirstPlayer;

            if (_secondGames == 7 && _firstGames == 6)
                return SecondPlayer;

            return null;
        }
    }

    public string? FirstPlayerPoints => _currentGame?.GetPoints(FirstPlayer);
    public string? SecondPlayerPoints => _currentGame?.GetPoints(SecondPlayer);
    public int? FirstPlayerTieBreakPoints => _currentTieBreak?.GetPoints(FirstPlayer);
    public int? SecondPlayerTieBreakPoints => _currentTieBreak?.GetPoints(SecondPlayer);

    public void AddPoint(Player player)
    {
        if (IsFinished)
            throw new SetAlreadyFinishedException();

        if (_currentTieBreak is not null)
        {
            _currentTieBreak.AddPoint(player);

            if (!_currentTieBreak.IsFinished)
                return;

            var tieBreakWinner = _currentTieBreak.Winner
                ?? throw new InvalidMatchStateException("Finished tie-break must have a winner.");

            if (tieBreakWinner.Id == FirstPlayer.Id)
                _firstGames++;
            else
                _secondGames++;

            _currentTieBreak = null;
            return;
        }

        var game = _currentGame
            ?? throw new InvalidMatchStateException("Current game is missing.");

        game.AddPoint(player);

        if (!game.IsFinished)
            return;

        var gameWinner = game.Winner
            ?? throw new InvalidMatchStateException("Finished game must have a winner.");

        if (gameWinner.Id == FirstPlayer.Id)
            _firstGames++;
        else
            _secondGames++;

        _currentGame = null;

        if (Winner is not null)
            return;

        if (_firstGames == 6 && _secondGames == 6)
            _currentTieBreak = new TieBreak(FirstPlayer, SecondPlayer);
        else
            _currentGame = new TennisGame(FirstPlayer, SecondPlayer);
    }
}
