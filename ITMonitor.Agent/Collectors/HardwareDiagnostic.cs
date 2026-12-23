using System.Management;

namespace ITMonitor.Agent.Collectors;

public class HardwareDiagnostic
{
    public void Collect()
    {
        string[] queries =
        {
            "SELECT * FROM MSAcpi_ThermalZoneTemperature",
            "SELECT * FROM Win32_TemperatureProbe",
            "SELECT * FROM Win32_Fan"
        };

        foreach (string query in queries)
        {
            Console.WriteLine($"\nConsultando: {query}");

            try
            {
                using var searcher = new ManagementObjectSearcher(
                    @"root\WMI",
                    query
                );

                using var results = searcher.Get();

                if (results.Count == 0)
                {
                    Console.WriteLine("Nenhum sensor encontrado.");
                    continue;
                }

                foreach (ManagementObject item in results)
                {
                    foreach (PropertyData property in item.Properties)
                    {
                        Console.WriteLine(
                            $"{property.Name}: {property.Value}"
                        );
                    }
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(
                    $"Não foi possível consultar: {exception.Message}"
                );
            }
        }
    }
}