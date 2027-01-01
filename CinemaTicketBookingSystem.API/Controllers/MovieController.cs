using CinemaTicketBookingSystem.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _service;

        public MovieController(IMovieService service)
        {
            _service = service;
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? title, [FromQuery] string? genre, [FromQuery] string? status)
            => Ok(_service.SearchMovies(title, genre, status));

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var movie = _service.GetMovieById(id);
            return movie is null ? NotFound() : Ok(movie);
        }

        [HttpGet("featured")]
        public IActionResult GetFeatured() => Ok(_service.GetFeatured());

        [HttpGet("genres")]
        public IActionResult GetGenres() => Ok(_service.GetGenres());

        [HttpPost]
        public IActionResult Add([FromBody] MovieRequest request)
        {
            _service.AddMovie(
                request.Title, request.Genre, request.Description, request.DurationMinutes,
                request.ReleaseDate, request.AgeRating, request.Poster, request.Status, request.IsFeatured);
            return Ok(new { message = "Movie added" });
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] MovieRequest request)
        {
            _service.UpdateMovie(
                id, request.Title, request.Genre, request.Description, request.DurationMinutes,
                request.ReleaseDate, request.AgeRating, request.Poster, request.Status, request.IsFeatured);
            return Ok(new { message = "Movie updated" });
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            _service.DeleteMovie(id);
            return Ok(new { message = "Movie deleted" });
        }
    }

    public class MovieRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string AgeRating { get; set; } = string.Empty;
        public string Poster { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int IsFeatured { get; set; }
    }
}
