namespace ITMonitor.Agent.Models
{
    public class DiskUsageInfo
    {
        public double ReadBytesPerSecond { get; set; }
        public double WriteBytesPerSecond { get; set; }
        public double ActiveTimePercentage { get; set; }
    }
}