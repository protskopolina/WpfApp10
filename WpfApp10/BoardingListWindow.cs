using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using WpfApp10.Models;


namespace WpfApp10
{
    public partial class BoardingListWindow : Window, INotifyPropertyChanged
    {
        private readonly Flight _flight;
        private ObservableCollection<Booking> _bookings;

        public event PropertyChangedEventHandler PropertyChanged;

        // =======================
        //     Властивості Flight
        // =======================
        public string FlightNumber => _flight.FlightNumber;
        public string Route => _flight.Route;
        public string DepartureTime => _flight.DepartureTime.ToString(@"hh\:mm");
        public int TotalSeats => _flight.TotalSeats;
        public int OccupiedSeats => _bookings?.Sum(b => b.Tickets) ?? 0;

        // =======================
        //     Список бронювань
        // =======================
        public ObservableCollection<Booking> Bookings
        {
            get => _bookings;
            set
            {
                _bookings = value;
                OnPropertyChanged(nameof(Bookings));
                OnPropertyChanged(nameof(OccupiedSeats));
            }
        }

        // =======================
        //       Конструктор
        // =======================
        public BoardingListWindow(Flight flight, ObservableCollection<Booking> bookings)
        {
            InitializeComponent();
            DataContext = this;

            _flight = flight ?? throw new System.ArgumentNullException(nameof(flight));
            Bookings = bookings ?? new ObservableCollection<Booking>();
        }

        // =======================
        //       Кнопка Закрити
        // =======================
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // =======================
        //   Оновлення UI
        // =======================
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
