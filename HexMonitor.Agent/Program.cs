using HexMonitor.Agent;
using System.Text.Json;

MetricsCollector collector = new MetricsCollector();

var options = new JsonSerializerOptions(JsonSerializerDefaults.General)
{
    WriteIndented = true
};

while (true)
{
    SystemMetrics metrics = collector.Collect();
    string json = JsonSerializer.Serialize(metrics, options);
    Console.WriteLine(json);
    await Task.Delay(5000);
}