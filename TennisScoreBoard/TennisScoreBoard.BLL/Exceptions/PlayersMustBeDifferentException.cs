
namespace TennisScoreBoard.BLL.Exceptions;

public class PlayersMustBeDifferentException()
    : BadRequestException("Players must be different.");
