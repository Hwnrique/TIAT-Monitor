namespace ITMonitor.Agent.Models;

public class StorageInfo
{
    public string DriveName { get; set; } = string.Empty;

    public string VolumeLabel { get; set; } = string.Empty;

    public double TotalSizeGB { get; set; }

    public double FreeSpaceGB { get; set; }

    public double UsedSpaceGB { get; set; }

    public double UsagePercentage { get; set; }
}