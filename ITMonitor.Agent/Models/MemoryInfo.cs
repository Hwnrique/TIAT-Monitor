namespace ITMonitor.Agent.Models;

public class MemoryInfo
{
    public double TotalMemoryGB { get; set; }

    public double AvailableMemoryGB { get; set; }

    public double UsedMemoryGB { get; set; }

    public double UsagePercentage { get; set; }
}