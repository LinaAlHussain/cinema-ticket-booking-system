using CinemaTicketBookingSystem.Core.Common;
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
    public class ShowTimeRepository:IShowTimeRepository
    {
        private readonly IDbContext _dbContext;
        public ShowTimeRepository(IDbContext dbContext) => _dbContext = dbContext;

        public void AddShowtime(int movieId, int hallId, decimal ticketPrice, DateTime startDateTime)
        {
            var p = new DynamicParameters();
            p.Add("P_MOVIE", movieId, DbType.Int32);
            p.Add("P_HALL", hallId, DbType.Int32);
            p.Add("P_PRICE", ticketPrice, DbType.Decimal);
            p.Add("P_START", startDateTime, DbType.DateTime);
            _dbContext.Connection.Execute("SHOWTIME_PKG.ADD_SHOWTIME", p, commandType: CommandType.StoredProcedure);
        }

        public void UpdateShowtime(int id, int movieId, int hallId, decimal ticketPrice, DateTime startDateTime)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32);
            p.Add("P_MOVIE", movieId, DbType.Int32);
            p.Add("P_HALL", hallId, DbType.Int32);
            p.Add("P_PRICE", ticketPrice, DbType.Decimal);
            p.Add("P_START", startDateTime, DbType.DateTime);
            _dbContext.Connection.Execute("SHOWTIME_PKG.UPDATE_SHOWTIME", p, commandType: CommandType.StoredProcedure);
        }

        public void CancelShowtime(int id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32);
            _dbContext.Connection.Execute("SHOWTIME_PKG.CANCEL_SHOWTIME", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<dynamic> GetByMovie(int movieId)
        {
            var p = new DynamicParameters();
            p.Add("P_MOVIE", movieId, DbType.Int32);
            return _dbContext.Connection.Query("SHOWTIME_PKG.GET_BY_MOVIE", p, commandType: CommandType.StoredProcedure);
        }

        public dynamic? GetById(int id)
        {
            var p = new DynamicParameters();
            p.Add("P_ID", id, DbType.Int32);
            return _dbContext.Connection.QueryFirstOrDefault("SHOWTIME_PKG.GET_BY_ID", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<dynamic> GetAll()
            => _dbContext.Connection.Query("SHOWTIME_PKG.GET_ALL", commandType: CommandType.StoredProcedure);
    
}
}
