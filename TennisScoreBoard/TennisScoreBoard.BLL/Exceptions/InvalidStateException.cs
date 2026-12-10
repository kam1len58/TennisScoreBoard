
namespace TennisScoreBoard.BLL.Exceptions;

public abstract class InvalidStateException(string message)
    : TennisScoreBoardException(message);

