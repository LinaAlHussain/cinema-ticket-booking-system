using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly IDbContext dbContext;
        public MovieRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public void AddMovie(Movie movie)
        {
            var p = new DynamicParameters();
            p.Add("P_TITLE", movie.Title ,dbType:DbType.String , direction:ParameterDirection.Input);
            p.Add("P_GENRE", movie.Genre, dbType:DbType.String, direction:ParameterDirection.Input);
            p.Add("P_DESC", movie.Description, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_DURATION",movie.DurationMinutes,dbType:DbType.Byte, direction: ParameterDirection.Input);
            p.Add("P_RELEASE", movie.ReleaseDate, dbType: DbType.Date, direction: ParameterDirection.Input);
            p.Add("P_AGE", movie.AgeRating, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_POSTER", movie.Poster, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_STATUS", movie.MovieStatus, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_FEATURED", movie.IsFeatured == true ? 1 : 0, dbType: DbType.Int32,direction: ParameterDirection.Input);

            dbContext.Connection.Execute("MOVIE_PKG.ADD_MOVIE", p, commandType: CommandType.StoredProcedure);

        }
        public void UpdateMovie(Movie movie)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", movie.MovieId, dbType: DbType.Decimal, direction: ParameterDirection.Input);
            p.Add("P_TITLE", movie.Title, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_GENRE", movie.Genre, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_DESC", movie.Description, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_DURATION", movie.DurationMinutes, dbType: DbType.Byte, direction: ParameterDirection.Input);
            p.Add("P_RELEASE", movie.ReleaseDate, dbType: DbType.Date, direction: ParameterDirection.Input);
            p.Add("P_AGE", movie.AgeRating, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_POSTER", movie.Poster, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_STATUS", movie.MovieStatus, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_FEATURED", movie.IsFeatured == true ? 1 : 0, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("MOVIE_PKG.UPDATE_MOVIE", p, commandType: CommandType.StoredProcedure);

        }
        public void DeleteMovie(decimal id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id ,dbType: DbType.Decimal ,direction:ParameterDirection.Input);
            dbContext.Connection.Execute("MOVIE_PKG.DELETE_MOVIE", p,commandType:CommandType.StoredProcedure);
        }

        public Movie? GetMovieById(decimal id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID" , id , dbType: DbType.Decimal , direction:ParameterDirection.Input);
            IEnumerable<Movie> result = dbContext.Connection.Query<Movie>("MOVIE_PKG.GET_MOVIE_BY_ID", p, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();
        }
        public List<Movie> SearchMovies(MovieSearchModel movie)
        {
            var p = new DynamicParameters();
            p.Add("P_TITLE", movie.Title, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_GENRE" ,movie.Genre, dbType:DbType.String , direction:ParameterDirection.Input);
            p.Add("P_STATUS" , movie.MovieStatus , dbType:DbType.String, direction:ParameterDirection.Input);

            IEnumerable<Movie> result = dbContext.Connection.Query<Movie>("MOVIE_PKG.SEARCH_MOVIES", p, commandType: CommandType.StoredProcedure);
            return result.ToList();

        }
         public List< Movie >GetFeatured()
        {

            IEnumerable<Movie> result = dbContext.Connection.Query<Movie>("MOVIE_PKG.GET_FEATURED",  commandType: CommandType.StoredProcedure);
            return result.ToList();

        }
        public List<string>GetGenres()
        {
            IEnumerable<string> result = dbContext.Connection.Query<string>("MOVIE_PKG.GET_GENRES", commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

    }
}
