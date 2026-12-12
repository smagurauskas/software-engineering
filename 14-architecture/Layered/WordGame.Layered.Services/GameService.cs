using Microsoft.EntityFrameworkCore;
using WordGame.Layered.Data;

namespace WordGame.Layered.Services;

public record NewGameDto(int GameId, List<string> Words);

public record AnswerResultDto(bool Correct, int Experience);

// #region service
// A service: one class per business area, one method per use case.
// The business rules and the data access are written side by side.
public class GameService(WordGameContext db)
{
    // null: there is no such game, or no such unanswered word in it
    public async Task<AnswerResultDto?> AnswerAsync(int gameId, string english, string translation)
    {
        var game = await db.Games.Include(g => g.Words).SingleOrDefaultAsync(g => g.Id == gameId);
        var word = game?.Words.SingleOrDefault(w => w.English == english && !w.Answered);
        if (game is null || word is null)
        {
            return null;
        }

        word.Answered = true;
        var correct = string.Equals(word.German, translation.Trim(), StringComparison.OrdinalIgnoreCase);
        if (correct)
        {
            game.Experience += ExperiencePerWord;
        }

        await db.SaveChangesAsync();
        return new AnswerResultDto(correct, game.Experience);
    }
    // #endregion service

    public const int WordsPerGame = 5;
    public const int ExperiencePerWord = 10;

    public async Task<NewGameDto> StartAsync()
    {
        var words = await db.Words
            .OrderBy(_ => EF.Functions.Random())
            .Take(WordsPerGame)
            .ToListAsync();

        var game = new Game
        {
            Words = words.Select(w => new GameWord { English = w.English, German = w.German }).ToList(),
        };
        db.Games.Add(game);
        await db.SaveChangesAsync();

        return new NewGameDto(game.Id, words.Select(w => w.English).ToList());
    }
}
