using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public class MovieService:IMovieService
    {
        private readonly IMovieRepository _repo;
        public MovieService(IMovieRepository repo) => _repo = repo;

        public void AddMovie(string title, string genre, string description, int durationMinutes,
            DateTime releaseDate, string ageRating, string poster, string status, int isFeatured)
            => _repo.AddMovie(title, genre, description, durationMinutes, releaseDate, ageRating, poster, status, isFeatured);

        public void UpdateMovie(int id, string title, string genre, string description, int durationMinutes,
            DateTime releaseDate, string ageRating, string poster, string status, int isFeatured)
            => _repo.UpdateMovie(id, title, genre, description, durationMinutes, releaseDate, ageRating, poster, status, isFeatured);

        public void DeleteMovie(int id) => _repo.DeleteMovie(id);
        public Movie? GetMovieById(int id) => _repo.GetMovieById(id);
        public IEnumerable<Movie> SearchMovies(string? title, string? genre, string? status) => _repo.SearchMovies(title, genre, status);
        public IEnumerable<Movie> GetFeatured() => _repo.GetFeatured();
        public IEnumerable<string> GetGenres() => _repo.GetGenres();
    }
}
