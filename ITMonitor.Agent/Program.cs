using System.Text.Json;
using ITMonitor.Agent.Services;

var collectorService = new MachineCollectorService();

Console.WriteLine("===== IT MONITOR =====");
Console.WriteLine("Iniciando coleta completa...");
Console.WriteLine();

var metrics = collectorService.CollectAll();

var json = JsonSerializer.Serialize(
    metrics,
    new JsonSerializerOptions
    {
        WriteIndented = true
    }
);

Console.WriteLine("Coleta finalizada!");
Console.WriteLine();

Console.WriteLine(json);