using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.BLL.Domain;

public class TennisGame(Player firstPlayer, Player secondPlayer)
{
    private readonly (Player First, Player Second) _players =
        PlayerGuard.EnsureDifferent(firstPlayer, secondPlayer);

    private int _firstPoints;
    private int _secondPoints;

    public Player FirstPlayer => _players.First;
    public Player SecondPlayer => _players.Second;

    public Player? Winner
    {
        get
        {
            if (_firstPoints >= 4 && _firstPoints - _secondPoints >= 2)
                return FirstPlayer;

            if (_secondPoints >= 4 && _secondPoints - _firstPoints >= 2)
                return SecondPlayer;

            return null;
        }
    }
    public bool IsFinished => Winner is not null;


    public void AddPoint(Player player)
    {
        if (IsFinished)
            throw new GameAlreadyFinishedException();

        if (player.Id == FirstPlayer.Id)
            _firstPoints++;
        else if (player.Id == SecondPlayer.Id)
            _secondPoints++;
        else
            throw new PlayerNotInMatchException(player.Name);
    }

    public string GetPoints(Player player)
    {
        if (player.Id == FirstPlayer.Id)
            return ToText(ToPoint(_firstPoints, _secondPoints));

        if (player.Id == SecondPlayer.Id)
            return ToText(ToPoint(_secondPoints, _firstPoints));

        throw new PlayerNotInMatchException(player.Name);
    }

    private static TennisPoint ToPoint(int own, int opponent)
    {
        if (own >= 3 && opponent >= 3)
            return own > opponent ? TennisPoint.Advantage : TennisPoint.Forty;

        return own switch
        {
            0 => TennisPoint.Love,
            1 => TennisPoint.Fifteen,
            2 => TennisPoint.Thirty,
            _ => TennisPoint.Forty
        };
    }

    private static string ToText(TennisPoint tennisPoint) => tennisPoint switch
    {
        TennisPoint.Love => "0",
        TennisPoint.Fifteen => "15",
        TennisPoint.Thirty => "30",
        TennisPoint.Forty => "40",
        TennisPoint.Advantage => "AD",
        _ => throw new InvalidTennisPointException(tennisPoint)
    };
}
