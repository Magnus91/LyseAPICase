using CaseFunction.Contracts;
using CaseFunction.Implementation;
using CaseFunction.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddTransient<IHandleMessage, HandleMessage>();
builder.Services.AddControllers();
builder.WebHost.UseUrls("http://localhost:5000");
builder.Logging.AddConsole();

builder.Logging.SetMinimumLevel(LogLevel.Warning);

var app = builder.Build();

app.UseRouting();
app.MapControllers();
app.Lifetime.ApplicationStarted.Register(() =>
{
    foreach (var url in app.Urls)
    {
        Console.WriteLine($"Listening on: {url}");
    }
});


app.Run();