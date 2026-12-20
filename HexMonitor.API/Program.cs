using System.Collections.Concurrent;
using System.Text.Json;
using HexMonitor.Shared;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var servers = new ConcurrentDictionary<string, SystemMetrics>();


app.MapGet("/", () => "HexMonitor.API");

app.MapPost("/metrics", (SystemMetrics metrics) =>
{
    servers[metrics.Hostname] = metrics;
    Console.WriteLine("Received: " + JsonSerializer.Serialize(metrics));
    return Results.Ok();
});

app.MapGet("/metrics", () =>
{
    return servers;
});

app.Run();