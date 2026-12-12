using System.Collections;
using System.ComponentModel;
using System.Net;

namespace IpGridDemo
{
    /// <summary>
    /// Sortiert IP-Adressen numerisch statt als Text
    /// (als Text wäre "192.168.1.100" kleiner als "192.168.1.12").
    /// Bei gleicher IP wird nach Nr. sortiert, damit die Reihenfolge stabil bleibt.
    /// 
    /// </summary>
    public sealed class IpComparer : IComparer
    {
        private readonly int _sign;

        public IpComparer(ListSortDirection direction)
            => _sign = direction == ListSortDirection.Ascending ? 1 : -1;

        public int Compare(object? x, object? y)
        {
            var a = (NetworkDevice)x!;
            var b = (NetworkDevice)y!;

            int result = CompareIp(a.Ip, b.Ip) * _sign;
            return result != 0 ? result : a.Nr.CompareTo(b.Nr);
        }

        private static int CompareIp(string? a, string? b)
        {
            if (IPAddress.TryParse(a?.Trim(), out var ipA) &&
                IPAddress.TryParse(b?.Trim(), out var ipB))
            {
                byte[] bytesA = ipA.GetAddressBytes();
                byte[] bytesB = ipB.GetAddressBytes();

                // IPv4 (4 Bytes) vor IPv6 (16 Bytes)
                if (bytesA.Length != bytesB.Length)
                    return bytesA.Length.CompareTo(bytesB.Length);

                for (int i = 0; i < bytesA.Length; i++)
                {
                    int c = bytesA[i].CompareTo(bytesB[i]);
                    if (c != 0) return c;
                }
                return 0;
            }

            // Fallback für ungültige Einträge
            return string.CompareOrdinal(a, b);
        }
    }
}
