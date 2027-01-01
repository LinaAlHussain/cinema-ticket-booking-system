using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Core.Service
{
    public interface ICinemaHallService
    {
        
            void AddHall(string name, int rows, int cols);
            void UpdateHall(int id, string name, int rows, int cols);
            void DeleteHall(int id);
            IEnumerable<CinemaHall> GetHalls();
        
    }
}
