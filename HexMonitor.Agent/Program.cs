using HexMonitor.Agent;

SystemMetrics metrics = new SystemMetrics();
metrics.Hostname = Environment.MachineName;
metrics.CpuCores = Environment.ProcessorCount;
metrics.OS = Environment.OSVersion.ToString(); //need tostring cuz osversion is osversion type for some reason

Console.WriteLine("Hostname: " + metrics.Hostname + "\nCPU: " + metrics.CpuCores + " cores\nOS: " + metrics.OS);