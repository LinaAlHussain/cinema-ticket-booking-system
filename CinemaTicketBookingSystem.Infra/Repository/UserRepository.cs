using CinemaTicketBookingSystem.Core.Common;
using CinemaTicketBookingSystem.Core.Models;
using CinemaTicketBookingSystem.Core.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CinemaTicketBookingSystem.Infra.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly IDbContext _dbContext;
        public UserRepository(IDbContext dbContext)
        {
            _dbContext=dbContext;
        }

        public void RegisterUser(User user)
        {
            var p = new DynamicParameters();
            p.Add("P_NAME",user.Fullname,dbType:DbType.String,direction:ParameterDirection.Input);
            p.Add("P_EMAIL", user.Email, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_HASH", user.PasswordHash, dbType: DbType.String, direction: ParameterDirection.Input);
            p.Add("P_PHONE", user.Phone, dbType: DbType.String, direction: ParameterDirection.Input);
            _dbContext.Connection.Execute("USER_PKG.REGISTER_USER", p,commandType: CommandType.StoredProcedure);

        }
        public User? GetByEmail(string email)
        {
            var p = new DynamicParameters();
            p.Add("P_EMAIL", email, dbType: DbType.String, direction: ParameterDirection.Input);
            IEnumerable<User> result = _dbContext.Connection.Query<User>("USER_PKG.GET_BY_EMAIL", p, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
        public List<User> GetCustomers()
        {
            IEnumerable<User> result = _dbContext.Connection.Query<User>("USER_PKG.GET_CUSTOMERS",  commandType: CommandType.StoredProcedure);

           return result.ToList();
        }
    }
}
