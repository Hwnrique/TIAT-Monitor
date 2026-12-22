using System.Net.NetworkInformation;
using System.Net.Sockets;
using ITMonitor.Agent.Models;

namespace ITMonitor.Agent.Collectors;

public class NetworkCollector
{
    public List<NetworkInfo> Collect()
    {
        var networkList = new List<NetworkInfo>();

        // Obtém todos os adaptadores de rede do computador.
        var interfaces = NetworkInterface.GetAllNetworkInterfaces();

        foreach (var networkInterface in interfaces)
        {
            // Ignora interfaces de loopback e túneis.
            if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                networkInterface.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
            {
                continue;
            }

            // Obtém as propriedades da interface.
            var properties = networkInterface.GetIPProperties();

            // Procura um endereço IPv4.
            var ipv4 = properties.UnicastAddresses.FirstOrDefault(
                address => address.Address.AddressFamily == AddressFamily.InterNetwork
            );

            // Procura o gateway IPv4.
            var gateway = properties.GatewayAddresses.FirstOrDefault(
                address => address.Address.AddressFamily == AddressFamily.InterNetwork
            );

            // Obtém o endereço MAC.
            var mac = networkInterface.GetPhysicalAddress().ToString();

            // Formata o MAC para facilitar a leitura.
            var formattedMac = string.Join(
                "-",
                Enumerable.Range(0, mac.Length / 2)
                    .Select(index => mac.Substring(index * 2, 2))
            );

            // Identifica o tipo de conexão.
            string type = networkInterface.NetworkInterfaceType switch
            {
                NetworkInterfaceType.Wireless80211 => "Wi-Fi",
                NetworkInterfaceType.Ethernet => "Ethernet",
                _ => networkInterface.NetworkInterfaceType.ToString()
            };

            var information = new NetworkInfo
            {
                Name = networkInterface.Name,

                Description = networkInterface.Description,

                Type = type,

                IPv4Address = ipv4?.Address.ToString() ?? string.Empty,

                SubnetMask = ipv4?.IPv4Mask.ToString() ?? string.Empty,

                Gateway = gateway?.Address.ToString() ?? string.Empty,

                MacAddress = formattedMac,

                Status = networkInterface.OperationalStatus.ToString()
            };

            networkList.Add(information);
        }

        return networkList;
    }
}