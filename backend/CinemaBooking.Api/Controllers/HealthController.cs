using Microsoft.AspNetCore.Mvc;
namespace CinemaBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok", service = "CinemaBooking.Api" });
}
