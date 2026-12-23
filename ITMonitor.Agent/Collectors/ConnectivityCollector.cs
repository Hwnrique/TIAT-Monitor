using System.Net.Http;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class ConnectivityCollector
{
    private readonly HttpClient _httpClient;

    private readonly string _serverUrl;

    public ConnectivityCollector(string serverUrl)
    {
        _serverUrl = serverUrl;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };
    }

    public ConnectivityInfo Collect()
    {
        bool isReachable = false;
        string status;

        try
        {
            using var response = _httpClient.GetAsync(_serverUrl).GetAwaiter().GetResult();

            isReachable = true;

            status = response.IsSuccessStatusCode ? "Conectado" : $"Servidor respondeu com HTTP {(int)response.StatusCode}";
        }

        catch (Exception exception) when (
            exception is HttpRequestException ||
            exception is TaskCanceledException
        )
        {
            status = "Servidor indisponível: " + exception.Message;
        }

        return new ConnectivityInfo
        {
            IsServerReachable = isReachable,
            LastCheckdAt = DateTime.UtcNow,
            Status = status
        };
    }
}