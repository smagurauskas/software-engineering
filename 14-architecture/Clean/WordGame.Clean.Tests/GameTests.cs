using WordGame.Clean.Domain;

namespace WordGame.Clean.Tests;

// The rules are tested without a database, a web server or mocks:
// the domain is plain C#
// #region domain-test
public class GameTests
{
    private static Game NewGame() => Game.Start([new Word("hello", "hallo"), new Word("world", "welt")]);

    [Fact]
    public void Answer_Correct_AddsExperience()
    {
        var game = NewGame();

        Assert.True(game.Answer("hello", " Hallo "));
        Assert.Equal(Game.ExperiencePerWord, game.Experience);
    }

    [Fact]
    public void Answer_SameWordTwice_IsRejected()
    {
        var game = NewGame();
        game.Answer("hello", "falsch");

        Assert.Throws<GameRuleException>(() => game.Answer("hello", "hallo"));
    }
    // #endregion domain-test

    [Fact]
    public void Answer_Wrong_AddsNoExperience()
    {
        var game = NewGame();

        Assert.False(game.Answer("hello", "falsch"));
        Assert.Equal(0, game.Experience);
    }

    [Fact]
    public void Answer_WordNotInGame_IsRejected() =>
        Assert.Throws<GameRuleException>(() => NewGame().Answer("computer", "computer"));

    [Fact]
    public void Start_WithoutWords_IsRejected() =>
        Assert.Throws<GameRuleException>(() => Game.Start([]));
}
