namespace Customers.API.Dapper.Service
{
    public interface ICustomersService
    {
        void Add(Customers customer);
        void Update(Customers customer);
        void Delete(int id);
        Customers GetById(int id);
        IEnumerable<Customers> GetAllCustomer();
    }
}
