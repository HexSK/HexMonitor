using System.Collections.Concurrent;
using System.Text.Json;
using HexMonitor.Shared;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MonitorDbContext>(options => options.UseSqlite("Data Source=hexmonitor.db"));

var app = builder.Build();


var options = new JsonSerializerOptions(JsonSerializerDefaults.General)
{
    WriteIndented = true
};

EnvReader.Load(".env");

var expectedKey = Environment.GetEnvironmentVariable("API_KEY");

if (string.IsNullOrWhiteSpace(expectedKey))
    throw new InvalidOperationException("API_KEY missing");

app.Use(async (context, next) =>
{
    if (context.Request.Headers.TryGetValue("X-API-Key", out var apiKey)
        && apiKey == expectedKey)
    {
        await next(context);
        return;
    }

    context.Response.StatusCode = 401;
    await context.Response.WriteAsync("Unauthorized");
});


app.MapGet("/", () => "HexMonitor.API");

app.MapPost("/metrics", async (SystemMetrics metrics, MonitorDbContext db) =>
{
    db.Metrics.Add(metrics);
    await db.SaveChangesAsync();
    Console.WriteLine("Received: " + JsonSerializer.Serialize(metrics, options));

    return Results.Ok();
});


app.MapGet("/metrics", (MonitorDbContext db) =>
{
    return db.Metrics.ToListAsync();
});

app.MapGet("/metrics/{hostname}", (string hostname, MonitorDbContext db) =>
{
   return db.Metrics
            .Where(m => m.Hostname == hostname)
            .OrderDescending(); 
});

app.MapGet("/metrics/{hostname}/latest", (string hostname, MonitorDbContext db) =>
{
   return db.Metrics
            .Where(m => m.Hostname == hostname)
            .OrderDescending()
            .FirstOrDefaultAsync(); 
});

app.Run();