using CinemaTicketBookingSystem.Core.Repository;
using CinemaTicketBookingSystem.Core.Service;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Service;

namespace CinemaTicketBookingSystem.Infra.Service
{
    public  class MovieService: IMovieService
    {
        private readonly IMovieRepository movieRepository;
        public MovieService(IMovieRepository _movieRepository)
        {
            movieRepository= _movieRepository;
        }

        public void AddMovie(Movie movie)
        {
            movieRepository.AddMovie(movie);

        }
        public void UpdateMovie(Movie movie)
        {
            movieRepository.UpdateMovie(movie);
        }
        public void DeleteMovie(decimal id)
        {
            movieRepository.DeleteMovie(id);
        }

        public Movie? GetMovieById(decimal id)
        {
            return movieRepository.GetMovieById(id);
        }

        public List<Movie> SearchMovies(MovieSearchModel movie)
        {
            return movieRepository.SearchMovies(movie);
        }
        public List<Movie> GetFeatured()
        {
            return movieRepository.GetFeatured();
        }
        public List<string> GetGenres()
        {
            return movieRepository.GetGenres();
        }



    }
}
