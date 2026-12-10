
namespace TennisScoreBoard.BLL.Exceptions;

public abstract class BadRequestException(string message)
    : TennisScoreBoardException(message);
