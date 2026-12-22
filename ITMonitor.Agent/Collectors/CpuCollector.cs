using System.Management;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class CpuCollector
{
    public CpuInfo Collect()
    {
        using var searcher = new ManagementObjectSearcher(
            "SELECT Manufacturer, Name, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed FROM Win32_Processor"
        );

        using var results = searcher.Get();

        var cpu = results.Cast<ManagementObject>().First();

        var information = new CpuInfo
        {
            Manufacturer = cpu["Manufacturer"]?.ToString() ?? "Desconhecido",

            Model = cpu["Name"]?.ToString() ?? "Desconhecido",

            PhysicalCores = Convert.ToInt32(cpu["NumberOfCores"]),

            LogicalProcessors = Convert.ToInt32(cpu["NumberOfLogicalProcessors"]),

            MaxClockSpeedMHz = Convert.ToInt32(cpu["MaxClockSpeed"])
        };

        return information;
    }
}