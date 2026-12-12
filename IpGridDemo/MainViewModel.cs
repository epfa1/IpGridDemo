
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;

namespace IpGridDemo
{
    public class MainViewModel
    {
        /// <summary>Die eigentlichen Daten.</summary>
        public ObservableCollection<NetworkDevice> Devices { get; }

        /// <summary>
        /// Die sortierbare Sicht auf die Daten. Das DataGrid ist daran gebunden
        /// und sortiert direkt diese View, also kennt das ViewModel die Anzeige-Reihenfolge.
        /// </summary>
        public ListCollectionView DevicesView { get; }

        public MainViewModel()
        {
            Devices = new ObservableCollection<NetworkDevice>(CreateSampleData());
            DevicesView = new ListCollectionView(Devices);

            // Sortieren (Reset), Hinzufügen und Entfernen -> neu berechnen
            ((INotifyCollectionChanged)DevicesView).CollectionChanged += (_, _) => UpdateIpVisibility();

            // Ändert sich die IP eines Eintrags -> neu berechnen
            foreach (var device in Devices)
                device.PropertyChanged += Device_PropertyChanged;
            Devices.CollectionChanged += Devices_CollectionChanged;

            UpdateIpVisibility();
        }

        /// <summary>
        /// Blendet die IP aus, wenn sie gleich der IP der Zeile darüber ist –
        /// unabhängig davon, nach welcher Spalte sortiert ist.
        /// </summary>
        private void UpdateIpVisibility()
        {
            string? previousIp = null;

            foreach (NetworkDevice device in DevicesView)   // aktuelle Anzeige-Reihenfolge
            {
                device.IsIpRepeated = device.Ip == previousIp;
                previousIp = device.Ip;
            }
        }

        private void Device_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(NetworkDevice.Ip))
                UpdateIpVisibility();
        }

        private void Devices_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
                foreach (NetworkDevice d in e.OldItems)
                    d.PropertyChanged -= Device_PropertyChanged;

            if (e.NewItems != null)
                foreach (NetworkDevice d in e.NewItems)
                    d.PropertyChanged += Device_PropertyChanged;
        }

        private static NetworkDevice[] CreateSampleData() =>
        [
            new() { Ip = "192.168.1.12", Typ = "Switch-1",        Ort = "Office", Nr = 1 },
            new() { Ip = "192.168.1.13", Typ = "Exchange-Server", Ort = "Keller", Nr = 2 },
            new() { Ip = "192.168.1.14", Typ = "App-Server",      Ort = "Keller", Nr = 3 },
            new() { Ip = "192.168.1.12", Typ = "Switch-1",        Ort = "Office", Nr = 4 },
            new() { Ip = "192.168.1.12", Typ = "Switch-1",        Ort = "Office", Nr = 5 },
            new() { Ip = "192.168.1.17", Typ = "Printer-Spooler", Ort = "Keller", Nr = 6 },
            new() { Ip = "192.168.1.18", Typ = "Web-Server",      Ort = "Keller", Nr = 7 },
            new() { Ip = "192.168.1.19", Typ = "Firewall",        Ort = "Office", Nr = 8 },
            new() { Ip = "192.168.1.12", Typ = "Switch-1",        Ort = "Office", Nr = 9 },
            new() { Ip = "10.10.1.11",   Typ = "Printer",         Ort = "Office", Nr = 10 },
            new() { Ip = "10.10.1.12",   Typ = "Scanner",         Ort = "Office", Nr = 11 },
            new() { Ip = "10.10.1.13",   Typ = "NAS-1",           Ort = "Keller", Nr = 12 },
            new() { Ip = "10.10.1.11",   Typ = "Printer",         Ort = "Office", Nr = 13 },
            new() { Ip = "10.10.1.11",   Typ = "Printer",         Ort = "Office", Nr = 14 },
            new() { Ip = "10.10.1.11",   Typ = "Printer",         Ort = "Office", Nr = 15 },
            new() { Ip = "10.10.1.17",   Typ = "NAS-2",           Ort = "Keller", Nr = 16 },
            new() { Ip = "10.10.1.13",   Typ = "NAS-1",           Ort = "Keller", Nr = 17 },
            new() { Ip = "10.10.1.13",   Typ = "NAS-1",           Ort = "Keller", Nr = 18 },
            new() { Ip = "10.10.1.20",   Typ = "GW",              Ort = "Keller", Nr = 19 },
        ];
    }
}