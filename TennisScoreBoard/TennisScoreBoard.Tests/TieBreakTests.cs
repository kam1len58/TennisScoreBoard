using TennisScoreBoard.BLL.Domain;
using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.Tests;

public class TieBreakTests
{
    [Fact]
    public void FirstPlayerWinsSevenToZero()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var tieBreak = new TieBreak(first, second);

        for (var i = 0; i < 7; i++)
            tieBreak.AddPoint(first);

        Assert.True(tieBreak.IsFinished);
        Assert.Equal(first, tieBreak.Winner);
        Assert.Equal(7, tieBreak.GetPoints(first));
        Assert.Equal(0, tieBreak.GetPoints(second));
    }

    [Fact]
    public void SecondPlayerWinsSevenToZero()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var tieBreak = new TieBreak(first, second);

        for (var i = 0; i < 7; i++)
            tieBreak.AddPoint(second);

        Assert.True(tieBreak.IsFinished);
        Assert.Equal(second, tieBreak.Winner);
        Assert.Equal(0, tieBreak.GetPoints(first));
        Assert.Equal(7, tieBreak.GetPoints(second));
    }

    [Fact]
    public void TwoPointLeadIsRequired()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var tieBreak = new TieBreak(first, second);

        for (var i = 0; i < 6; i++)
        {
            tieBreak.AddPoint(first);
            tieBreak.AddPoint(second);
        }

        tieBreak.AddPoint(first);

        Assert.False(tieBreak.IsFinished);
        Assert.Null(tieBreak.Winner);
        Assert.Equal(7, tieBreak.GetPoints(first));
        Assert.Equal(6, tieBreak.GetPoints(second));

        tieBreak.AddPoint(first);

        Assert.True(tieBreak.IsFinished);
        Assert.Equal(first, tieBreak.Winner);
        Assert.Equal(8, tieBreak.GetPoints(first));
        Assert.Equal(6, tieBreak.GetPoints(second));
    }

    [Fact]
    public void SamePlayersThrow()
    {
        Assert.Throws<PlayersMustBeDifferentException>(
            () => new TieBreak(TestPlayers.First, TestPlayers.First));
    }

    [Fact]
    public void PlayerNotInTieBreakCannotScore()
    {
        var tieBreak = new TieBreak(TestPlayers.First, TestPlayers.Second);
        var outsider = new Player(3, "Aleksandr");

        Assert.Throws<PlayerNotInMatchException>(() => tieBreak.AddPoint(outsider));
        Assert.Throws<PlayerNotInMatchException>(() => tieBreak.GetPoints(outsider));
    }

    [Fact]
    public void AddPointAfterFinishThrows()
    {
        var first = TestPlayers.First;
        var tieBreak = new TieBreak(first, TestPlayers.Second);

        for (var i = 0; i < 7; i++)
            tieBreak.AddPoint(first);

        Assert.Throws<TieBreakAlreadyFinishedException>(() => tieBreak.AddPoint(first));
    }
}
