using Dapper;
using Dapper.Contrib.Extensions;
using Entities;
using Microsoft.Data.SqlClient;
using Repository.Config;
using Repository.Persistence.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Persistence.Concrete
{
    public class UserRepository : IUserRepository
    {
        ISQLConnectionConfig _sqlConnectionConfig;
        public UserRepository(ISQLConnectionConfig sqlConnectionConfig)
        {
            _sqlConnectionConfig = sqlConnectionConfig;

        }

        public bool CreateUser(AppUser user)
        {
            try
            {
                using var conn =
                    _sqlConnectionConfig.CreateConnection();
                var insertUser = conn.Insert(user);
                if (insertUser > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {

                return false;
            }

        }

        public bool UpdateUser(AppUser user)
        {
            try
            {
                using var conn =
                                _sqlConnectionConfig.CreateConnection();
                var updateUser = conn.Update(user);
                return updateUser;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public List<AppUser> GetAllUsers()
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var users = conn.GetAll<AppUser>();
                return users.ToList();
            }
            catch (Exception)
            {

                return new List<AppUser>();
            }
        }

        public AppUser? GetUserByEmail(string email)
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var user = conn.QueryFirstOrDefault<AppUser>("select * from AppUser where Email = @Email", new { email});
                return user; // This will return null if the user is not found
            }
            catch (Exception)
            {

                return null;
            }
        }
        public AppUser? GetUserByEmailAndPassword(string Email, string  Password)
        {
            try
            {

                using var conn = _sqlConnectionConfig.CreateConnection();
                var user = conn.QueryFirstOrDefault<AppUser>("select * from AppUser where Email = @Email and Password = @Password", new { Email, Password });
                return user; // This will return null if the user is not found
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool updatePassword(string email, string newPassword)
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var user = conn.Execute("update AppUser Set Password = @Password Where Email = @Email", new { Email = email, Password = newPassword });
                return user > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}