using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WordGame.Games.Application;
using WordGame.Games.Domain;
using WordGame.Games.Infrastructure;

namespace WordGame.Games;

// The only public class of the module: lets the host start it
public static class GamesModuleRegistration
{
    public static IServiceCollection AddGamesModule(this IServiceCollection services)
    {
        services.AddDbContext<GamesContext>((provider, options) => options
            .UseSqlite(provider.GetRequiredService<IConfiguration>().GetConnectionString("Games")));
        services.AddHostedService<CreateGamesDatabase>();

        services.AddScoped<IGameRepository, EfGameRepository>();
        services.AddScoped<StartGame>();
        services.AddScoped<AnswerWord>();
        return services;
    }

    public static IEndpointRouteBuilder MapGamesModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/games", (StartGame startGame) => startGame.ExecuteAsync());

        endpoints.MapPost("/api/games/{id:int}/answers", async (int id, AnswerRequest request, AnswerWord answerWord) =>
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
        return endpoints;
    }
}

internal record AnswerRequest(string Word, string Translation);

// A sample: the database is created on startup, without migrations
internal class CreateGamesDatabase(IServiceProvider services) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<GamesContext>().Database.EnsureCreated();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
