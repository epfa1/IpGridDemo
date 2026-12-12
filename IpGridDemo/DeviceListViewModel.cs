using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;

namespace IpGridDemo
{
    /// <summary>
    /// ViewModel für eine Tabelle: Daten, sortierbare View und das Ausblenden
    /// wiederholter IPs. Wird für die IPv4- und die IPv6-Tabelle je einmal verwendet.
    /// </summary>
    public class DeviceListViewModel
    {
        public string Title { get; }

        public ObservableCollection<NetworkDevice> Devices { get; }

        /// <summary>Das DataGrid ist an diese View gebunden und sortiert sie direkt.</summary>
        public ListCollectionView DevicesView { get; }

        public DeviceListViewModel(string title, IEnumerable<NetworkDevice> devices)
        {
            Title = title;
            Devices = new ObservableCollection<NetworkDevice>(devices);
            DevicesView = new ListCollectionView(Devices);
            DevicesView.NewItemPlaceholderPosition = NewItemPlaceholderPosition.None;

            // Sortieren (Reset), Hinzufügen und Entfernen -> neu berechnen
            ((INotifyCollectionChanged)DevicesView).CollectionChanged += (_, _) => UpdateIpVisibility();

            // Ändert sich die IP eines Eintrags -> neu berechnen
            foreach (var device in Devices)
                device.PropertyChanged += Device_PropertyChanged;
            Devices.CollectionChanged += Devices_CollectionChanged;

            UpdateIpVisibility();
        }

        /// <summary>
        /// Blendet die IP aus, wenn sie gleich der IP der Zeile darüber ist
        /// (Vergleich über den normalisierten Schlüssel, nicht über den Text).
        /// </summary>
        private void UpdateIpVisibility()
        {
            string? previousKey = null;

            foreach (var item in DevicesView)   // aktuelle Anzeige-Reihenfolge
            {
                if (item is not NetworkDevice device)
                    continue;

                device.IsIpRepeated = device.IpSortKey == previousKey;
                previousKey = device.IpSortKey;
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
    }
}