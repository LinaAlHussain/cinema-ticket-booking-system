using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using Dapper;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class BookingRepository:IBookingRepository
    {
        private readonly IDbContext _dbContext;
        public BookingRepository(IDbContext dbContext) => _dbContext = dbContext;

        public IEnumerable<dynamic> GetSeatMap(int showtimeId)
        {
            var p = new DynamicParameters();
            p.Add("P_SHOWTIME", showtimeId, DbType.Int32);
            return _dbContext.Connection.Query("BOOKING_PKG.GET_SEAT_MAP", p, commandType: CommandType.StoredProcedure);
        }

        public dynamic? CreateBooking(int userId, int showtimeId)
        {
            var p = new DynamicParameters();
            p.Add("P_USER", userId, DbType.Int32);
            p.Add("P_SHOWTIME", showtimeId, DbType.Int32);
            return _dbContext.Connection.QueryFirstOrDefault("BOOKING_PKG.CREATE_BOOKING", p, commandType: CommandType.StoredProcedure);
        }

        public void AddSeat(int userId, int bookingId, int seatId)
        {
            var p = new DynamicParameters();
            p.Add("P_USER", userId, DbType.Int32);
            p.Add("P_BOOKING", bookingId, DbType.Int32);
            p.Add("P_SEAT", seatId, DbType.Int32);
            _dbContext.Connection.Execute("BOOKING_PKG.ADD_SEAT", p, commandType: CommandType.StoredProcedure);
        }

        public void ConfirmBooking(int userId, int bookingId)
        {
            var p = new DynamicParameters();
            p.Add("P_USER", userId, DbType.Int32);
            p.Add("P_BOOKING", bookingId, DbType.Int32);
            _dbContext.Connection.Execute("BOOKING_PKG.CONFIRM_BOOKING", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<dynamic> GetMyBookings(int userId)
        {
            var p = new DynamicParameters();
            p.Add("P_USER", userId, DbType.Int32);
            return _dbContext.Connection.Query("BOOKING_PKG.GET_MY_BOOKINGS", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<dynamic> GetBookingSeats(int bookingId)
        {
            var conn = (OracleConnection)_dbContext.Connection;
            if (conn.State != ConnectionState.Open) conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "BOOKING_PKG.GET_BOOKING_SEATS";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new OracleParameter("P_BOOKING_ID", OracleDbType.Int32) { Value = bookingId });
            var cursorParam = new OracleParameter("P_CURSOR", OracleDbType.RefCursor) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(cursorParam);

            cmd.ExecuteNonQuery();

            var result = new List<dynamic>();
            using var reader = ((Oracle.ManagedDataAccess.Types.OracleRefCursor)cursorParam.Value).GetDataReader();
            while (reader.Read())
            {
                result.Add(new
                {
                    SeatId = reader.GetInt32(0),
                    RowLabel = reader.GetString(1),
                    SeatNumber = reader.GetInt32(2)
                });
            }
            return result;
        }

        public dynamic? GetDetails(int userId, int bookingId)
        {
            var p = new DynamicParameters();
            p.Add("P_USER", userId, DbType.Int32);
            p.Add("P_BOOKING", bookingId, DbType.Int32);
            return _dbContext.Connection.QueryFirstOrDefault("BOOKING_PKG.GET_DETAILS", p, commandType: CommandType.StoredProcedure);
        }

        public void CancelBooking(int userId, int bookingId)
        {
            var p = new DynamicParameters();
            p.Add("P_USER", userId, DbType.Int32);
            p.Add("P_BOOKING", bookingId, DbType.Int32);
            _dbContext.Connection.Execute("BOOKING_PKG.CANCEL_BOOKING", p, commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<dynamic> GetAll()
            => _dbContext.Connection.Query("BOOKING_PKG.GET_ALL", commandType: CommandType.StoredProcedure);

        public void UpdateStatus(int bookingId, string status)
        {
            var p = new DynamicParameters();
            p.Add("P_BOOKING", bookingId, DbType.Int32);
            p.Add("P_STATUS", status, DbType.String);
            _dbContext.Connection.Execute("BOOKING_PKG.UPDATE_STATUS", p, commandType: CommandType.StoredProcedure);
        }


    }
}
