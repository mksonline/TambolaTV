using GamePlatform.Core;
using GamePlatform.Games.Tambola;
using GamePlatform.Server.Tv;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseStaticWebAssets();
builder.Services.AddRazorComponents();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ScreenRegistry>();

// Every game the platform offers. Add new games here and in GamePlatform.Web/Program.cs.
builder.Services.AddSingleton<IGame, TambolaGame>();

var app = builder.Build();
app.MapStaticAssets();
app.MapTv();
app.MapFallbackToFile("index.html");
app.Run();

public partial class Program;
