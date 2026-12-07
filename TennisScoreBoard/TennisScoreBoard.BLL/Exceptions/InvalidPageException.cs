
namespace TennisScoreBoard.BLL.Exceptions;

public class InvalidPageException()
    : BadRequestException("Page cannot be negative.");
