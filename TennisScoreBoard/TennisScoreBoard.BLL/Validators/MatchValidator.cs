using System.Text.RegularExpressions;
using TennisScoreBoard.BLL.Exceptions;

namespace TennisScoreBoard.BLL.Validators;

public sealed class MatchValidator : IMatchValidator
{
    private const int PlayerNameMaxLength = 100;

    private static readonly Regex ValidNamePattern = new(
        @"^[A-Za-z]+(?:[ '\-][A-Za-z]+)*$",
        RegexOptions.Compiled);

    public (string First, string Second) ValidateCreateMatch(
        string? firstPlayerName,
        string? secondPlayerName)
    {
        var first = NormalizeName(firstPlayerName);
        var second = NormalizeName(secondPlayerName);

        if (string.Equals(first, second, StringComparison.Ordinal))
            throw new PlayersMustBeDifferentException();

        return (first, second);
    }

    private static string NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new PlayerNameEmptyException();

        var trimmed = name.Trim();

        if (trimmed.Length > PlayerNameMaxLength)
            throw new PlayerNameTooLongException(PlayerNameMaxLength);

        if (!ValidNamePattern.IsMatch(trimmed))
            throw new InvalidPlayerNameException();

        return trimmed;
    }
}