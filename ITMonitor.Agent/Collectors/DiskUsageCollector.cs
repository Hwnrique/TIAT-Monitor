using System.Diagnostics;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class DiskUsageCollector
{
    public DiskUsageInfo Collect()
    {
        using var readCounter = new PerformanceCounter(
            "PhysicalDisk",
            "Disk Read Bytes/sec",
            "__Total"
        );

        using var writeCounter = new PerformanceCounter(
            "PhysicalDisk",
            "Disk Write Bytes/sec",
            "__Total"
        );

        using var activeTimeCounter = new PerformanceCounter(
            "PhysicalDisk",
            "% Disk Time",
            "__Total"
        );

        readCounter.NextValue();
        writeCounter.NextValue();
        activeTimeCounter.NextValue();

        Thread.Sleep(1000);

        float readBytes = readCounter.NextValue();
        float writeBytes = writeCounter.NextValue();
        float activeTime = activeTimeCounter.NextValue();

        return new DiskUsageInfo
        {
            ReadBytesPerSecond = Math.Round(readBytes, 2),
            WriteBytesPerSecond = Math.Round(writeBytes, 2),
            ActiveTimePercentage = Math.Round(Math.Clamp(activeTime, 0, 100), 2)
        };
    }

};