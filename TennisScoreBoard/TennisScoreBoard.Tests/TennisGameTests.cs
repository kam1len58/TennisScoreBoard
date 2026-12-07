using TennisScoreBoard.BLL.Domain;
using TennisScoreBoard.BLL.Exceptions;
using TennisScoreBoard.Models;

namespace TennisScoreBoard.Tests;

public class TennisGameTests
{
    [Fact]
    public void FirstPlayerWinsAfterFourPoints()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var game = new TennisGame(first, second);

        for (int i = 0; i < 3; i++)
            game.AddPoint(first);

        Assert.False(game.IsFinished);
        Assert.Null(game.Winner);
        Assert.Equal("40", game.GetPoints(first));

        game.AddPoint(first);

        Assert.True(game.IsFinished);
        Assert.Equal(first, game.Winner);
    }

    [Fact]
    public void DeuceAndAdvantageWork()
    {
        var first = TestPlayers.First;
        var second = TestPlayers.Second;
        var game = new TennisGame(first, second);

        for (int i = 0; i < 3; i++)
        {
            game.AddPoint(first);
            game.AddPoint(second);
        }

        Assert.Equal("40", game.GetPoints(first));
        Assert.Equal("40", game.GetPoints(second));

        game.AddPoint(first);
        Assert.Equal("AD", game.GetPoints(first));

        game.AddPoint(second);
        Assert.Equal("40", game.GetPoints(first));
        Assert.Equal("40", game.GetPoints(second));

        game.AddPoint(first);
        game.AddPoint(first);

        Assert.True(game.IsFinished);
        Assert.Equal(first, game.Winner);
    }

    [Fact]
    public void PlayerNotInGameCannotScore()
    {
        var game = new TennisGame(TestPlayers.First, TestPlayers.Second);
        var outsider = new Player(3, "Aleksandr");

        Assert.Throws<PlayerNotInMatchException>(() => game.AddPoint(outsider));
    }

    [Fact]
    public void AddPointAfterFinishThrows()
    {
        var first = TestPlayers.First;
        var game = new TennisGame(first, TestPlayers.Second);

        for (int i = 0; i < 4; i++)
            game.AddPoint(first);

        Assert.Throws<GameAlreadyFinishedException>(() => game.AddPoint(first));
    }
}
