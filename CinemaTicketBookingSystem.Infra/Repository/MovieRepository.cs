using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class MovieRepository:IMovieRepository
    {
        private readonly IDbContext _dbContext;

        public MovieRepository(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddMovie(string title, string genre, string description, int durationMinutes,
            DateTime releaseDate, string ageRating, string poster, string status, int isFeatured)
        {
            var p = new DynamicParameters();
            p.Add("P_TITLE", title, DbType.String);
            p.Add("P_GENRE", genre, DbType.String);
            p.Add("P_DESC", description, DbType.String);
            p.Add("P_DURATION", durationMinutes, DbType.Int32);
            p.Add("P_RELEASE", releaseDate, DbType.Date);
            p.Add("P_AGE", ageRating, DbType.String);
            p.Add("P_POSTER", poster, DbType.String);
            p.Add("P_STATUS", status, DbType.String);
            p.Add("P_FEATURED", isFeatured, DbType.Int32);

            _dbContext.Connection.Execute("MOVIE_PKG.ADD_MOVIE", p, commandType: CommandType.StoredProcedure);
        }

        public void UpdateMovie(int id, string title, string genre, string description, int durationMinutes,
            DateTime releaseDate, string ageRating, string poster, string status, int isFeatured)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32);
            p.Add("P_TITLE", title, DbType.String);
            p.Add("P_GENRE", genre, DbType.String);
            p.Add("P_DESC", description, DbType.String);
            p.Add("P_DURATION", durationMinutes, DbType.Int32);
            p.Add("P_RELEASE", releaseDate, DbType.Date);
            p.Add("P_AGE", ageRating, DbType.String);
            p.Add("P_POSTER", poster, DbType.String);
            p.Add("P_STATUS", status, DbType.String);
            p.Add("P_FEATURED", isFeatured, DbType.Int32);

            _dbContext.Connection.Execute("MOVIE_PKG.UPDATE_MOVIE", p, commandType: CommandType.StoredProcedure);
        }

        public void DeleteMovie(int id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32);
            _dbContext.Connection.Execute("MOVIE_PKG.DELETE_MOVIE", p, commandType: CommandType.StoredProcedure);
        }

        public Movie? GetMovieById(int id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32);
            return _dbContext.Connection.QueryFirstOrDefault<Movie>(
                "MOVIE_PKG.GET_MOVIE_BY_ID", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Movie> SearchMovies(string? title, string? genre, string? status)
        {
            var p = new DynamicParameters();
            p.Add("P_TITLE", title, DbType.String);
            p.Add("P_GENRE", genre, DbType.String);
            p.Add("P_STATUS", status, DbType.String);

            return _dbContext.Connection.Query<Movie>(
                "MOVIE_PKG.SEARCH_MOVIES", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Movie> GetFeatured()
        {
            return _dbContext.Connection.Query<Movie>(
                "MOVIE_PKG.GET_FEATURED", commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<string> GetGenres()
        {
            return _dbContext.Connection.Query<string>(
                "MOVIE_PKG.GET_GENRES", commandType: CommandType.StoredProcedure);
        }

    }
}
