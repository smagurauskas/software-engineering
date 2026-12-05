using System.ComponentModel.DataAnnotations;

namespace WordGame.Api;

// #region options
// Typed configuration: the "Game" section of the configuration is bound to this class.
// The attributes are checked when the application starts (see Program.cs).
public class GameOptions
{
    public const string Section = "Game";

    [Range(1, 20)]
    public int WordsPerGame { get; set; } = 5;

    [Range(1, 100)]
    public int ExperiencePerWord { get; set; } = 10;
}

public class DatabaseOptions
{
    public const string Section = "Database";

    // No default: a secret, which differs in every environment and is never committed
    [Required]
    public string ConnectionString { get; set; } = "";

    // Convenient for one instance; with several instances a separate migration step is safer
    public bool MigrateOnStartup { get; set; } = true;
}
// #endregion options
