using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace WordGame.Api;

public class Word
{
    public int Id { get; set; }
    public required string English { get; set; }
    public required string German { get; set; }
}

public class WordGameContext(DbContextOptions<WordGameContext> options) : DbContext(options)
{
    public DbSet<Word> Words => Set<Word>();

    // Runs after the migrations are applied: fills an empty database with starter words
    public static async Task SeedAsync(DbContext context, CancellationToken cancellation)
    {
        if (await context.Set<Word>().AnyAsync(cancellation))
        {
            return;
        }

        context.Set<Word>().AddRange(
            new Dictionary<string, string>
            {
                ["hello"] = "hallo",
                ["world"] = "welt",
                ["example"] = "beispiel",
                ["computer"] = "computer",
                ["programming"] = "programmierung",
                ["language"] = "sprache",
                ["game"] = "spiel",
            }.Select(pair => new Word { English = pair.Key, German = pair.Value }));
        await context.SaveChangesAsync(cancellation);
    }
}

// #region migrate
// Hosted services are started before the server starts accepting requests,
// so no request ever reaches a database without its tables.
public class MigrateOnStartup(IServiceProvider services, IOptions<DatabaseOptions> options, ILogger<MigrateOnStartup> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.MigrateOnStartup)
        {
            return;
        }

        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<WordGameContext>();
        logger.LogInformation("Applying database migrations");
        await context.Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
// #endregion migrate
