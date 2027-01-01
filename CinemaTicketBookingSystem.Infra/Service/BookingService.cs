using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class BookingService:IBookingService
    {
        private readonly IBookingRepository _repo;
        public BookingService(IBookingRepository repo) => _repo = repo;

        public IEnumerable<dynamic> GetSeatMap(int showtimeId) => _repo.GetSeatMap(showtimeId);
        public dynamic? CreateBooking(int userId, int showtimeId) => _repo.CreateBooking(userId, showtimeId);
        public void AddSeat(int userId, int bookingId, int seatId) => _repo.AddSeat(userId, bookingId, seatId);
        public void ConfirmBooking(int userId, int bookingId) => _repo.ConfirmBooking(userId, bookingId);
        public IEnumerable<dynamic> GetMyBookings(int userId) => _repo.GetMyBookings(userId);
        public IEnumerable<dynamic> GetBookingSeats(int bookingId) => _repo.GetBookingSeats(bookingId);
        public dynamic? GetDetails(int userId, int bookingId) => _repo.GetDetails(userId, bookingId);
        public void CancelBooking(int userId, int bookingId) => _repo.CancelBooking(userId, bookingId);
        public IEnumerable<dynamic> GetAll() => _repo.GetAll();
        public void UpdateStatus(int bookingId, string status) => _repo.UpdateStatus(bookingId, status);
    }
}
