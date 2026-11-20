using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTO
{
    public class UserDTO
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Address { get; set; }
        public required string NextOfKin { get; set; }
        public required string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Country { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
