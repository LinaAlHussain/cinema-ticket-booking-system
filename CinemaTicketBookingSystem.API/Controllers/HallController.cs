using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Service;
using CinemaTicketBookingSystem.Infra.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HallController : ControllerBase
    {
        private readonly IHallService hallService;
        public HallController(IHallService _hallService)
        {
            hallService = _hallService;
        }

        [HttpPost]
        public void AddHall(Hall hall)
        {
            hallService.AddHall(hall);
        }

        [HttpPut]
        [Route("{id}")]
        public void UpdateHall(int id, Hall hall)
        {
            hallService.UpdateHall(id, hall);
        }

        [HttpDelete]
        [Route("{id}")]
        public void DeleteHall(int id)
        {
            hallService.DeleteHall(id);
        }

        [HttpGet]
        public List<Hall> GetHalls()
        {
            return hallService.GetHalls();
        }
    }
}
