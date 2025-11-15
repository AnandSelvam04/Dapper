using Dapper;
using System.Data;
using System.Collections.Generic;
using CustomerModel = Customers.API.Dapper.Customers;

namespace Customers.API.Dapper.Service
{
    public class CustomersService : ICustomersService
    {
        private readonly IDatabaseConnection _dbconnection;
        public CustomersService(IDatabaseConnection dbConnection)
        {
              _dbconnection = dbConnection;
        }
        public void Add(CustomerModel customer)
        {
            const string sql = @"INSERT INTO Customers (Name, Email, Phone, Address)
OUTPUT INSERTED.Id
VALUES (@Name, @Email, @Phone, @Address);";
            using var connection = _dbconnection.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            var id = connection.ExecuteScalar<int>(sql, new
            {
                customer.Name,
                customer.Email,
                customer.Phone,
                customer.Address
            });
            customer.Id = id;
        }

        public void Delete(int id)
        {
            const string sql = @"DELETE FROM Customers WHERE Id = @Id";
            using var connection = _dbconnection.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            connection.Execute(sql, new { Id = id });
        }

        public CustomerModel GetById(int id)
        {
            const string sql = @"SELECT Id, Name, Email, Phone, Address FROM Customers WHERE Id = @Id";
            using var connection = _dbconnection.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            return connection.QuerySingleOrDefault<CustomerModel>(sql, new { Id = id })!;
        }

        public IEnumerable<CustomerModel> GetAllCustomer()
        {
            const string sql = @"SELECT Id, Name, Email, Phone, Address FROM Customers";
            using var connection = _dbconnection.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            return connection.Query<CustomerModel>(sql);
        }

        public void Update(CustomerModel customer)
        {
            const string sql = @"UPDATE Customers
SET Name = @Name,
    Email = @Email,
    Phone = @Phone,
    Address = @Address
WHERE Id = @Id";
            using var connection = _dbconnection.CreateConnection();
            if (connection.State != ConnectionState.Open) connection.Open();
            connection.Execute(sql, new
            {
                customer.Name,
                customer.Email,
                customer.Phone,
                customer.Address,
                customer.Id
            });
        }
    }
}
