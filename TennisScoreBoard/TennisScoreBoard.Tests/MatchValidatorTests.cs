using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.BLL.Validators;

namespace TennisScoreBoard.Tests;

public class MatchValidatorTests
{
    private readonly MatchValidator _validator = new();

    [Fact]
    public void NamesAreTrimmed()
    {
        var (first, second) = _validator.ValidateCreateMatch("  Ivan  ", "  Petr  ");

        Assert.Equal("Ivan", first);
        Assert.Equal("Petr", second);
    }

    [Fact]
    public void SameNamesThrow()
    {
        Assert.Throws<PlayersMustBeDifferentException>(
            () => _validator.ValidateCreateMatch("Ivan", "Ivan"));
    }

    [Theory]
    [InlineData("Ivan123")]
    [InlineData("Иван")]
    [InlineData("Ivan!")]
    public void InvalidCharactersThrow(string name)
    {
        Assert.Throws<InvalidPlayerNameException>(
            () => _validator.ValidateCreateMatch(name, "Petr"));
    }
}
