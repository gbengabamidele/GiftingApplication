using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTO
{
    public class GetAllUsersResponse: Response
    {
        public List<UserDTO> Users { get; set; }  =[ ];
    }
}
