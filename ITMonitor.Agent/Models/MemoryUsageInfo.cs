namespace ITMonitor.Agent.Models
{
    public class MemoryUsageInfo
    {
        public double CommittedMemoryGB {get; set;}

        public double CommitLimitGB {get; set;}

        public double CommitUsagePercentage {get; set;}

        public double PagesPerSecond {get; set;}
    }
}