namespace ITMonitor.Agent.Models;

public class ConnectivityInfo
{
    public bool IsServerReachable {get; set;}

    public DateTime LastCheckdAt {get; set;}

    public string Status {get; set;} = string.Empty;
}