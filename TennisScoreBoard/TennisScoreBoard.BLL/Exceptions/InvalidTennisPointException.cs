using TennisScoreBoard.BLL.Domain;

namespace TennisScoreBoard.BLL.Exceptions;

public class InvalidTennisPointException(TennisPoint point)
    : InvalidStateException($"Unexpected tennis point value: {point}.");
