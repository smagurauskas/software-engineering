namespace WordGame.Games.Domain;

// The Games module has real rules, so inside it the code is split like in clean
// architecture: Domain <- Application <- Infrastructure. Within one project the
// compiler cannot enforce that; ArchitectureTests in the test project do.

internal class GameRuleException(string message) : Exception(message);

internal class Game
{
    public const int ExperiencePerWord = 10;

    private readonly List<GameWord> words = [];

    public int Id { get; private set; }
    public int Experience { get; private set; }
    public IReadOnlyList<GameWord> Words => words;

    public static Game Start(IEnumerable<GameWord> words)
    {
        var game = new Game();
        game.words.AddRange(words);
        return game.words.Count > 0 ? game : throw new GameRuleException("A game needs words");
    }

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
}

internal class GameWord(string english, string german)
{
    public string English { get; private set; } = english;
    public string German { get; private set; } = german;
    public bool Answered { get; set; }

    public bool IsTranslatedAs(string translation) =>
        string.Equals(German, translation.Trim(), StringComparison.OrdinalIgnoreCase);
}
