using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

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

    public Dictionary<string, long> ReadCpuStats()
    {
        string line = File.ReadAllLines("/proc/stat")[0];

        string[] parts = line.Split(
            ' ', StringSplitOptions.RemoveEmptyEntries
        );

        Dictionary<string, long> cpuStats = new Dictionary<string, long>
        {
            ["idleCpu"] = long.Parse(parts[4]) + long.Parse(parts[5]),
            ["totalCpu"] = 0
        };

        for (int i = 1; i < 9; i++)
        {
            cpuStats["totalCpu"] += long.Parse(parts[i]);
        };
        return cpuStats;
    }

    public SystemMetrics Collect()
    {
        Dictionary<string, long> memory = ParseMemInfo();
        Dictionary<string, long[]> disks = GetDiskInfo();
        Dictionary<string, long> cpuStats = ReadCpuStats();
        return new SystemMetrics
        {
            Hostname = Environment.MachineName,
            CpuCores = Environment.ProcessorCount,
            OS = Environment.OSVersion.ToString(),
            TotalMemory = memory["totalMemory"],
            AvailableMemory = memory["availableMemory"],
            TotalDisks = disks["totalDisks"],
            UsedDisks = disks["usedDisks"],
            IdleCpu = cpuStats["idleCpu"],
            TotalCpu = cpuStats["totalCpu"]
        };
    }
}