
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace IpGridDemo
{
    public class NetworkDevice : INotifyPropertyChanged
    {
        private string _ip = "";
        private bool _isIpRepeated;

        public string Ip
        {
            get => _ip;
            set
            {
                if (_ip == value) return;
                _ip = value;

                bool valid = IPAddress.TryParse(value?.Trim(), out var address);
                IsIpv6 = valid && address!.AddressFamily == AddressFamily.InterNetworkV6;
                IpSortKey = CreateSortKey(valid ? address : null, value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(IsIpv6));
                OnPropertyChanged(nameof(IpSortKey));
            }
        }

        public string Typ { get; set; } = "";
        public string Ort { get; set; } = "";
        public int Nr { get; set; }

        /// <summary>true = IPv6-Adresse, false = IPv4 oder ungültig.</summary>
        public bool IsIpv6 { get; private set; }

        /// <summary>
        /// Normalisierter Sortierschlüssel: sortiert IPs numerisch und macht
        /// unterschiedliche Schreibweisen derselben IPv6-Adresse vergleichbar.
        /// </summary>
        public string IpSortKey { get; private set; } = "";

        /// <summary>Nur für die Anzeige: gleiche IP wie die Zeile darüber.</summary>
        public bool IsIpRepeated
        {
            get => _isIpRepeated;
            set
            {
                if (_isIpRepeated == value) return;
                _isIpRepeated = value;
                OnPropertyChanged();
            }
        }

        private static string CreateSortKey(IPAddress? address, string? raw)
        {
            if (address == null)
                return "9" + raw;   // ungültige Einträge ans Ende

            byte[] bytes = address.GetAddressBytes();
            string prefix = bytes.Length == 4 ? "1" : "2";
            return prefix + string.Concat(bytes.Select(b => b.ToString("X2")));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}