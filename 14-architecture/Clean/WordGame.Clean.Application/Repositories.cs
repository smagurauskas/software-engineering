using WordGame.Clean.Domain;

namespace WordGame.Clean.Application;

// #region repositories
// Repositories: what the use cases need from storage, in the words of the domain.
// Declared here, implemented in the infrastructure layer - so this layer does not
// know whether the data is in SQLite, PostgreSQL or a file.
public interface IWordRepository
{
    Task<IReadOnlyList<Word>> GetAllAsync(CancellationToken cancellation = default);
}

public interface IGameRepository
{
    Task<Game?> FindAsync(int id, CancellationToken cancellation = default);
    Task AddAsync(Game game, CancellationToken cancellation = default);
    Task SaveAsync(Game game, CancellationToken cancellation = default);
}
// #endregion repositories
