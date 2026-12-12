using Microsoft.EntityFrameworkCore;
using WordGame.Words.Contracts;

namespace WordGame.Words;

// The Words module is a simple list of words, so it has no layers: one class
// for the data, one for the database, one for the facade. A module chooses
// the inner architecture that its problem needs.

internal class Word
{
    public int Id { get; set; }
    public required string English { get; set; }
    public required string German { get; set; }
}

// The module's own database: no other module reads or writes its tables
internal class WordsContext(DbContextOptions<WordsContext> options) : DbContext(options)
{
    public DbSet<Word> Words => Set<Word>();

    public static void Seed(DbContext context)
    {
        if (context.Set<Word>().Any())
        {
            return;
        }

        context.Set<Word>().AddRange(new Dictionary<string, string>
        {
            ["hello"] = "hallo",
            ["world"] = "welt",
            ["example"] = "beispiel",
            ["computer"] = "computer",
            ["programming"] = "programmierung",
            ["language"] = "sprache",
            ["game"] = "spiel",
        }.Select(pair => new Word { English = pair.Key, German = pair.Value }));
        context.SaveChanges();
    }
}

// #region facade-implementation
// Implements the facade. Internal: other modules only ever see IWordsModule.
internal class WordsModule(WordsContext db) : IWordsModule
{
    public async Task<IReadOnlyList<WordDto>> GetRandomWordsAsync(
        int count, CancellationToken cancellation = default) =>
        await db.Words
            .OrderBy(_ => EF.Functions.Random())
            .Take(count)
            .Select(w => new WordDto(w.English, w.German))
            .ToListAsync(cancellation);
}
// #endregion facade-implementation
