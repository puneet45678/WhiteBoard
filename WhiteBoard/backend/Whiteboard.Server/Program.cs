using Whiteboard.Server.Hubs;
using Whiteboard.Server.Services;
var builder = WebApplication.CreateBuilder(args);

// CORS (for future frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDev", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// SignalR
builder.Services.AddSignalR();
builder.Services.AddSingleton<IRoomStateService, InMemoryRoomStateService>();
builder.Services.AddSingleton<IWhiteBoardStateService, InMemoryWhiteBoardStateService>();
builder.Services.AddSingleton<IUserStateService, InMemoryUserStateService>();
builder.Services.AddSingleton<IChatStateService , ChatStateService>();
builder.Services.AddSingleton<IGameStateService , GameStateService>();
var app = builder.Build();

app.UseCors("LocalDev");

app.MapGet("/", () => "Whiteboard backend running");
app.MapHub<DrawHub>("/hubs/draw");

app.Run();
