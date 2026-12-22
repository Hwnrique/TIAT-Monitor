namespace ITMonitor.Agent.Models;

public class CpuInfo
{
    public string Manufacturer {get; set;} = string.Empty;

    public string Model {get; set;} = string.Empty;

    public int PhysicalCores {get; set;}

    public int LogicalProcessors {get; set;}

    public int MaxClockSpeedMHz {get; set;}
}