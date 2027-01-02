using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Models
{
    public  class Hall
    {
        public int HallId { get; set; }
        public string HallName { get; set; }
        public int RowCount { get; set; }
        public int ColCount { get; set; }
        public  int Capacity { get; set; }
    }
}
