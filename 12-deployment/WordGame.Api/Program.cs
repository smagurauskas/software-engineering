using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WordGame.Api;

var builder = WebApplication.CreateBuilder(args);

// #region bind-options
// ValidateOnStart: invalid configuration stops the application when it starts,
// instead of failing the first request that happens to read it
builder.Services.AddOptions<GameOptions>()
    .Bind(builder.Configuration.GetSection(GameOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<DatabaseOptions>()
    .Bind(builder.Configuration.GetSection(DatabaseOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();
// #endregion bind-options

// #region database
builder.Services.AddDbContext<WordGameContext>((services, options) => options
    .UseNpgsql(services.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString)
    .UseAsyncSeeding((context, _, cancellation) => WordGameContext.SeedAsync(context, cancellation)));
builder.Services.AddHostedService<MigrateOnStartup>();
// #endregion database

// #region health-services
// "ready" checks what the application needs to serve requests: here, the database
builder.Services.AddHealthChecks()
    .AddDbContextCheck<WordGameContext>(tags: ["ready"]);
// #endregion health-services

var app = builder.Build();

// #region health-endpoints
// Live: the process runs and answers. Runs no checks, so a slow database cannot make it fail.
app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
// Ready: the application can do its job, so it may be sent traffic
app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });
// #endregion health-endpoints

app.MapGet("/api/games/new", async (WordGameContext db, IOptions<GameOptions> options) =>
{
    var words = await db.Words
        .OrderBy(_ => EF.Functions.Random())
        .Take(options.Value.WordsPerGame)
        .Select(w => w.English)
        .ToListAsync();
    return new { words, experiencePerWord = options.Value.ExperiencePerWord };
});

app.Run();

// Lets the tests start the application with WebApplicationFactory<Program>
public partial class Program;
