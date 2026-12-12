using WordGame.Games;
using WordGame.Words;

var builder = WebApplication.CreateBuilder(args);

// #region host
// One application, one process, one deployment - made of modules.
// The host only starts them; what they do is their own business.
builder.Services.AddWordsModule();
builder.Services.AddGamesModule();

var app = builder.Build();

app.MapWordsModule();
app.MapGamesModule();
// #endregion host

app.Run();

// Lets the tests start the application with WebApplicationFactory<Program>
public partial class Program;
