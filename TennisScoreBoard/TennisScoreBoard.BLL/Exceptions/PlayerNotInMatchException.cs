
namespace TennisScoreBoard.BLL.Exceptions;

public class PlayerNotInMatchException(string playerName)
    : BadRequestException($"Player '{playerName}' does not participate in this match.");
