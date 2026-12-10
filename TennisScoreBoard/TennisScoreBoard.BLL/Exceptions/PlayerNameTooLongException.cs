
namespace TennisScoreBoard.BLL.Exceptions;

public class PlayerNameTooLongException(int maxLength)
    : BadRequestException($"Player name cannot be longer than {maxLength} characters.");
