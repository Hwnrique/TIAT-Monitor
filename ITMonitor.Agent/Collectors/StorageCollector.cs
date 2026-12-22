using System.IO;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class StorageCollector
{
    public List<StorageInfo> Collect()
    {
        var storageList = new List<StorageInfo>();

        var drives = DriveInfo.GetDrives();

        foreach (var drive in drives)
        {
            // Ignora unidades que não estão prontas.
            if (!drive.IsReady)
            {
                continue;
            }

            // Considera apenas discos locais.
            if (drive.DriveType != DriveType.Fixed)
            {
                continue;
            }

            double totalSizeGB = drive.TotalSize / 1024d / 1024d / 1024d;

            double freeSpaceGB = drive.AvailableFreeSpace / 1024d / 1024d / 1024d;

            double usedSpaceGB = totalSizeGB - freeSpaceGB;

            double usagePercentage = (usedSpaceGB / totalSizeGB) * 100;

            var storage = new StorageInfo
            {
                DriveName = drive.Name,

                VolumeLabel = string.IsNullOrWhiteSpace(drive.VolumeLabel)
                ? "Sem identificação"
                : drive.VolumeLabel,

                TotalSizeGB = Math.Round(totalSizeGB, 2),

                FreeSpaceGB = Math.Round(freeSpaceGB, 2),

                UsedSpaceGB = Math.Round(usedSpaceGB, 2),

                UsagePercentage = Math.Round(usagePercentage, 2)
            };

            storageList.Add(storage);
        }

        return storageList;
    }
}