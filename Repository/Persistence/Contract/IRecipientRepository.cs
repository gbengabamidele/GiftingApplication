using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Persistence.Contract
{
    public interface IRecipientRepository
    {
        public bool CreateRecipient(Recipient recipient);
        public bool UpdateRecipient(Recipient recipient);
        public List<Recipient> GetAllRecipients();
        public List<Recipient> GetRecipientsByUserId(long userId);


    }
}
