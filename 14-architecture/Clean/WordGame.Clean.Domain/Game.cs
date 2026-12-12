namespace WordGame.Clean.Domain;

public class Word(string english, string german)
{
    public int Id { get; private set; }
    public string English { get; private set; } = english;
    public string German { get; private set; } = german;
}

// A rule of the game was broken by the caller
public class GameRuleException(string message) : Exception(message);

// #region game-state
// The rules of the game, in plain C#: no database, no HTTP, no framework.
// The state can only be changed through methods that keep the rules.
public class Game
{
    public const int ExperiencePerWord = 10;

    private readonly List<GameWord> words = [];

    public int Id { get; private set; }
    public int Experience { get; private set; }
    public IReadOnlyList<GameWord> Words => words;

    public static Game Start(IEnumerable<Word> words)
    {
        var game = new Game();
        game.words.AddRange(words.Select(w => new GameWord(w.English, w.German)));
        return game.words.Count > 0 ? game : throw new GameRuleException("A game needs words");
    }
    // #endregion game-state

    // #region game-answer
    // Returns whether the translation was correct
    public bool Answer(string english, string translation)
    {
        var word = words.SingleOrDefault(w => w.English == english)
            ?? throw new GameRuleException($"'{english}' is not a word of this game");
        if (word.Answered)
        {
            throw new GameRuleException($"'{english}' is already answered");
        }

        word.Answered = true;
        var correct = word.IsTranslatedAs(translation);
        if (correct)
        {
            Experience += ExperiencePerWord;
        }

        return correct;
    }
    // #endregion game-answer
}

public class GameWord(string english, string german)
{
    public string English { get; private set; } = english;
    public string German { get; private set; } = german;
    public bool Answered { get; internal set; }

    public bool IsTranslatedAs(string translation) =>
        string.Equals(German, translation.Trim(), StringComparison.OrdinalIgnoreCase);
}
