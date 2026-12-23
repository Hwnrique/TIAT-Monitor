using ITMonitor.Agent.Collectors;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Services;

public class MachineCollectorService
{
    private readonly SystemCollector _systemCollector;
    private readonly CpuCollector _cpuCollector;
    private readonly CpuUsageCollector _cpuUsageCollector;
    private readonly MemoryCollector _memoryCollector;
    private readonly MemoryUsageCollector _memoryUsageCollector;
    private readonly StorageCollector _storageCollector;
    private readonly DiskUsageCollector _diskUsageCollector;
    private readonly NetworkCollector _networkCollector;
    private readonly ConnectivityCollector _connectivityCollector;
    private readonly MachineIdentityService _identityService;

    private List<CollectionError> _errors = new();

    public MachineCollectorService()
    {
        _systemCollector = new SystemCollector();
        _cpuCollector = new CpuCollector();
        _cpuUsageCollector = new CpuUsageCollector();
        _memoryCollector = new MemoryCollector();
        _memoryUsageCollector = new MemoryUsageCollector();
        _storageCollector = new StorageCollector();
        _networkCollector = new NetworkCollector();
        _connectivityCollector = new ConnectivityCollector("https://www.google.com");
        _identityService = new MachineIdentityService();
        _diskUsageCollector = new DiskUsageCollector();
    }

    public MachineMetrics CollectAll()
    {
        // Limpa os erros da execução anterior.
        _errors = new List<CollectionError>();

        var metrics = new MachineMetrics
        {
            MachineId = _identityService.GetOrCreateMachineId(),

            CollectedAt = DateTime.UtcNow,

            System = TryCollect(
                "SystemCollector",
                _systemCollector.Collect,
                new SystemInfo()
            ),

            Cpu = TryCollect(
                "CpuCollector",
                _cpuCollector.Collect,
                new CpuInfo()
            ),

            CpuUsage = TryCollect(
                "CPU Usage",
                _cpuUsageCollector.Collect,
                new CpuUsageInfo()
            ),

            Memory = TryCollect(
                "MemoryCollector",
                _memoryCollector.Collect,
                new MemoryInfo()
            ),

            MemoryUsage = TryCollect(
                "Memory Usage",
                _memoryUsageCollector.Collect,
                new MemoryUsageInfo()
            ),

            Storage = TryCollect(
                "StorageCollector",
                _storageCollector.Collect,
                new List<StorageInfo>()
            ),

            Network = TryCollect(
                "NetworkCollector",
                _networkCollector.Collect,
                new List<NetworkInfo>()
            ),
            Connectivity = TryCollect(
                "ConnectivityCollector",
                _connectivityCollector.Collect,
                new ConnectivityInfo()
            ),
            DiskUsage = TryCollect(
                "Disk Usage",
                _diskUsageCollector.Collect,
                new DiskUsageInfo()
            ),

            CollectionErrors = _errors
        };

        return metrics;
    }

    private T TryCollect<T>(
        string collectorName,
        Func<T> collect,
        T fallback
    )
    {
        try
        {
            Console.WriteLine($"Coletando: {collectorName}");

            var result = collect();

            Console.WriteLine($"Concluído: {collectorName}");

            return result;
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Falha em: {collectorName}");
            Console.WriteLine(exception.Message);

            _errors.Add(new CollectionError
            {
                Collector = collectorName,
                Message = exception.Message,
                OccurredAt = DateTime.UtcNow
            });

            return fallback;
        }
    }
}