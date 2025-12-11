using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp10
{
   
        public class Booking
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public int FlightId { get; set; }
            public string FlightNumber { get; set; }
            public string Route { get; set; }
            public int Tickets { get; set; }
            public DateTime BookingTime { get; set; }

            public Booking()
            {
                BookingTime = DateTime.Now;
            }
        }
    }
