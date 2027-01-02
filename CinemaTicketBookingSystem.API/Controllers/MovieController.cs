using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CinemaTicketBookingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {

        private readonly IMovieService _movieService;
        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public void AddMovie(Movie movie)
        {
            _movieService.AddMovie(movie);
        }
        [HttpPut]
        [Authorize(Roles = "ADMIN")]
        public void UpdateMovie(Movie movie)
        {
            _movieService.UpdateMovie(movie);
        }
        [HttpDelete]
        [Route("{id}")]
        [Authorize(Roles = "ADMIN")]

        public void DeleteMovie(decimal id)
        {
            _movieService.DeleteMovie(id);
        }
        [HttpGet]
        [Route("GetMovieById/{id}")]

        public Movie? GetMovieById(decimal id) 
        { 
           return _movieService.GetMovieById(id);
        }
        [HttpGet]
        [Route("Search")]
        public List<Movie> SearchMovies([FromQuery] MovieSearchModel movie)
        {
            return _movieService.SearchMovies(movie);
        }
        [HttpGet]
        [Route("GetFeatured")]
        public List<Movie> GetFeatured()
        {
            return _movieService.GetFeatured();
        }
        [HttpGet]
        [Route("GetGenres")]
        public List<string> GetGenres()
        {
            return _movieService.GetGenres();
        }

    }
}
