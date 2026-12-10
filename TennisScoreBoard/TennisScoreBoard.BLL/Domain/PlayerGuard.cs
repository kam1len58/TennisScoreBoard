using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.BLL.Domain;

public static class PlayerGuard
{
    public static (Player First, Player Second) EnsureDifferent(Player first, Player second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Id == second.Id)
            throw new PlayersMustBeDifferentException();

        return (first, second);
    }
}
