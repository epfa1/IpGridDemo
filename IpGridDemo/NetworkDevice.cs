
using System.ComponentModel;
using System.Net;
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
                IpSortKey = CreateSortKey(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(IpSortKey));
            }
        }

        public string Typ { get; set; } = "";
        public string Ort { get; set; } = "";
        public int Nr { get; set; }

        /// <summary>
        /// Sortierschlüssel, damit IPs numerisch statt als Text sortiert werden
        /// (sonst käme "192.168.1.100" vor "192.168.1.12").
        /// Wird in der View als SortMemberPath der IP-Spalte verwendet.
        /// </summary>
        public string IpSortKey { get; private set; } = "";

        /// <summary>
        /// Nur für die Anzeige: true, wenn die Zeile darüber (in der aktuellen
        /// Sortierreihenfolge) dieselbe IP hat. Wird vom MainViewModel gesetzt.
        /// </summary>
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

        private static string CreateSortKey(string? ip)
        {
            if (IPAddress.TryParse(ip?.Trim(), out var address))
            {
                byte[] bytes = address.GetAddressBytes();
                // "1" = IPv4, "2" = IPv6, danach die Bytes als Hex mit fester Länge
                string prefix = bytes.Length == 4 ? "1" : "2";
                return prefix + string.Concat(bytes.Select(b => b.ToString("X2")));
            }

            // Ungültige Einträge ans Ende
            return "9" + ip;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}