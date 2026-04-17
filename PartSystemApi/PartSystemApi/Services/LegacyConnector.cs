using MySqlConnector;
using PartSystemApi.Models;

namespace PartSystemApi.Services
{
    public class LegacyConnector
    {
        private string connectionString = "Server=blitz.cs.niu.edu;Port=3306;Database=csci467;User ID=student;Password=student;";

        // Get all Parts from the Legacy Database.
        public async Task<List<Part>> GetAllParts()
        {
            List<Part> parts = new List<Part>();

            var connection = new MySqlConnection(connectionString);

            await connection.OpenAsync();

            var command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM parts;";

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    Part addPart = new Part();
                    addPart.Number = reader.GetInt32("number");
                    addPart.Description = reader.GetString("description");
                    addPart.Price = reader.GetDecimal("price");
                    addPart.Weight = reader.GetFloat("weight");
                    addPart.PictureUrl = reader.GetString("pictureurl");

                    parts.Add(addPart);
                }
            }

            await connection.CloseAsync();

            return parts;
        }

        // Get a single part via part number from the legacy database.
        public async Task<Part> GetPartByNum(int num)
        {
            Part part = null!;

            var connection = new MySqlConnection(connectionString);

            await connection.OpenAsync();

            var command = connection.CreateCommand();

            command.CommandText = @"SELECT * FROM parts WHERE number=@num;";
            command.Parameters.AddWithValue("@num", num);

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    part = new Part();
                    part.Number = reader.GetInt32("number");
                    part.Description = reader.GetString("description");
                    part.Price = reader.GetDecimal("price");
                    part.Weight = reader.GetFloat("weight");
                    part.PictureUrl = reader.GetString("pictureurl");
                }
            }

            await connection.CloseAsync();

            return part;
        }

        // Get all Customers from the Legacy Database.
        public async Task <List<Customer>> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            var connection = new MySqlConnection(connectionString);

            await connection.OpenAsync();

            var command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM customers;";

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    Customer addCustomer = new Customer();
                    addCustomer.Id = reader.GetInt32("id");
                    addCustomer.Name = reader.GetString("name");
                    addCustomer.City = reader.GetString("city");
                    addCustomer.Street = reader.GetString("street");
                    addCustomer.Contact = reader.GetString("contact");

                    customers.Add(addCustomer);
                }
            }

            await connection.CloseAsync();

            return customers;
        }

        // Get a single Customer from the Legacy Database.
        public async Task<Customer> GetCustomerById(int id)
        {
            Customer customer = null!;

            var connection = new MySqlConnection(connectionString);

            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"SELECT id, name, city, street, contact FROM customers WHERE id=@id;";
            command.Parameters.AddWithValue("@id", id);

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    customer = new Customer();
                    customer.Id = reader.GetInt32("id");
                    customer.Name = reader.GetString("name");
                    customer.City = reader.GetString("city");
                    customer.Street = reader.GetString("street");
                    customer.Contact = reader.GetString("contact");
                }
            }

            await connection.CloseAsync();

            return customer;
        }
    }
}
