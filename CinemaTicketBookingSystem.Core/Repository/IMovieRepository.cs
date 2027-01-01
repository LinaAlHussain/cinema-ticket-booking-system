using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public interface IMovieRepository
    {
        void AddMovie(string title, string genre, string description, int durationMinutes,
            DateTime releaseDate, string ageRating, string poster, string status, int isFeatured);
        void UpdateMovie(int id, string title, string genre, string description, int durationMinutes,
            DateTime releaseDate, string ageRating, string poster, string status, int isFeatured);
        void DeleteMovie(int id);
        Movie? GetMovieById(int id);
        IEnumerable<Movie> SearchMovies(string? title, string? genre, string? status);
        IEnumerable<Movie> GetFeatured();
        IEnumerable<string> GetGenres();
    }
}
