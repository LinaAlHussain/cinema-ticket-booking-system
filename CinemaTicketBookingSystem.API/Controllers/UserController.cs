using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using CinemaTicketBookingSystem.Infra.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;
        public UserController(IUserService _userService)
        {
            userService = _userService;
        }
        [HttpPost]
        public void RegisterUser(RegisterUserModel user)
        {
            userService.RegisterUser(user);
        }
        [HttpGet]
        [Authorize]
        [Route("GetByEmail/{email}")]
        public UserResponseModel? GetByEmail(string email)
        {
            return userService.GetByEmail(email);
        }
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        [Route("GetCustomers")]
        public List<UserResponseModel> GetCustomers()
        {
            return userService.GetCustomers();
        }

    }
}
