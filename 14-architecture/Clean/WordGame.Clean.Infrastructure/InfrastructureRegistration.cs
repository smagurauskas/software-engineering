using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WordGame.Clean.Application;

namespace WordGame.Clean.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<WordGameContext>((provider, options) => options
            .UseSqlite(provider.GetRequiredService<IConfiguration>().GetConnectionString("WordGame"))
            .UseSeeding((context, _) => WordGameContext.Seed(context)));

        services.AddScoped<IGameRepository, EfGameRepository>();

        // #region decorate
        // Whoever asks for IWordRepository gets: timing -> caching -> EF Core.
        // Decorators are stacked here, in one place; the use cases do not know about them.
        services.AddMemoryCache();
        services.AddScoped<EfWordRepository>();
        services.AddScoped<IWordRepository>(provider =>
            new TimedWordRepository(
                new CachedWordRepository(
                    provider.GetRequiredService<EfWordRepository>(),
                    provider.GetRequiredService<IMemoryCache>()),
                provider.GetRequiredService<ILogger<TimedWordRepository>>()));
        // #endregion decorate

        return services;
    }
}
