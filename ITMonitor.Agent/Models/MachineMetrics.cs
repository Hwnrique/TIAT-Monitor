using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Models;

public class MachineMetrics
{
    public string MachineId { get; set; } = string.Empty;

    public DateTime CollectedAt { get; set; }

    public SystemInfo System { get; set; } = new();

    public CpuInfo Cpu { get; set; } = new();

    public CpuUsageInfo CpuUsage { get; set; } = new();

    public MemoryInfo Memory { get; set; } = new();

    public MemoryUsageInfo MemoryUsage { get; set; } = new();

    public List<StorageInfo> Storage { get; set; } = new();
    
    public DiskUsageInfo DiskUsage { get; set; } = new();

    public List<NetworkInfo> Network { get; set; } = new();

    public ConnectivityInfo Connectivity { get; set; } = new();

    public List<CollectionError> CollectionErrors { get; set; } = new();
}