using TennisScoreBoard.BLL.Domain;
using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.Tests;

public class TennisMatchTests
{
    private static void WinGame(TennisMatch match, Player player)
    {
        for (var i = 0; i < 4; i++)
            match.AddPoint(player);
    }

    private static void WinSet(TennisMatch match, Player player)
    {
        for (var i = 0; i < 6; i++)
            WinGame(match, player);
    }

    [Fact]
    public void MatchEndsAfterTwoSets()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var match = new TennisMatch(first, second);

        WinSet(match, first);

        Assert.False(match.IsFinished);
        Assert.Equal(1, match.FirstPlayerSets);
        Assert.Equal(0, match.SecondPlayerSets);
        Assert.Equal(2, match.Sets.Count);

        WinSet(match, first);

        Assert.True(match.IsFinished);
        Assert.Equal(first, match.Winner);
        Assert.Equal(2, match.FirstPlayerSets);
        Assert.Equal(0, match.SecondPlayerSets);
        Assert.Equal(2, match.Sets.Count);
    }

    [Fact]
    public void MatchGoesToThirdSetWhenScoreIsOneOne()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var match = new TennisMatch(first, second);

        WinSet(match, first);
        WinSet(match, second);

        Assert.False(match.IsFinished);
        Assert.Equal(1, match.FirstPlayerSets);
        Assert.Equal(1, match.SecondPlayerSets);
        Assert.Equal(3, match.Sets.Count);
        Assert.Equal(match.Sets[2], match.CurrentSet);

        WinSet(match, second);

        Assert.True(match.IsFinished);
        Assert.Equal(second, match.Winner);
        Assert.Equal(1, match.FirstPlayerSets);
        Assert.Equal(2, match.SecondPlayerSets);
        Assert.Equal(3, match.Sets.Count);
    }

    [Fact]
    public void NewSetStartsAfterFinishedSet()
    {
        var first = TestPlayers.First;
        var match = new TennisMatch(first, TestPlayers.Second);
        var firstSet = match.CurrentSet;

        WinSet(match, first);

        Assert.Single(match.Sets, firstSet);
        Assert.NotSame(firstSet, match.CurrentSet);
        Assert.False(match.CurrentSet.IsFinished);
    }

    [Fact]
    public void SamePlayersThrow()
    {
        Assert.Throws<PlayersMustBeDifferentException>(
            () => new TennisMatch(TestPlayers.First, TestPlayers.First));
    }

    [Fact]
    public void AddPointAfterMatchFinishedThrows()
    {
        var first = TestPlayers.First;
        var match = new TennisMatch(first, TestPlayers.Second);

        WinSet(match, first);
        WinSet(match, first);

        Assert.Throws<MatchAlreadyFinishedException>(() => { match.AddPoint(first); });
    }

    [Fact]
    public void GetScoreReturnsCurrentScore()
    {
        var match = new TennisMatch(TestPlayers.First, TestPlayers.Second);

        match.AddPoint(TestPlayers.First);
        match.AddPoint(TestPlayers.Second);

        var score = match.GetScore();

        Assert.Equal("Ivan", score.FirstPlayer.Name);
        Assert.Equal("Petr", score.SecondPlayer.Name);
        Assert.Equal("15", score.FirstPlayer.Points);
        Assert.Equal("15", score.SecondPlayer.Points);
        Assert.Equal(0, score.FirstPlayer.Games);
        Assert.Equal(0, score.SecondPlayer.Games);
        Assert.Equal(0, score.FirstPlayer.Sets);
        Assert.Equal(0, score.SecondPlayer.Sets);
        Assert.Null(score.FirstPlayer.TieBreakPoints);
        Assert.Null(score.SecondPlayer.TieBreakPoints);
        Assert.Null(score.WinnerName);
    }

    [Fact]
    public void GetScoreReturnsTieBreakPointsForBothPlayers()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var match = new TennisMatch(first, second);

        for (var i = 0; i < 6; i++)
        {
            WinGame(match, first);
            WinGame(match, second);
        }

        for (var i = 0; i < 5; i++)
            match.AddPoint(first);

        for (var i = 0; i < 4; i++)
            match.AddPoint(second);

        var score = match.GetScore();

        Assert.Null(score.FirstPlayer.Points);
        Assert.Null(score.SecondPlayer.Points);
        Assert.Equal(5, score.FirstPlayer.TieBreakPoints);
        Assert.Equal(4, score.SecondPlayer.TieBreakPoints);
        Assert.Equal(6, score.FirstPlayer.Games);
        Assert.Equal(6, score.SecondPlayer.Games);
        Assert.Null(score.WinnerName);
    }

    [Fact]
    public void GetScoreReturnsWinnerAfterMatchFinished()
    {
        var first = TestPlayers.First;
        var match = new TennisMatch(first, TestPlayers.Second);

        WinSet(match, first);
        WinSet(match, first);

        var score = match.GetScore();

        Assert.Equal("Ivan", score.WinnerName);
        Assert.Equal(2, score.FirstPlayer.Sets);
        Assert.Equal(0, score.SecondPlayer.Sets);
    }

    [Fact]
    public void GetScoreReturnsSnapshotThatDoesNotChange()
    {
        var first = TestPlayers.First;
        var match = new TennisMatch(first, TestPlayers.Second);

        match.AddPoint(first);
        var before = match.GetScore();

        match.AddPoint(first);
        var after = match.GetScore();

        Assert.Equal("15", before.FirstPlayer.Points);
        Assert.Equal("30", after.FirstPlayer.Points);
    }
}
