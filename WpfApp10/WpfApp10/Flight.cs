using System;
using System.Collections.Generic;

namespace WpfApp10.Models
{
    
        public class Flight
        {
        internal int TotalSeats;

        public int Id { get; set; }
            public string FlightNumber { get; set; }
            public string From { get; set; }
            public string To { get; set; }
            public string IntermediateStops { get; set; }
            public string Route => $"{From} → {To}";
            public TimeSpan DepartureTime { get; set; }
            public string DaysOfWeek { get; set; }
            public int FreeSeats { get; set; }
            public decimal Price { get; set; }

            public Flight(int id, string flightNumber, string from, string to, string intermediateStops,
                          TimeSpan departureTime, string daysOfWeek, int freeSeats, decimal price)
            {
                Id = id;
                FlightNumber = flightNumber;
                From = from;
                To = to;
                IntermediateStops = intermediateStops;
                DepartureTime = departureTime;
                DaysOfWeek = daysOfWeek;
                FreeSeats = freeSeats;
                Price = price;
            }
        }
    }

