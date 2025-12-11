using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using WpfApp10.Models;
using WpfApp10.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using WpfApp10.Models;

namespace WpfApp10
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public User CurrentUser { get; set; }
        public ObservableCollection<Flight> Flights { get; set; }
        public ObservableCollection<Booking> UserBookings { get; set; }
        public ObservableCollection<string> Destinations { get; set; }

        private Flight _selectedFlight;
        public Flight SelectedFlight
        {
            get => _selectedFlight;
            set
            {
                _selectedFlight = value;
                OnPropertyChanged(nameof(SelectedFlight));
            }
        }

        // --- Конструктор з User ---
        public MainWindow(User user)
        {
            InitializeComponent();
            DataContext = this;

            CurrentUser = user;

            Flights = FlightStore.Flights; // Загальні рейси
            UserBookings = new ObservableCollection<Booking>();
            Destinations = new ObservableCollection<string>(Flights.Select(f => f.To).Distinct());
        }

        private void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        // --- Вихід ---
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }

        // --- Оформлення квитків ---
        private void BookTickets_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedFlight == null)
            {
                MessageBox.Show("Спочатку виберіть рейс!");
                return;
            }

            if (!int.TryParse(TicketsTextBox.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Невірно вказана кількість квитків!");
                return;
            }

            if (count > SelectedFlight.FreeSeats)
            {
                MessageBox.Show("Недостатньо вільних місць!");
                return;
            }

            SelectedFlight.FreeSeats -= count;

            UserBookings.Add(new Booking
            {
                FlightNumber = SelectedFlight.FlightNumber,
                Route = SelectedFlight.Route,
                Tickets = count,
                BookingTime = System.DateTime.Now
            });

            MessageBox.Show("Квитки успішно оформлено!");
        }

        // --- Пошук найближчого рейсу ---
        private void FindNearestFlight_Click(object sender, RoutedEventArgs e)
        {
            if (DestinationComboBox.SelectedItem == null)
            {
                MessageBox.Show("Оберіть пункт призначення!");
                return;
            }

            if (!System.TimeSpan.TryParse(FromTimeTextBox.Text, out var fromTime))
            {
                MessageBox.Show("Невірний формат часу!");
                return;
            }

            string destination = DestinationComboBox.SelectedItem.ToString();

            var nearest = Flights
                .Where(f => f.To == destination && f.DepartureTime >= fromTime)
                .OrderBy(f => f.DepartureTime)
                .FirstOrDefault();

            if (nearest == null)
            {
                MessageBox.Show("Підходящих рейсів не знайдено!");
                return;
            }

            SelectedFlight = nearest;
            FlightsDataGrid.SelectedItem = nearest;

            MessageBox.Show($"Найближчий рейс: {nearest.FlightNumber}");
        }

       

        private void ShowBoardingList_Click(object sender, RoutedEventArgs e)
        {
            // Перевіряємо, чи обраний рейс
            if (SelectedFlight == null)
            {
                MessageBox.Show("Спочатку виберіть рейс!");
                return;
            }

            // Відбираємо бронювання для обраного рейсу
            var bookingsForFlight = new ObservableCollection<Booking>(
                UserBookings.Where(b => b.FlightNumber == SelectedFlight.FlightNumber)
            );

            // Створюємо і показуємо вікно посадкової відомості
            BoardingListWindow boardingWindow = new BoardingListWindow(SelectedFlight, bookingsForFlight)
            {
                Owner = this // робимо модальним
            };

            boardingWindow.ShowDialog();
        }


    }
}
