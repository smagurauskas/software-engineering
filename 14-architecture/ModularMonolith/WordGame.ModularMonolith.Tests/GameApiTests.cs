using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace WordGame.ModularMonolith.Tests;

// Starts the whole application in memory; each module gets its own SQLite database file
public class TestApp : WebApplicationFactory<Program>
{
    private readonly string words = Path.Combine(Path.GetTempPath(), $"words-{Guid.NewGuid()}.db");
    private readonly string games = Path.Combine(Path.GetTempPath(), $"games-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
        .UseSetting("ConnectionStrings:Words", $"Data Source={words}")
        .UseSetting("ConnectionStrings:Games", $"Data Source={games}");

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        SqliteConnection.ClearAllPools();
        File.Delete(words);
        File.Delete(games);
    }
}

// The module types are internal, so the tests have their own copies of the JSON shapes:
// they test the HTTP API as its clients see it
public class GameApiTests : IAsyncDisposable
{
    private record Word(string English, string German);
    private record NewGame(int GameId, List<string> Words);
    private record AnswerResult(bool Correct, int Experience);

    private const int ExperiencePerWord = 10;

    private readonly TestApp app = new();
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => app.DisposeAsync();

    [Fact]
    public async Task Start_ReturnsDifferentWordsOfTheWordsModule()
    {
        var client = app.CreateClient();
        var all = await Words(client);

        var game = await StartGame(client);

        Assert.Equal(5, game.Words.Distinct().Count());
        Assert.All(game.Words, word => Assert.Contains(word, all.Keys));
    }

    [Fact]
    public async Task Answer_CorrectThenWrong_CountsOnlyTheCorrectOne()
    {
        var client = app.CreateClient();
        var translations = await Words(client);
        var game = await StartGame(client);

        var correct = await Answer(client, game.GameId, game.Words[0], translations[game.Words[0]]);
        var wrong = await Answer(client, game.GameId, game.Words[1], "falsch");

        Assert.Equal(new AnswerResult(true, ExperiencePerWord), correct);
        Assert.Equal(new AnswerResult(false, ExperiencePerWord), wrong);
    }

    [Fact]
    public async Task Answer_SameWordTwice_IsRejected()
    {
        var client = app.CreateClient();
        var game = await StartGame(client);
        await Answer(client, game.GameId, game.Words[0], "falsch");

        var response = await client.PostAsJsonAsync(
            $"/api/games/{game.GameId}/answers", new { Word = game.Words[0], Translation = "x" }, Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<Dictionary<string, string>> Words(HttpClient client) =>
        (await client.GetFromJsonAsync<List<Word>>("/api/words", Cancellation))!
            .ToDictionary(w => w.English, w => w.German);

    private static async Task<NewGame> StartGame(HttpClient client)
    {
        var response = await client.PostAsync("/api/games", null, Cancellation);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<NewGame>(Cancellation))!;
    }

    private static async Task<AnswerResult> Answer(HttpClient client, int gameId, string word, string translation)
    {
        var response = await client.PostAsJsonAsync(
            $"/api/games/{gameId}/answers", new { Word = word, Translation = translation }, Cancellation);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AnswerResult>(Cancellation))!;
    }
}
