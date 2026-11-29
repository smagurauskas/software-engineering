using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WordGame.Api;

namespace WordGame.Api.Tests;

// Starts the real application in memory with the given configuration, without a database:
// the connection string points to a port where nothing listens.
public class App(string environment = "Production", Dictionary<string, string?>? settings = null)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.ConfigureAppConfiguration((_, configuration) => configuration
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:ConnectionString"] = "Host=localhost;Port=1;Timeout=1",
                ["Database:MigrateOnStartup"] = "false",
            })
            .AddInMemoryCollection(settings ?? []));
    }

    public GameOptions GameOptions => Services.GetRequiredService<IOptions<GameOptions>>().Value;
}

// The tests of one collection never run at the same time: one of them sets an
// environment variable, which every application started meanwhile would see too
[Collection("Environment")]
public class StartupTests
{
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    // #region fail-fast
    [Fact]
    public void Start_InvalidConfiguration_FailsWithAllProblems()
    {
        using var app = new App(settings: new()
        {
            ["Database:ConnectionString"] = "",
            ["Game:WordsPerGame"] = "0",
        });

        // All invalid options are reported at once, not only the first one
        var error = Assert.Throws<AggregateException>(() => app.CreateClient());

        Assert.Equal(
            [
                "DataAnnotation validation failed for 'GameOptions' members: 'WordsPerGame' with the error: 'The field WordsPerGame must be between 1 and 20.'.",
                "DataAnnotation validation failed for 'DatabaseOptions' members: 'ConnectionString' with the error: 'The ConnectionString field is required.'.",
            ],
            error.InnerExceptions.Select(e => e.Message));
    }
    // #endregion fail-fast

    // #region health
    [Fact]
    public async Task Health_DatabaseUnreachable_LiveButNotReady()
    {
        using var app = new App();
        var client = app.CreateClient();

        var live = await client.GetAsync("/health/live", Cancellation);
        var ready = await client.GetAsync("/health/ready", Cancellation);

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
    }
    // #endregion health
}

// #region precedence
// The same key, set in several configuration sources: the source added later wins
[Collection("Environment")]
public class ConfigurationPrecedenceTests
{
    [Fact]
    public void WordsPerGame_OnlyBaseFile_ComesFromAppsettingsJson() =>
        Assert.Equal(5, new App("Production").GameOptions.WordsPerGame);

    [Fact]
    public void WordsPerGame_Development_ComesFromAppsettingsDevelopmentJson() =>
        Assert.Equal(3, new App("Development").GameOptions.WordsPerGame);

    [Fact]
    public void WordsPerGame_EnvironmentVariable_OverridesFiles()
    {
        // `__` stands for the `:` section separator, which not every OS allows in variable names
        Environment.SetEnvironmentVariable("Game__WordsPerGame", "8");
        try
        {
            Assert.Equal(8, new App("Development").GameOptions.WordsPerGame);
        }
        finally
        {
            Environment.SetEnvironmentVariable("Game__WordsPerGame", null);
        }
    }
}
// #endregion precedence
