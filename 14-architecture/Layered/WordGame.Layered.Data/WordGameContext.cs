using Microsoft.EntityFrameworkCore;

namespace WordGame.Layered.Data;

// #region entities
// Entities are shaped by the database: public setters, no behavior.
// The rules of the game live in the layer above (GameService).
public class Word
{
    public int Id { get; set; }
    public required string English { get; set; }
    public required string German { get; set; }
}

public class Game
{
    public int Id { get; set; }
    public int Experience { get; set; }
    public List<GameWord> Words { get; set; } = [];
}

public class GameWord
{
    public int Id { get; set; }
    public required string English { get; set; }
    public required string German { get; set; }
    public bool Answered { get; set; }
}
// #endregion entities

public class WordGameContext(DbContextOptions<WordGameContext> options) : DbContext(options)
{
    public DbSet<Word> Words => Set<Word>();
    public DbSet<Game> Games => Set<Game>();

    // Fills an empty database with starter words when it is created
    public static void Seed(DbContext context)
    {
        if (context.Set<Word>().Any())
        {
            return;
        }

        context.Set<Word>().AddRange(StarterWords.Select(pair => new Word { English = pair.Key, German = pair.Value }));
        context.SaveChanges();
    }

    public static readonly IReadOnlyDictionary<string, string> StarterWords = new Dictionary<string, string>
    {
        ["hello"] = "hallo",
        ["world"] = "welt",
        ["example"] = "beispiel",
        ["computer"] = "computer",
        ["programming"] = "programmierung",
        ["language"] = "sprache",
        ["game"] = "spiel",
    };
}
