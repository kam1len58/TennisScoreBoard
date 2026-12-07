using TennisScoreBoard.BLL.Domain;
using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.Tests;

public class TennisSetTests
{
    private static void WinGame(TennisSet set, Player player)
    {
        for (var i = 0; i < 4; i++)
            set.AddPoint(player);
    }

    [Fact]
    public void FirstPlayerWinsSetSixToZero()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var set = new TennisSet(first, second);

        for (var i = 0; i < 6; i++)
            WinGame(set, first);

        Assert.True(set.IsFinished);
        Assert.Equal(first, set.Winner);
        Assert.Equal(6, set.FirstPlayerGames);
        Assert.Equal(0, set.SecondPlayerGames);
        Assert.False(set.IsTieBreak);
    }

    [Fact]
    public void SetNeedsTwoGameLead()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var set = new TennisSet(first, second);

        for (var i = 0; i < 5; i++)
        {
            WinGame(set, first);
            WinGame(set, second);
        }

        WinGame(set, first);

        Assert.Equal(6, set.FirstPlayerGames);
        Assert.Equal(5, set.SecondPlayerGames);
        Assert.False(set.IsFinished);
        Assert.Null(set.Winner);

        WinGame(set, first);

        Assert.Equal(7, set.FirstPlayerGames);
        Assert.Equal(5, set.SecondPlayerGames);
        Assert.True(set.IsFinished);
        Assert.Equal(first, set.Winner);
    }

    [Fact]
    public void TieBreakStartsAtSixAll()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var set = new TennisSet(first, second);

        for (var i = 0; i < 6; i++)
        {
            WinGame(set, first);
            WinGame(set, second);
        }

        Assert.Equal(6, set.FirstPlayerGames);
        Assert.Equal(6, set.SecondPlayerGames);
        Assert.True(set.IsTieBreak);
        Assert.False(set.IsFinished);
        Assert.Null(set.Winner);
        Assert.Null(set.FirstPlayerPoints);
        Assert.Null(set.SecondPlayerPoints);
        Assert.Equal(0, set.FirstPlayerTieBreakPoints);
        Assert.Equal(0, set.SecondPlayerTieBreakPoints);
    }

    [Fact]
    public void TieBreakWinsSetSevenToSix()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var set = new TennisSet(first, second);

        for (var i = 0; i < 6; i++)
        {
            WinGame(set, first);
            WinGame(set, second);
        }

        for (var i = 0; i < 7; i++)
            set.AddPoint(first);

        Assert.False(set.IsTieBreak);
        Assert.True(set.IsFinished);
        Assert.Equal(first, set.Winner);
        Assert.Equal(7, set.FirstPlayerGames);
        Assert.Equal(6, set.SecondPlayerGames);
    }

    [Fact]
    public void TieBreakNeedsTwoPointLead()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var set = new TennisSet(first, second);

        for (var i = 0; i < 6; i++)
        {
            WinGame(set, first);
            WinGame(set, second);
        }

        for (var i = 0; i < 6; i++)
        {
            set.AddPoint(first);
            set.AddPoint(second);
        }

        set.AddPoint(first);

        Assert.True(set.IsTieBreak);
        Assert.False(set.IsFinished);
        Assert.Equal(6, set.FirstPlayerGames);
        Assert.Equal(6, set.SecondPlayerGames);

        set.AddPoint(first);

        Assert.False(set.IsTieBreak);
        Assert.True(set.IsFinished);
        Assert.Equal(first, set.Winner);
        Assert.Equal(7, set.FirstPlayerGames);
        Assert.Equal(6, set.SecondPlayerGames);
    }

    [Fact]
    public void PlayerNotInSetCannotScore()
    {
        var set = new TennisSet(TestPlayers.First, TestPlayers.Second);
        var outsider = new Player(3, "Aleksandr");

        Assert.Throws<PlayerNotInMatchException>(() => set.AddPoint(outsider));
    }

    [Fact]
    public void AddPointAfterSetFinishedThrows()
    {
        var first = TestPlayers.First;
        var set = new TennisSet(first, TestPlayers.Second);

        for (var i = 0; i < 6; i++)
            WinGame(set, first);

        Assert.Throws<SetAlreadyFinishedException>(() => set.AddPoint(first));
    }
}
