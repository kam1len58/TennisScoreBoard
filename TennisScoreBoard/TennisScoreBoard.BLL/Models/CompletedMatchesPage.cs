
namespace TennisScoreBoard.BLL.Models;

public record CompletedMatchesPage(IReadOnlyList<CompletedMatch> Matches, int CurrentPage, int TotalPages);
