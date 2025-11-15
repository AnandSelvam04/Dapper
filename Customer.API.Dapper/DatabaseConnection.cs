using Microsoft.Extensions.Options;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Customers.API.Dapper
{
    public class DatabaseConnection : IDatabaseConnection
    {
        private readonly string _connectionString;
        public DatabaseConnection(IOptions<ApplicationConfiguration> options)
        {
            _connectionString = options.Value.SqlConnectionString ?? throw new ArgumentNullException("Connection string is null");
        }

        public IDbConnection CreateConnection()
        {
            return new Microsoft.Data.SqlClient.SqlConnection(_connectionString);
        }
    }
}