
namespace TennisScoreBoard.BLL.Exceptions;

public class TieBreakAlreadyFinishedException()
    : ConflictException("Tie-break is already finished.");