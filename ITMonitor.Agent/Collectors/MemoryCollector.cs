using System.Management;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class MemoryCollector
{
    public MemoryInfo Collect()
    {
        using var searcher = new ManagementObjectSearcher(
            "SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem"
        );

        using var results = searcher.Get();

        var operatingSystem = results.Cast<ManagementObject>().First();

        // Os valores retornados pelo WMI estão em KB.
        double totalMemoryKB = Convert.ToDouble(
            operatingSystem["TotalVisibleMemorySize"]
        );

        double availableMemoryKB = Convert.ToDouble(
            operatingSystem["FreePhysicalMemory"]
        );

        // Convertendo KB para GB.
        double totalMemoryGB = totalMemoryKB / 1024 / 1024;

        double availableMemoryGB = availableMemoryKB / 1024 / 1024;

        // Calculando a memória utilizada.
        double usedMemoryGB = totalMemoryGB - availableMemoryGB;

        // Calculando o percentual de utilização.
        double usagePercentage = (usedMemoryGB / totalMemoryGB) * 100;

        return new MemoryInfo
        {
            TotalMemoryGB = Math.Round(totalMemoryGB, 2),

            AvailableMemoryGB = Math.Round(availableMemoryGB, 2),

            UsedMemoryGB = Math.Round(usedMemoryGB, 2),

            UsagePercentage = Math.Round(usagePercentage, 2)
        };
    }
}