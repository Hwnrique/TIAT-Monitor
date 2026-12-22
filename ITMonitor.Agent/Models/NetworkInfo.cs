namespace ITMonitor.Agent.Models;

public class NetworkInfo
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string IPv4Address { get; set; } = string.Empty;

    public string SubnetMask { get; set; } = string.Empty;

    public string Gateway { get; set; } = string.Empty;

    public string MacAddress { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}