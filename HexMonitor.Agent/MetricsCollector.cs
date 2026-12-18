namespace HexMonitor.Agent;

public class MetricsCollector
{

    public  Dictionary<string, long> ParseMemInfo()
    {
        var memory = new Dictionary<string, long>
        {
            ["totalMemory"] = 0,
            ["availableMemory"] = 0,
            ["usedMemory"] = 0
        };
        foreach (string line in File.ReadAllLines("/proc/meminfo"))
        {
            if (line.StartsWith("MemTotal:"))
            {
               memory["totalMemory"] = long.Parse(
                line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]
               );
            }
            if (line.StartsWith("MemAvailable:"))
            {
               memory["availableMemory"] = long.Parse(
                line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]
               );
            }
        }
        memory["usedMemory"] = memory["totalMemory"] - memory["availableMemory"];
        return memory;
    }

    public Dictionary<string, long[]> GetDiskInfo()
    {
        DriveInfo sda = new DriveInfo("/");
        DriveInfo wdblue = new DriveInfo("/mnt/465-wdblue");

        return new Dictionary<string, long[]>
        {
            ["totalDisks"] = [sda.TotalSize, wdblue.TotalSize],
            ["usedDisks"] = [sda.AvailableFreeSpace, wdblue.AvailableFreeSpace]
        };
    }
    public SystemMetrics Collect()
    {
        Dictionary<string, long> memory = ParseMemInfo();
        Dictionary<string, long[]> disks = GetDiskInfo();
        return new SystemMetrics
        {
            Hostname = Environment.MachineName,
            CpuCores = Environment.ProcessorCount,
            OS = Environment.OSVersion.ToString(),
            TotalMemory = memory["totalMemory"],
            AvailableMemory = memory["availableMemory"],
            TotalDisks = disks["totalDisks"],
            UsedDisks = disks["usedDisks"]
        };
    }
}