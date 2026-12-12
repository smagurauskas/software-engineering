using Microsoft.Extensions.Caching.Memory;
using WordGame.Clean.Application;
using WordGame.Clean.Domain;
using WordGame.Clean.Infrastructure;

namespace WordGame.Clean.Tests;

public class CachedWordRepositoryTests
{
    // A hand-written fake: counts how often it is asked
    private class CountingWordRepository : IWordRepository
    {
        public int Calls { get; private set; }

        public Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellation = default)
        {
            Calls++;
            return Task.FromResult<IReadOnlyList<Word>>([new Word("hello", "hallo")]);
        }
    }

    [Fact]
    public async Task GetAll_Twice_AsksTheWrappedRepositoryOnce()
    {
        var inner = new CountingWordRepository();
        var cached = new CachedWordRepository(inner, new MemoryCache(new MemoryCacheOptions()));

        var first = await cached.GetAllAsync(TestContext.Current.CancellationToken);
        var second = await cached.GetAllAsync(TestContext.Current.CancellationToken);

        Assert.Equal(1, inner.Calls);
        Assert.Same(first, second);
    }
}
