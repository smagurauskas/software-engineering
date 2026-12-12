using Microsoft.EntityFrameworkCore;
using WordGame.Clean.Application;
using WordGame.Clean.Domain;

namespace WordGame.Clean.Infrastructure;

public class WordGameContext(DbContextOptions<WordGameContext> options) : DbContext(options)
{
    public DbSet<Word> Words => Set<Word>();
    public DbSet<Game> Games => Set<Game>();

    // How the domain classes are stored is configured here, not with attributes on them
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Game>().OwnsMany(g => g.Words, word =>
        {
            word.Property<int>("Id");
            word.HasKey("Id");
        });

    // Fills an empty database with starter words when it is created
    public static void Seed(DbContext context)
    {
        if (context.Set<Word>().Any())
        {
            return;
        }

        context.Set<Word>().AddRange(StarterWords.Select(pair => new Word(pair.Key, pair.Value)));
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

// #region ef-repositories
// The only classes that know the words and games are stored with EF Core
public class EfWordRepository(WordGameContext db) : IWordRepository
{
    public async Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellation = default) =>
        await db.Words.AsNoTracking().ToListAsync(cancellation);
}

public class EfGameRepository(WordGameContext db) : IGameRepository
{
    public Task<Game?> FindAsync(int id, CancellationToken cancellation = default) =>
        db.Games.SingleOrDefaultAsync(g => g.Id == id, cancellation);

    public async Task AddAsync(Game game, CancellationToken cancellation = default)
    {
        db.Games.Add(game);
        await db.SaveChangesAsync(cancellation);
    }

    public Task SaveAsync(Game game, CancellationToken cancellation = default) =>
        db.SaveChangesAsync(cancellation);
}
// #endregion ef-repositories
