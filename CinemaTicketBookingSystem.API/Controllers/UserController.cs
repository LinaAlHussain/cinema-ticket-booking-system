using CinemaTicketBookingSystem.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterUserRequest request)
        {
            _userService.RegisterUser(request.FullName, request.Email, request.PasswordHash, request.Phone);
            return Ok(new { message = "User registered successfully" });
        }

        [HttpGet("by-email")]
        public IActionResult GetByEmail([FromQuery] string email)
        {
            var user = _userService.GetByEmail(email);
            if (user is null) return NotFound();
            return Ok(user);
        }

        [HttpGet("customers")]
        public IActionResult GetCustomers()
        {
            return Ok(_userService.GetCustomers());
        }
    }

    public class RegisterUserRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
}
