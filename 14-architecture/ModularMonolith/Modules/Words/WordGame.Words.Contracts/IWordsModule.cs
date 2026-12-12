namespace WordGame.Words.Contracts;

// #region facade
// The facade of the Words module: everything other modules can ask of it.
// How words are stored, cached or validated stays hidden behind it.
public interface IWordsModule
{
    Task<IReadOnlyList<WordDto>> GetRandomWordsAsync(int count, CancellationToken cancellation = default);
}

// Data crossing a module boundary is a plain copy, never an entity of the module
public record WordDto(string English, string German);
// #endregion facade
