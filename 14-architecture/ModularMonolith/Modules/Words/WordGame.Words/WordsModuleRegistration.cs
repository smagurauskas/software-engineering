using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WordGame.Words.Contracts;

namespace WordGame.Words;

// #region registration
// The only public class of the module: lets the host start it
public static class WordsModuleRegistration
{
    public static IServiceCollection AddWordsModule(this IServiceCollection services)
    {
        services.AddDbContext<WordsContext>((provider, options) => options
            .UseSqlite(provider.GetRequiredService<IConfiguration>().GetConnectionString("Words"))
            .UseSeeding((context, _) => WordsContext.Seed(context)));
        services.AddHostedService<CreateWordsDatabase>();

        services.AddScoped<IWordsModule, WordsModule>();
        return services;
    }

    public static IEndpointRouteBuilder MapWordsModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/words", (WordsContext db) =>
            db.Words.Select(w => new WordDto(w.English, w.German)).ToListAsync());
        return endpoints;
    }
}
// #endregion registration

// A sample: the database is created on startup, without migrations
internal class CreateWordsDatabase(IServiceProvider services) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = services.CreateScope();
        // Synchronous: runs the UseSeeding callback (the async version would run UseAsyncSeeding)
        scope.ServiceProvider.GetRequiredService<WordsContext>().Database.EnsureCreated();
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
