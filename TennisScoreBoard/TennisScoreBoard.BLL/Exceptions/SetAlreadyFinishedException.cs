
namespace TennisScoreBoard.BLL.Exceptions;

public class SetAlreadyFinishedException()
    : ConflictException("Set is already finished.");
