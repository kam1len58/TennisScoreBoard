
namespace TennisScoreBoard.BLL.Exceptions;

public abstract class ConflictException(string message)
    : TennisScoreBoardException(message);
