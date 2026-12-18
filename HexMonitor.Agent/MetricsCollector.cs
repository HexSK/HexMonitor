namespace HexMonitor.Agent;

public class MetricsCollector
{
    public SystemMetrics Collect()
    {
        return new SystemMetrics
        {
            Hostname = Environment.MachineName,
            CpuCores = Environment.ProcessorCount,
            OS = Environment.OSVersion.ToString(),
        };
    }
}