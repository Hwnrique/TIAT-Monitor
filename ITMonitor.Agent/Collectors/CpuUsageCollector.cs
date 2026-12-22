using System.Diagnostics;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class CpuUsageCollector
{
    public CpuUsageInfo Collect()
    {
        using var cpuCounter = new PerformanceCounter(
            "Processor",
            "% Processor Time",
            "_Total"
        );

        // Iniciando o contador
        cpuCounter.NextValue();
        // Intervalo
        Thread.Sleep(1000);
        // Obtém o resultado
        float usage = cpuCounter.NextValue();

        return new CpuUsageInfo
        {
          UsagePercentage = Math.Round(usage, 2)  
        };
    }
}