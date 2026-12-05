using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using WordGame.Api;

var builder = WebApplication.CreateBuilder(args);

// #region bind-options
// ValidateOnStart: invalid configuration stops the application when it starts,
// instead of failing the first request that happens to read it
builder.Services.AddOptions<GameOptions>()
    .Bind(builder.Configuration.GetSection(GameOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<DatabaseOptions>()
    .Bind(builder.Configuration.GetSection(DatabaseOptions.Section))
    .ValidateDataAnnotations()
    .ValidateOnStart();
// #endregion bind-options

// #region database
builder.Services.AddDbContext<WordGameContext>((services, options) => options
    .UseNpgsql(services.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString)
    .UseAsyncSeeding((context, _, cancellation) => WordGameContext.SeedAsync(context, cancellation)));
builder.Services.AddHostedService<MigrateOnStartup>();
// #endregion database

// #region health-services
// "ready" checks what the application needs to serve requests: here, the database
builder.Services.AddHealthChecks()
    .AddDbContextCheck<WordGameContext>(tags: ["ready"]);
// #endregion health-services

// #region telemetry
// Logs, metrics and traces, collected with OpenTelemetry. Which service this is and where
// to send the telemetry is configured with the standard OTEL_* environment variables.
var telemetry = builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()   // requests: count, duration, status codes
        .AddMeter("System.Runtime")       // .NET runtime: memory, GC, thread pool
        .AddNpgsqlInstrumentation()       // database connections and commands
        .AddMeter(GameMetrics.MeterName)) // custom metrics of the application
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
            // Health checks are called every few seconds and are not interesting to trace
            options.Filter = context => !context.Request.Path.StartsWithSegments("/health"))
        .AddNpgsql())
    // The formatted message is sent as the log line; its template is kept as an attribute
    .WithLogging(_ => { }, logging => logging.IncludeFormattedMessage = true);

// Without an endpoint (e.g. in tests) the telemetry stays in the process
if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is not null)
{
    telemetry.UseOtlpExporter();
}

builder.Services.AddSingleton<GameMetrics>();
// #endregion telemetry

var app = builder.Build();

// #region health-endpoints
// Live: the process runs and answers. Runs no checks, so a slow database cannot make it fail.
app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
// Ready: the application can do its job, so it may be sent traffic
app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });
// #endregion health-endpoints

app.MapGet("/api/games/new", Games.Start);

// A minimal frontend (wwwroot/index.html) to click around in during the demo
app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();

// Lets the tests start the application with WebApplicationFactory<Program>
public partial class Program;
