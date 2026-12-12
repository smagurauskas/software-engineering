using System.Reflection;
using NetArchTest.Rules;
using WordGame.Games;
using WordGame.Words;

namespace WordGame.ModularMonolith.Tests;

public class ArchitectureTests
{
    private static readonly Assembly Words = typeof(WordsModuleRegistration).Assembly;
    private static readonly Assembly Games = typeof(GamesModuleRegistration).Assembly;

    // #region boundaries
    // A module talks to another only through its contracts (the facade)
    [Fact]
    public void Games_UsesWordsOnlyThroughContracts() =>
        Assert.DoesNotContain(Words.GetName().Name, Games.GetReferencedAssemblies().Select(a => a.Name));

    // Everything inside a module is internal: only its registration is public
    [Theory]
    [InlineData(typeof(WordsModuleRegistration))]
    [InlineData(typeof(GamesModuleRegistration))]
    public void Module_ExposesOnlyItsRegistration(Type registration) =>
        Assert.Equal([registration], registration.Assembly.GetExportedTypes());
    // #endregion boundaries

    // #region inside-module
    // Inside one project the compiler allows any dependency, so the layers of
    // the Games module are kept apart by this test
    [Theory]
    [InlineData("WordGame.Games.Application")]
    [InlineData("WordGame.Games.Infrastructure")]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.AspNetCore")]
    public void GamesDomain_DependsOnNothingOutside(string forbidden)
    {
        var result = Types.InAssembly(Games)
            .That().ResideInNamespace("WordGame.Games.Domain")
            .ShouldNot().HaveDependencyOn(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
    // #endregion inside-module

    [Theory]
    [InlineData("WordGame.Games.Infrastructure")]
    [InlineData("Microsoft.EntityFrameworkCore")]
    [InlineData("Microsoft.AspNetCore")]
    public void GamesApplication_DoesNotDependOnDetails(string forbidden)
    {
        var result = Types.InAssembly(Games)
            .That().ResideInNamespace("WordGame.Games.Application")
            .ShouldNot().HaveDependencyOn(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}
