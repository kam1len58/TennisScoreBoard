
namespace TennisScoreBoard.BLL.Exceptions;

public class InvalidMatchStateException(string message)
    : InvalidStateException(message);

