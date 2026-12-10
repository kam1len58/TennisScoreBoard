
namespace TennisScoreBoard.BLL.Validators;

public interface IMatchValidator
{
    (string First, string Second) ValidateCreateMatch(string? firstPlayerName, string? secondPlayerName);
}
