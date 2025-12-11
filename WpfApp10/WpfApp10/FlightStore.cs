using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp10.Models;

namespace WpfApp10 { 


  public static class FlightStore
{
    public static ObservableCollection<Flight> Flights { get; } = new ObservableCollection<Flight>()
    {
        new Flight(1, "AF101", "Київ", "Париж", "", new TimeSpan(9, 30, 0), "Пн, Ср, Пт", 50, 4500),
        new Flight(2, "AF202", "Київ", "Лондон", "", new TimeSpan(13, 0, 0), "Вт, Чт, Сб", 30, 5200),
        new Flight(3, "AF303", "Київ", "Рим", "", new TimeSpan(7, 45, 0), "Щоденно", 40, 3900),


        new Flight(4, "AF404", "Київ", "Берлін", "", new TimeSpan(11, 15, 0), "Пн, Вт, Чт, Нд", 35, 4100),
        new Flight(5, "AF505", "Київ", "Мадрид", "", new TimeSpan(15, 50, 0), "Ср, Пт, Нд", 45, 4800),
        new Flight(6, "AF606", "Київ", "Амстердам", "", new TimeSpan(6, 20, 0), "Щоденно", 38, 4300),
        new Flight(7, "AF707", "Київ", "Варшава", "", new TimeSpan(10, 10, 0), "Пн–Пт", 55, 2700),
        new Flight(8, "AF808", "Київ", "Прага", "", new TimeSpan(12, 40, 0), "Вт, Ср, Сб", 30, 3200),
        new Flight(9, "AF909", "Київ", "Відень", "", new TimeSpan(14, 25, 0), "Пн, Пт, Сб", 42, 3600),
        new Flight(10, "AF010", "Київ", "Стамбул", "", new TimeSpan(18, 30, 0), "Щоденно", 60, 2900)
    };
}
}

