using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTO
{
    public class RecipientResponse : Response
    {
        public List<RecipientDTO> Recipients { get; set; } = new List<RecipientDTO>();
    }
}
