using Microsoft.EntityFrameworkCore;
using WordGame.Layered.Data;
using WordGame.Layered.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WordGameContext>((services, options) => options
    .UseSqlite(services.GetRequiredService<IConfiguration>().GetConnectionString("WordGame"))
    .UseSeeding((context, _) => WordGameContext.Seed(context)));
builder.Services.AddScoped<GameService>();

var app = builder.Build();

// A sample: the database is created on startup, without migrations
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<WordGameContext>().Database.EnsureCreated();
}

// #region endpoints
// The endpoints only translate between HTTP and the service
app.MapPost("/api/games", (GameService games) => games.StartAsync());

app.MapPost("/api/games/{id:int}/answers", async (int id, AnswerRequest request, GameService games) =>
    await games.AnswerAsync(id, request.Word, request.Translation) is { } result
        ? Results.Ok(result)
        : Results.NotFound());
// #endregion endpoints

app.Run();

public record AnswerRequest(string Word, string Translation);

// Lets the tests start the application with WebApplicationFactory<Program>
public partial class Program;
