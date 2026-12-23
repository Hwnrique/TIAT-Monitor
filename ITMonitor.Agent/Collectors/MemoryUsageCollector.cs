using System.Management;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class MemoryUsageCollector
{
    public MemoryUsageInfo Collect()
    {
        using var searcher = new ManagementObjectSearcher(
            "SELECT CommittedBytes, CommitLimit, PagesPerSec " +
            "FROM Win32_PerfFormattedData_PerfOS_Memory"
        );

        using var results = searcher.Get();

        var memory = results.Cast<ManagementObject>().FirstOrDefault();

        if (memory == null)
        {
            throw new InvalidOperationException("Não foi possível coletar informações de memória.");
        }

        double committedBytes = Convert.ToDouble(memory["CommittedBytes"]);

        double commitLimitBytes = Convert.ToDouble(memory["CommitLimit"]);

        double pagesPerSecond = Convert.ToDouble(memory["PagesPerSec"]);

        double committedGB = committedBytes / 1024 / 1024 / 1024;

        double commitLimitGB = commitLimitBytes / 1024 / 1024 / 1024;

        double usagePercentage = commitLimitBytes > 0 ? (committedBytes / commitLimitBytes) * 100 : 0;

        return new MemoryUsageInfo
        {
            CommittedMemoryGB = Math.Round(committedGB, 2),
            CommitLimitGB = Math.Round(commitLimitGB, 2),
            CommitUsagePercentage = Math.Round(usagePercentage, 2),
            PagesPerSecond = Math.Round(pagesPerSecond, 2)
        };
    }
}