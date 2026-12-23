using HexMonitor.Shared;
using System.Net.Http.Json;

MetricsCollector collector = new MetricsCollector();

EnvReader.Load(".env");

var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("X-API-Key", Environment.GetEnvironmentVariable("API_KEY"));

while (true)
{
    SystemMetrics metrics = collector.Collect();
    var response = await httpClient.PostAsJsonAsync(
        "http://localhost:5075/metrics", metrics
    );
    Console.WriteLine(response.StatusCode);
    await Task.Delay(5000);
}