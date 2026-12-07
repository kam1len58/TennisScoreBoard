
namespace TennisScoreBoard.BLL.Exceptions;

public class InvalidPlayerNameException()
    : BadRequestException("Invalid player name. Use English letters, single spaces, hyphens, and apostrophes only.");
