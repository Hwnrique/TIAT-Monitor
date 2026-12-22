// Este arquivo representa as informações básicas de identificação do computador

namespace ITMonitor.Agent.Models;

public class SystemInfo
{
    public string Hostname { get; set; } = string.Empty;

    public string OperatingSystem { get; set; } = string.Empty;

    public string Architecture { get; set; } = string.Empty;

    public bool Is64Bit { get; set; }

    public int LogicalProcessors { get; set; }
}