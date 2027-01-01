using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public interface IShowTimeRepository
    {
        void AddShowtime(int movieId, int hallId, decimal ticketPrice, DateTime startDateTime);
        void UpdateShowtime(int id, int movieId, int hallId, decimal ticketPrice, DateTime startDateTime);
        void CancelShowtime(int id);
        IEnumerable<dynamic> GetByMovie(int movieId);
        dynamic? GetById(int id);
        IEnumerable<dynamic> GetAll();
    }
}
