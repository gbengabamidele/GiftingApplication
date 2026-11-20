using Service.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Contract
{
    public interface IUserService
    {
        public Response CreateUser(UserDTO userDTO);
        public Response forgetPassword(string Password, string email);
        public GetAllUsersResponse DisplayAllUsers();
        public Response Login(string email, string password);
    }
}
