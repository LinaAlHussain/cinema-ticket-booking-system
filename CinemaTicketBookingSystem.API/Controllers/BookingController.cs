using CinemaTicketBookingSystem.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service)
        {
            _service = service;
        }

        [HttpGet("seat-map/{showtimeId:int}")]
        public IActionResult GetSeatMap(int showtimeId) => Ok(_service.GetSeatMap(showtimeId));

        [HttpPost]
        public IActionResult Create([FromQuery] int userId, [FromQuery] int showtimeId)
            => Ok(_service.CreateBooking(userId, showtimeId));

        [HttpPost("{bookingId:int}/seats")]
        public IActionResult AddSeat(int bookingId, [FromQuery] int userId, [FromQuery] int seatId)
        {
            _service.AddSeat(userId, bookingId, seatId);
            return Ok(new { message = "Seat added" });
        }

        [HttpPost("{bookingId:int}/confirm")]
        public IActionResult Confirm(int bookingId, [FromQuery] int userId)
        {
            _service.ConfirmBooking(userId, bookingId);
            return Ok(new { message = "Booking confirmed" });
        }

        [HttpGet("my/{userId:int}")]
        public IActionResult GetMyBookings(int userId) => Ok(_service.GetMyBookings(userId));

        [HttpGet("{bookingId:int}/seats")]
        public IActionResult GetBookingSeats(int bookingId) => Ok(_service.GetBookingSeats(bookingId));

        [HttpGet("{bookingId:int}/details")]
        public IActionResult GetDetails(int bookingId, [FromQuery] int userId)
        {
            var item = _service.GetDetails(userId, bookingId);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost("{bookingId:int}/cancel")]
        public IActionResult Cancel(int bookingId, [FromQuery] int userId)
        {
            _service.CancelBooking(userId, bookingId);
            return Ok(new { message = "Booking cancelled" });
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpPatch("{bookingId:int}/status")]
        public IActionResult UpdateStatus(int bookingId, [FromQuery] string status)
        {
            _service.UpdateStatus(bookingId, status);
            return Ok(new { message = "Status updated" });
        }
    }
}
