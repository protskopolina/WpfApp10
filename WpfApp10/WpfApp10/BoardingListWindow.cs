using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp10.Models;


namespace WpfApp10
{
    public partial class BoardingListWindow : Window, INotifyPropertyChanged
    {
        private readonly Flight _flight;
        private ObservableCollection<Booking> _bookings;
        private string _selectedSeat;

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

            GenerateSeats(); // 🔥 Генеруємо схему місць
        }

        // =======================
        //    Генерація місць
        // =======================
        private void GenerateSeats()
        {
            if (SeatGrid == null)
                return;

            SeatGrid.Children.Clear();

            string[] letters = { "A", "B", "C", "D" }; // A і D – біля вікна
            int seatNumber = 1;

            for (int row = 1; row <= 10; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    string seatName = $"{row}{letters[col]}";

                    Button seatButton = new Button()
                    {
                        Content = seatName,
                        Tag = seatName,
                        Width = 40,      // компактний розмір
                        Height = 30,
                        Margin = new Thickness(3),
                        FontSize = 12,
                        FontWeight = FontWeights.Bold,
                        Background = (letters[col] == "A" || letters[col] == "D")
                                     ? Brushes.LightBlue // біля вікна
                                     : Brushes.LightGray, // середні місця
                        BorderBrush = Brushes.DarkGray
                    };

                    seatButton.Click += SeatButton_Click;

                    SeatGrid.Children.Add(seatButton);
                    seatNumber++;
                }
            }
        }

        // =======================
        //     Натискання місця
        // =======================
        private void SeatButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            // Якщо місце вже вибране/зайняте, нічого не робимо
            if (!btn.IsEnabled) return;

            // Встановлюємо вибране місце
            _selectedSeat = btn.Tag.ToString();

            // Позначаємо місце червоним і робимо недоступним
            btn.Background = Brushes.Red;
            btn.IsEnabled = false;

            MessageBox.Show($"Ви вибрали місце {_selectedSeat}");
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
