using AccessRefreshTokens.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceExtensions();

var app = builder.Build();

app.MapAppExtensions();

await app.RunAsync();
