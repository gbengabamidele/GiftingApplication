using Dapper;
using Dapper.Contrib.Extensions;
using Entities;
using Microsoft.Data.SqlClient;
using Repository.Config;
using Repository.Persistence.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Persistence.Concrete
{
    public class RecipientRepository : IRecipientRepository
    {
        ISQLConnectionConfig _sqlConnectionConfig;

        public RecipientRepository(ISQLConnectionConfig sqlConnectionConfig)
        {
            _sqlConnectionConfig = sqlConnectionConfig;
        }
        public bool CreateRecipient(Recipient recipient)
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var insertRecipient = conn.Insert(recipient);
                if (insertRecipient > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {

                return false;
            }
        }

        public bool UpdateRecipient(Recipient recipient)
        {
            try
            {
                using var conn =
                                _sqlConnectionConfig.CreateConnection();
                var updateRecipient = conn.Update(recipient);
                return updateRecipient;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public List<Recipient> GetAllRecipients()
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var recipients = conn.GetAll<Recipient>();
                return recipients.ToList();
            }
            catch (Exception)
            {

                return new List<Recipient>();
            }
            
        }

        public List<Recipient> GetRecipientsByUserId(long userId)
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var recipients = conn.Query<Recipient>("SELECT * FROM Recipients WHERE UserId = @UserId", new { UserId = userId });
                return recipients.ToList();
            }
            catch (Exception)
            {

                return new List<Recipient>();
            }
        }
    }
}