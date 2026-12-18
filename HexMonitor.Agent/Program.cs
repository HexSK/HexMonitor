using HexMonitor.Agent;

MetricsCollector collector = new MetricsCollector();
SystemMetrics metrics = collector.Collect();

Console.WriteLine("Hostname: " + metrics.Hostname + "\nCPU: " + metrics.CpuCores + " cores\nOS: " + metrics.OS);