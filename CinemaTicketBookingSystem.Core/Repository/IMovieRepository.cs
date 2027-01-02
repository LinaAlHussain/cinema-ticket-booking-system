using CinemaTicketBookingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBookingSystem.Core.Repository
{
    public  interface IMovieRepository
    {

        public void AddMovie(Movie movie);
        public void UpdateMovie(Movie movie);
        public void DeleteMovie(decimal id);
        public Movie? GetMovieById(decimal id);
        public List<Movie> SearchMovies(MovieSearchModel movie);
        public List<Movie> GetFeatured();
        public List<string> GetGenres();
    }
}
