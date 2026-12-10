
namespace TennisScoreBoard.BLL.Exceptions;

public class GameAlreadyFinishedException()
    : ConflictException("Game is already finished.");

