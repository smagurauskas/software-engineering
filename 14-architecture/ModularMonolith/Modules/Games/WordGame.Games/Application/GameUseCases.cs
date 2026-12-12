using WordGame.Games.Domain;
using WordGame.Words.Contracts;

namespace WordGame.Games.Application;

internal interface IGameRepository
{
    Task<Game?> FindAsync(int id, CancellationToken cancellation = default);
    Task AddAsync(Game game, CancellationToken cancellation = default);
    Task SaveAsync(Game game, CancellationToken cancellation = default);
}

internal record NewGame(int GameId, List<string> Words);

internal record AnswerResult(bool Correct, int Experience);

// #region start-game
// Words come from the other module, through its facade - the Games module
// does not know that the Words module has a database at all
internal class StartGame(IWordsModule wordsModule, IGameRepository games)
{
    public const int WordsPerGame = 5;

    public async Task<NewGame> ExecuteAsync(CancellationToken cancellation = default)
    {
        var words = await wordsModule.GetRandomWordsAsync(WordsPerGame, cancellation);

        var game = Game.Start(words.Select(w => new GameWord(w.English, w.German)));
        await games.AddAsync(game, cancellation);

        return new NewGame(game.Id, game.Words.Select(w => w.English).ToList());
    }
}
// #endregion start-game

internal class AnswerWord(IGameRepository games)
{
    // null: there is no such game
    public async Task<AnswerResult?> ExecuteAsync(
        int gameId, string english, string translation, CancellationToken cancellation = default)
    {
        var game = await games.FindAsync(gameId, cancellation);
        if (game is null)
        {
            return null;
        }

        var correct = game.Answer(english, translation);
        await games.SaveAsync(game, cancellation);

        return new AnswerResult(correct, game.Experience);
    }
}
