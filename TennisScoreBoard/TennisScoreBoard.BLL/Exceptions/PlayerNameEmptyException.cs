
namespace TennisScoreBoard.BLL.Exceptions;

public class PlayerNameEmptyException()
    : BadRequestException("Player name cannot be empty.");

