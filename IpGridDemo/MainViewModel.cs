namespace IpGridDemo
{
    public class MainViewModel
    {
        public DeviceListViewModel Ipv4 { get; }
        public DeviceListViewModel Ipv6 { get; }

        public MainViewModel()
        {
            var all = CreateSampleData();

            // Beim Start nach Adresstyp aufteilen.
            // Hinweis: Ungültige Adressen (IsIpv6 = false) landen in der IPv4-Tabelle.
            Ipv4 = new DeviceListViewModel("IPv4", all.Where(d => !d.IsIpv6));
            Ipv6 = new DeviceListViewModel("IPv6", all.Where(d => d.IsIpv6));
        }

        private static NetworkDevice[] CreateSampleData() => new NetworkDevice[]
        {
            new() { Ip = "192.168.1.12",          Typ = "Switch-1",          Ort = "Office", Nr = 1 },
            new() { Ip = "2001:db8:10::1",        Typ = "Core-Router",       Ort = "Keller", Nr = 2 },
            new() { Ip = "192.168.1.13",          Typ = "Exchange-Server",   Ort = "Keller", Nr = 3 },
            new() { Ip = "2001:db8:10::25",       Typ = "Mail-Server",       Ort = "Keller", Nr = 4 },
            new() { Ip = "192.168.1.12",          Typ = "Switch-1",          Ort = "Office", Nr = 5 },
            new() { Ip = "192.168.1.12",          Typ = "Switch-1",          Ort = "Office", Nr = 6 },
            new() { Ip = "fd12:3456:789a:1::10",  Typ = "Access-Point-1",    Ort = "Office", Nr = 7 },
            new() { Ip = "192.168.1.14",          Typ = "App-Server",        Ort = "Keller", Nr = 8 },
            new() { Ip = "2001:db8:10::25",       Typ = "Mail-Server",       Ort = "Keller", Nr = 9 },
            new() { Ip = "2001:db8:10::25",       Typ = "Mail-Server",       Ort = "Keller", Nr = 10 },
            new() { Ip = "192.168.1.100",         Typ = "Web-Server",        Ort = "Keller", Nr = 11 },
            new() { Ip = "192.168.1.2",           Typ = "Firewall",          Ort = "Office", Nr = 12 },
            new() { Ip = "2001:db8:20::53",       Typ = "DNS-Server",        Ort = "Keller", Nr = 13 },
            new() { Ip = "10.10.1.11",            Typ = "Printer",           Ort = "Office", Nr = 14 },
            new() { Ip = "192.168.1.12",          Typ = "Switch-1",          Ort = "",       Nr = 15 },
            new() { Ip = "fd12:3456:789a:1::11",  Typ = "Access-Point-2",    Ort = "Office", Nr = 16 },
            new() { Ip = "10.10.1.12",            Typ = "Scanner",           Ort = "Office", Nr = 17 },
            new() { Ip = "2001:db8:20::53",       Typ = "DNS-Server",        Ort = "Keller", Nr = 18 },
            new() { Ip = "2001:db8:20::53",       Typ = "DNS-Server",        Ort = "Keller", Nr = 19 },
            new() { Ip = "10.10.1.13",            Typ = "NAS-1",             Ort = "Keller", Nr = 20 },
            new() { Ip = "fe80::1",               Typ = "Switch-2",          Ort = "Office", Nr = 21 },
            new() { Ip = "10.10.1.11",            Typ = "Printer",           Ort = "Office", Nr = 22 },
            new() { Ip = "10.10.1.11",            Typ = "Printer",           Ort = "Office", Nr = 23 },
            new() { Ip = "2001:db8:10::1",        Typ = "Core-Router",       Ort = "Keller", Nr = 24 },
            new() { Ip = "172.16.0.5",            Typ = "Domain-Controller", Ort = "Keller", Nr = 25 },
            new() { Ip = "fd12:3456:789a:1::10",  Typ = "Access-Point-1",    Ort = "Office", Nr = 26 },
            new() { Ip = "192.168.1.100",         Typ = "Web-Server",        Ort = "Keller", Nr = 27 },
            new() { Ip = "fe80::1",               Typ = "Switch-2",          Ort = "Office", Nr = 28 },
            new() { Ip = "fe80::1",               Typ = "Switch-2",          Ort = "Office", Nr = 29 },
            new() { Ip = "172.16.0.6",            Typ = "File-Server",       Ort = "Keller", Nr = 30 },
            new() { Ip = "2001:db8:30::abcd:1",   Typ = "VPN-Gateway",       Ort = "Keller", Nr = 31 },
            new() { Ip = "10.10.1.13",            Typ = "NAS-1",             Ort = "Keller", Nr = 32 },
            new() { Ip = "10.10.1.13",            Typ = "NAS-1",             Ort = "Keller", Nr = 33 },
            new() { Ip = "2001:db8:20::53",       Typ = "DNS-Server",        Ort = "",       Nr = 34 },
            new() { Ip = "fd12:3456:789a:2::100", Typ = "Printer-2",         Ort = "Office", Nr = 35 },
            new() { Ip = "172.16.0.6",            Typ = "File-Server",       Ort = "Keller", Nr = 36 },
            new() { Ip = "2001:db8:30::abcd:1",   Typ = "VPN-Gateway",       Ort = "Keller", Nr = 37 },
            new() { Ip = "fd12:3456:789a:2::100", Typ = "Printer-2",         Ort = "Office", Nr = 38 },
            new() { Ip = "10.10.1.20",            Typ = "GW",                Ort = "Keller", Nr = 39 },
            new() { Ip = "2001:db8:ffff::1",      Typ = "Backup-Server",     Ort = "Keller", Nr = 40 },
        };
    }
}