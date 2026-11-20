using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Persistence.Contract
{
    public interface IUserRepository
    {

        public bool CreateUser(AppUser user);
        public bool UpdateUser(AppUser user);
        public List<AppUser> GetAllUsers();
        public AppUser? GetUserByEmail(string email);
        public AppUser? GetUserByEmailAndPassword(string Email, string Password);
        public bool updatePassword(string email, string newPassword);
    }
}
