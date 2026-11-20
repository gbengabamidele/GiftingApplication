using Service.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Contract
{
    public interface   IRecipientService
    {
        public Response AddRecipient(RecipientDTO recipient);
        public RecipientResponse GetRecipientsByUser(string userEmail);
    }
}
