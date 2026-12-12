using WordGame.Clean.Domain;

namespace WordGame.Clean.Application;

public record NewGame(int GameId, List<string> Words);

public record AnswerResult(bool Correct, int Experience);

// #region start-game
// A use case: loads what it needs, lets the domain decide, stores the result
public class StartGame(IWordRepository words, IGameRepository games)
{
    public const int WordsPerGame = 5;

    public async Task<NewGame> ExecuteAsync(CancellationToken cancellation = default)
    {
        var all = await words.GetAllAsync(cancellation);
        var picked = all.OrderBy(_ => Random.Shared.Next()).Take(WordsPerGame);

        var game = Game.Start(picked);
        await games.AddAsync(game, cancellation);

        return new NewGame(game.Id, game.Words.Select(w => w.English).ToList());
    }
}
// #endregion start-game

public class AnswerWord(IGameRepository games)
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
