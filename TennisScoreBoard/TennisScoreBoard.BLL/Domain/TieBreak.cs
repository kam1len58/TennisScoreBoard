using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.BLL.Domain;

public class TieBreak(Player firstPlayer, Player secondPlayer)
{
    private int _firstPoints;
    private int _secondPoints;

    private readonly (Player First, Player Second) _players =
    PlayerGuard.EnsureDifferent(firstPlayer, secondPlayer);

    public Player FirstPlayer => _players.First;
    public Player SecondPlayer => _players.Second;

    public Player? Winner
    {
        get
        {
            if (_firstPoints >= 7 && _firstPoints - _secondPoints >= 2)
                return FirstPlayer;

            if (_secondPoints >= 7 && _secondPoints - _firstPoints >= 2)
                return SecondPlayer;

            return null;
        }
    }

    public bool IsFinished => Winner is not null;

    public void AddPoint(Player player)
    {
        if (IsFinished)
            throw new TieBreakAlreadyFinishedException();

        if (player.Id == FirstPlayer.Id)
            _firstPoints++;
        else if (player.Id == SecondPlayer.Id)
            _secondPoints++;
        else
            throw new PlayerNotInMatchException(player.Name);
    }

    public int GetPoints(Player player)
    {
        if (player.Id == FirstPlayer.Id)
            return _firstPoints;

        if (player.Id == SecondPlayer.Id)
            return _secondPoints;

        throw new PlayerNotInMatchException(player.Name);
    }
}
