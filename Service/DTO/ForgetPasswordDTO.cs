using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTO
{
    public class ForgetPasswordDTO
    {
        public required string Email { get; set; }
        public required string NewPassword { get; set; }
    }
}
