
namespace TennisScoreBoard.BLL.Exceptions;

public class MatchAlreadyFinishedException()
    : ConflictException("Match is already finished.");
