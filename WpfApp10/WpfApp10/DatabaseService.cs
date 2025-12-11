using System;
using System.Collections.Generic;
using System.Linq;
using WpfApp10;
using WpfApp10.Models;

namespace AeroflotTicket

    {
        public class DatabaseService
        {
            public static DatabaseService Instance { get; } = new DatabaseService();

            private List<User> _users = new List<User>();
            private List<Flight> _flights = new List<Flight>();
            private List<Booking> _bookings = new List<Booking>();

            private DatabaseService()
            {
                // Додаємо кілька тестових рейсів
                _flights.Add(new Flight(1, "AF101", "Київ", "Париж", "", new TimeSpan(9, 30, 0), "Пн, Ср, Пт", 50, 4500));
                _flights.Add(new Flight(2, "AF202", "Київ", "Лондон", "", new TimeSpan(13, 0, 0), "Вт, Чт, Сб", 30, 5200));
                _flights.Add(new Flight(3, "AF303", "Київ", "Рим", "", new TimeSpan(7, 45, 0), "Щоденно", 40, 3900));
            }

            // ---------------------------
            //  Користувачі
            // ---------------------------
            public User RegisterUser(string username, string password)
            {
                if (_users.Any(u => u.Username == username))
                    return null;

                var user = new User(username, password) { Id = _users.Count + 1 };
                _users.Add(user);
                return user;
            }

            public User LoginUser(string username, string password)
            {
                return _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            }

            // ---------------------------
            //  Рейси
            // ---------------------------
            public List<Flight> GetAllFlights() => _flights;

            public List<string> GetAllDestinations() => _flights.Select(f => f.To).Distinct().ToList();

            public Flight FindNearestFlight(string destination, TimeSpan fromTime)
            {
                return _flights
                    .Where(f => f.To == destination && f.DepartureTime >= fromTime)
                    .OrderBy(f => f.DepartureTime)
                    .FirstOrDefault();
            }

            // ---------------------------
            //  Бронювання
            // ---------------------------
            public bool BookTickets(User currentUser, Flight selectedFlight, int count)
            {
                if (selectedFlight.FreeSeats < count)
                    return false;

                selectedFlight.FreeSeats -= count;

                _bookings.Add(new Booking
                {
                    Id = _bookings.Count + 1,
                    UserId = currentUser.Id,
                    FlightId = selectedFlight.Id,
                    FlightNumber = selectedFlight.FlightNumber,
                    Route = selectedFlight.Route,
                    Tickets = count,
                    BookingTime = DateTime.Now
                });

                return true;
            }

            public List<Booking> GetUserBookings(int userId) => _bookings.Where(b => b.UserId == userId).ToList();

            public List<Booking> GetFlightBookings(int flightId) => _bookings.Where(b => b.FlightId == flightId).ToList();
        }
    }
