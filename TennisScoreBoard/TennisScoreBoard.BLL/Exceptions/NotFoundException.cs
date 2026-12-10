
namespace TennisScoreBoard.BLL.Exceptions;

public abstract class NotFoundException(string message)
    : TennisScoreBoardException(message);