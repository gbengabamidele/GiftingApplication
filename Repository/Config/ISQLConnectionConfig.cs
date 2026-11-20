using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Config
{
    public interface ISQLConnectionConfig
    {
        public SqlConnection CreateConnection();
    }
}
