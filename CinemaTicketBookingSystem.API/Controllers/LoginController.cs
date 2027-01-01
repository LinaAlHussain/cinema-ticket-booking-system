using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Service;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginModel model)
        {
            var token = _loginService.Login(model.Email, model.Password);

            if (token == null)
                return Unauthorized("Invalid email or password");

            return Ok(new { token });
        }
    }
}