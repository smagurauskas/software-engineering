using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using WordGame.Clean.Application;
using WordGame.Clean.Domain;
using WordGame.Clean.Infrastructure;

namespace WordGame.Clean.Tests;

// Starts the real application in memory, with its own SQLite database file
public class TestApp : WebApplicationFactory<Program>
{
    private readonly string database = Path.Combine(Path.GetTempPath(), $"wordgame-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:WordGame", $"Data Source={database}");

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        SqliteConnection.ClearAllPools();
        File.Delete(database);
    }
}

public class GameApiTests : IAsyncDisposable
{
    private readonly TestApp app = new();
    private static CancellationToken Cancellation => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => app.DisposeAsync();

    [Fact]
    public async Task Start_ReturnsDifferentWords()
    {
        var game = await StartGame(app.CreateClient());

        Assert.Equal(Application.StartGame.WordsPerGame, game.Words.Distinct().Count());
    }

    [Fact]
    public async Task Answer_CorrectThenWrong_CountsOnlyTheCorrectOne()
    {
        var client = app.CreateClient();
        var game = await StartGame(client);
        var (first, second) = (game.Words[0], game.Words[1]);

        var correct = await Answer(client, game.GameId, first, WordGameContext.StarterWords[first]);
        var wrong = await Answer(client, game.GameId, second, "falsch");

        Assert.Equal(new AnswerResult(true, Game.ExperiencePerWord), correct);
        Assert.Equal(new AnswerResult(false, Game.ExperiencePerWord), wrong);
    }

    [Fact]
    public async Task Answer_SameWordTwice_IsRejected()
    {
        var client = app.CreateClient();
        var game = await StartGame(client);
        var word = game.Words[0];
        await Answer(client, game.GameId, word, WordGameContext.StarterWords[word]);

        var response = await client.PostAsJsonAsync(
            $"/api/games/{game.GameId}/answers", new AnswerRequest(word, "anything"), Cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<NewGame> StartGame(HttpClient client)
    {
        var response = await client.PostAsync("/api/games", null, Cancellation);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<NewGame>(Cancellation))!;
    }

    private static async Task<AnswerResult> Answer(HttpClient client, int gameId, string word, string translation)
    {
        var response = await client.PostAsJsonAsync(
            $"/api/games/{gameId}/answers", new AnswerRequest(word, translation), Cancellation);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AnswerResult>(Cancellation))!;
    }
}
