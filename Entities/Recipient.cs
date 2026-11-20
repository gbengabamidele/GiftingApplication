using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    [Table("Recipient")]
    public class Recipient
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Address { get; set; }
        public required string NextOfKin { get; set; }
        public required string Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Country { get; set; }
        public required string Password { get; set; }
        public  DateTime DateCreated { get; set; }
        public  long Id { get; set; }
        public long UserId { get; set; }
    }
}
