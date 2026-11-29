namespace WordGame.Data.Demos;

public class ContextLifetimeDemo(DatabaseFixture database)
{
    // #region stale
    [Fact]
    public void LongLivedContext_ReturnsStaleData()
    {
        var email = database.AddUser();
        var log = new SqlLog();
        using var longLived = database.CreateContext(log);

        var user = longLived.Users.Single(u => u.Email == email);

        using (var otherRequest = database.CreateContext())
        {
            otherRequest.Users.Single(u => u.Email == email).Experience = 100;
            otherRequest.SaveChanges();
        }

        var userAgain = longLived.Users.Single(u => u.Email == email);

        Assert.Equal(2, log.Count);              // The query did run and returned 100...
        Assert.Equal(0, userAgain.Experience);   // ...but the already tracked object was returned unchanged
        Assert.Equal(100, database.ExperienceOf(email));
    }
    // #endregion stale

    // #region shared
    // What happens when a context is registered as a singleton and two requests use it at once
    [Fact]
    public async Task SharedContext_CannotRunTwoQueriesAtOnce()
    {
        using var shared = database.CreateContext();
        var cancellation = TestContext.Current.CancellationToken;

        // The first request's query is slow (pg_sleep), so it is still running when the second one starts
        var firstRequest = shared.Database.ExecuteSqlRawAsync("SELECT pg_sleep(1)", cancellation);
        var error = await Assert.ThrowsAnyAsync<Exception>(() => shared.Users.ToListAsync(cancellation));
        await firstRequest;

        Report.WriteLine(error.Message);
    }
    // #endregion shared
}
