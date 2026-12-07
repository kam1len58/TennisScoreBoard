
namespace TennisScoreBoard.BLL.Exceptions;

public class MatchNotFoundException(Guid id)
    : NotFoundException($"Match '{id}' not found.");
