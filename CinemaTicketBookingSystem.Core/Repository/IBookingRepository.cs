using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public interface IBookingRepository
    {
        IEnumerable<dynamic> GetSeatMap(int showtimeId);
        dynamic? CreateBooking(int userId, int showtimeId);
        void AddSeat(int userId, int bookingId, int seatId);
        void ConfirmBooking(int userId, int bookingId);
        IEnumerable<dynamic> GetMyBookings(int userId);
        IEnumerable<dynamic> GetBookingSeats(int bookingId);
        dynamic? GetDetails(int userId, int bookingId);
        void CancelBooking(int userId, int bookingId);
        IEnumerable<dynamic> GetAll();
        void UpdateStatus(int bookingId, string status);
    }
}
