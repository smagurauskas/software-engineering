using Microsoft.EntityFrameworkCore;
using WordGame.Games.Application;
using WordGame.Games.Domain;

namespace WordGame.Games.Infrastructure;

// The module's own database: no other module reads or writes its tables
internal class GamesContext(DbContextOptions<GamesContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Game>().OwnsMany(g => g.Words, word =>
        {
            word.Property<int>("Id");
            word.HasKey("Id");
        });
}

internal class EfGameRepository(GamesContext db) : IGameRepository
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
