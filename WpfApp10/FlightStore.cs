using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp10.Models;

namespace WpfApp10


    {
        public static class FlightStore
        {
            // Загальний список рейсів
            public static ObservableCollection<Flight> Flights { get; } = new ObservableCollection<Flight>()
        {
            new Flight(1, "AF101", "Київ", "Париж", "", new TimeSpan(9, 30, 0), "Пн, Ср, Пт", 50, 4500),
            new Flight(2, "AF202", "Київ", "Лондон", "", new TimeSpan(13, 0, 0), "Вт, Чт, Сб", 30, 5200),
            new Flight(3, "AF303", "Київ", "Рим", "", new TimeSpan(7, 45, 0), "Щоденно", 40, 3900)
        };
        }
    }


