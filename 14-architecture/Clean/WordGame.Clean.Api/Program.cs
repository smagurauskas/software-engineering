using WordGame.Clean.Application;
using WordGame.Clean.Domain;
using WordGame.Clean.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// #region composition-root
// The composition root: the one place that knows every layer and connects
// the interfaces of the application layer to their implementations
builder.Services.AddInfrastructure();
builder.Services.AddScoped<StartGame>();
builder.Services.AddScoped<AnswerWord>();
// #endregion composition-root

var app = builder.Build();

// A sample: the database is created on startup, without migrations
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<WordGameContext>().Database.EnsureCreated();
}

// #region endpoints
app.MapPost("/api/games", (StartGame startGame) => startGame.ExecuteAsync());

app.MapPost("/api/games/{id:int}/answers", async (int id, AnswerRequest request, AnswerWord answerWord) =>
{
    try
    {
        return await answerWord.ExecuteAsync(id, request.Word, request.Translation) is { } result
            ? Results.Ok(result)
            : Results.NotFound();
    }
    catch (GameRuleException e)
    {
        return Results.Problem(e.Message, statusCode: StatusCodes.Status400BadRequest);
    }
});
// #endregion endpoints

app.Run();

public record AnswerRequest(string Word, string Translation);

// Lets the tests start the application with WebApplicationFactory<Program>
public partial class Program;
