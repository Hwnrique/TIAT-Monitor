using System.Runtime.InteropServices;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class SystemCollector
{
    public SystemInfo Collect()
    {
        var information = new SystemInfo
        {
            Hostname = Environment.MachineName,
            // obtém o nome do computador

            OperatingSystem = RuntimeInformation.OSDescription,
            // obtém a descrição do sistema operacional

            Architecture = RuntimeInformation.OSArchitecture.ToString(),
            // arquitetura do sistema op

            Is64Bit = Environment.Is64BitOperatingSystem,
            // verifica se é de 64bits

            LogicalProcessors = Environment.ProcessorCount
            // quantidade de processadores lógicos
        };
        return information;
    }
}