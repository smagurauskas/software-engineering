using System.Diagnostics.Metrics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.Metrics.Testing;
using WordGame.Api;

namespace WordGame.Api.Tests;

[Collection("Environment")]
public class TelemetryTests
{
    // #region metric-test
    // Metrics are part of the application's behavior: dashboards and alerts depend on their
    // names, so a renamed or no longer recorded metric is a bug, and is tested like one
    [Fact]
    public void GameStarted_RecordsGamesStartedMetric()
    {
        using var app = new App();
        using var games = new MetricCollector<long>(
            app.Services.GetRequiredService<IMeterFactory>(), GameMetrics.MeterName, "wordgame.games.started");
        var metrics = app.Services.GetRequiredService<GameMetrics>();

        metrics.GameStarted();
        metrics.GameStarted();

        Assert.Equal([1, 1], games.GetMeasurementSnapshot().Select(m => m.Value));
    }
    // #endregion metric-test
}
