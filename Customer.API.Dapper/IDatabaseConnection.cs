using System.Data;

namespace Customers.API.Dapper
{
    public interface IDatabaseConnection
    {
        IDbConnection CreateConnection();
       
    }
}