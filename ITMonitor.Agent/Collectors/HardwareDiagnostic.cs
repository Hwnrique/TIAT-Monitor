using System.Management;

namespace ITMonitor.Agent.Collectors;

public class HardwareDiagnostic
{
    public void Collect()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(
                @"root\WMI",
                "SELECT * FROM MSStorageDriver_FailurePredictStatus"
                );

                using var results = searcher.Get();

                if (results.Count == 0)
            {
                Console.WriteLine(
                    "Nenhum dispositivo disponibilizou informações SMART."
                );

                return;
            }

            foreach (ManagementObject item in results)
            {
                Console.WriteLine("Dispositivo encontrado");

                Console.WriteLine(
                    $"Previsão de falha: {item["PredictFailure"]}"
                );

                Console.WriteLine(
                    $"Status: {item["Reason"]}"
                );
            }
        }
        catch (Exception excepetion)
        {
            Console.WriteLine(
                $"Ocorreu um erro ao coletar informações SMART: {excepetion.Message}"
            );
        }
    }
}