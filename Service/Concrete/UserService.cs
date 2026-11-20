using Entities;
using Repository.Persistence.Contract;
using Service.Contract;
using Service.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Concrete
{
    public class UserService : IUserService
    {
        IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Response CreateUser(UserDTO userDTO)
        {
            try
            {
                if (userDTO == null)
                {
                    return new Response 
                    { ResponseCode = "01", 
                        ResponseMessage = "User data cannot be null" };
                }

                var userExists = _userRepository.GetUserByEmail(userDTO.Email);
                if (userExists != null)
                {
                    return new Response 
                    { ResponseCode = "01", 
                        ResponseMessage = "User with this email already exists" };
                }

                var user = new AppUser
                {
                    FirstName = userDTO.FirstName,
                    LastName = userDTO.LastName,
                    Address = userDTO.Address,
                    NextOfKin = userDTO.NextOfKin,
                    Email = userDTO.Email,
                    DateOfBirth = userDTO.DateOfBirth,
                    PhoneNumber = userDTO.PhoneNumber,
                    Country = userDTO.Country,
                    Password = userDTO.Password,
                    DateCreated = DateTime.Now
                };
                var result = _userRepository.CreateUser(user);
                if (result)
                {
                    return new Response
                    {
                        ResponseCode = "00",
                        ResponseMessage = "User created successfully"
                    };
                }
                else
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Failed to create user"
                    };
                }
            }
            catch (Exception)
            {
                return new Response
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while creating user"
                };
            }
        }

        public Response Login(string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Email and password are required"
                    };
                }

                var user = _userRepository.GetUserByEmailAndPassword(email, password);
                if (user == null)
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Invalid email or password"
                    };
                }
                return new Response
                {
                    ResponseCode = "00",
                    ResponseMessage = "Login successful"
                };
            }
            catch (Exception)
            {
                return new Response
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while logging in"
                };
            }
        }

        public Response forgetPassword(string Password, string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(Password))
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Email is required"
                    };
                }
                var user = _userRepository.GetUserByEmail(email);
                if (user == null)
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "User with this email does not exist"
                    };
                }
                var result = _userRepository.updatePassword(email, Password);
                if (result == false)
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Failed to update password"
                    };
                }
                return new Response
                {
                    ResponseCode = "00",
                    ResponseMessage = " Password reset successfully "
                };
            }
            catch (Exception)
            {
                return new Response
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while processing password reset"
                };
            }
        }
        public GetAllUsersResponse DisplayAllUsers()
        {
            try
            {
                var users = _userRepository.GetAllUsers();
                if (users == null || users.Count == 0)
                {
                    return new GetAllUsersResponse
                    {
                        ResponseCode = "02",
                        ResponseMessage = "No users found"
                    };
                }
                // Here you would typically return the list of users in a more structured format
                return new GetAllUsersResponse
                {
                    ResponseCode = "00",
                    ResponseMessage = $"Found {users.Count} users",
                    Users = users.ConvertAll(u => new UserDTO
                    {
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Address = u.Address,
                        NextOfKin = u.NextOfKin,
                        Email = u.Email,
                        DateOfBirth = u.DateOfBirth,
                        PhoneNumber = u.PhoneNumber,
                        Country = u.Country,
                    })
                };
            }
            catch (Exception)
            {
                return new GetAllUsersResponse
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while retrieving users"
                };
            }
        }
    }
}
