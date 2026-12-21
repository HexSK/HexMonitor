namespace HexMonitor.Shared;

public class SystemMetrics
{
    public int Id { get; set; }
    public string Timestamp { get; set; } = "";
    public string Hostname { get; set; } = "";
    public string OS { get; set; } = "";
    public int CpuCores { get; set; }
    public long TotalMemory { get; set; }
    public long AvailableMemory { get; set; }
    public long[] TotalDisks { get; set; } = [];
    public long[] UsedDisks { get; set; } = [];
    public long IdleCpu { get; set; }
    public long TotalCpu { get; set; }
    public double? CpuUsage { get; set; }
}