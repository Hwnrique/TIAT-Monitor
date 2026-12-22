namespace ITMonitor.Agent.Models;

public class CollectionError
{
    public string Collector { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime OccurredAt { get; set; }
}