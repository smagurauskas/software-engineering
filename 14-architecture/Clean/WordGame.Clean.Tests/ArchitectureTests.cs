using NetArchTest.Rules;
using WordGame.Clean.Application;
using WordGame.Clean.Domain;

namespace WordGame.Clean.Tests;

// The project references already stop most wrong dependencies at compile time.
// These tests also catch what project references cannot: e.g. a package
// (EF Core, ASP.NET) added to the domain or application project.
public class ArchitectureTests
{
    // #region arch-test
    [Theory]
    [InlineData("WordGame.Clean.Application")]
    [InlineData("WordGame.Clean.Infrastructure")]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.AspNetCore")]
    public void Domain_DependsOnNothingOutside(string forbidden)
    {
        var result = Types.InAssembly(typeof(Game).Assembly)
            .ShouldNot().HaveDependencyOn(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
    // #endregion arch-test

    [Theory]
    [InlineData("WordGame.Clean.Infrastructure")]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.AspNetCore")]
    public void Application_DoesNotDependOnDetails(string forbidden)
    {
        var result = Types.InAssembly(typeof(StartGame).Assembly)
            .ShouldNot().HaveDependencyOn(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}
