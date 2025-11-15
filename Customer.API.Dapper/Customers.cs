namespace Customers.API.Dapper
{
    public class Customers
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } 
        public string Address { get; set; }
    }
}
