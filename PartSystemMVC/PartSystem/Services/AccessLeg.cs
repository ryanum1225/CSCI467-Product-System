using MySqlConnector;
using PartSystem.Data;
using PartSystem.DTOs;
using PartSystem.Models.Legacy;

namespace PartSystem.Services
{
    // Service that accesses the legacy database for part info.
    public class AccessLeg
    {
        string connectionString = "Server=blitz.cs.niu.edu;Port=3306;Database=csci467;User ID=student;Password=student;";

        // Get all Parts from the Legacy Database and return them as a List.
        public List<Part> GetParts()
        {
            List<Part> parts = new List<Part>();

            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT * FROM parts;";

                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Part newPart = new Part();

                            newPart.Number = reader.GetInt32("number");
                            newPart.Description = reader.GetString("description");
                            newPart.Price = reader.GetDecimal("price");
                            newPart.Weight = reader.GetFloat("weight");
                            newPart.PictureUrl = reader.GetString("pictureurl");

                            parts.Add(newPart);
                        }
                    }

                    conn.Close();

                    return parts;

                }

                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return parts;
                }
            }
        }

        // Get all customers from the Legacy Database and return them as a list.
        public List<Customer> GetCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT * FROM customers;";

                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer newCus = new Customer();

                            newCus.Id = reader.GetInt32("id");
                            newCus.Name = reader.GetString("name");
                            newCus.City = reader.GetString("city");
                            newCus.Street = reader.GetString("street");
                            newCus.Contact = reader.GetString("contact");

                            customers.Add(newCus);
                        }
                    }

                    conn.Close();

                    return customers;

                }

                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return customers;
                }
            }
        }

        public async Task<Part> GetPartByNum(int num)
        {
            Part getPart = null!;

            using (var conn = new MySqlConnection(connectionString))
            {
                await conn.OpenAsync();

                string query = "SELECT * FROM parts WHERE Number=@num;";

                var comm = conn.CreateCommand();
                comm.CommandText = query;
                comm.Parameters.AddWithValue("@num", num);

                using (var reader = await comm.ExecuteReaderAsync())
                {
                    while (reader.Read())
                    {
                        getPart = new Part();
                        getPart.Number = reader.GetInt32("number");
                        getPart.Description = reader.GetString("description");
                        getPart.Price = reader.GetDecimal("price");
                        getPart.Weight = reader.GetFloat("weight");
                        getPart.PictureUrl = reader.GetString("pictureurl");

                        return getPart;
                    }

                    await conn.CloseAsync();

                    return getPart;
                }
            }
        }

        public Customer GetCustomerById(int id)
        {
            throw new NotImplementedException();
        }

        // Method to add a new customer to the Legacy Database. 
        public bool AddCustomer(CustomerDto customer)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO customers (Name, City, Street, Contact) VALUES (@name, @city, @street, @contact);";
                    var cmd = new MySqlCommand();
                    cmd.CommandText = query;
                    cmd.Prepare();

                    cmd.Parameters.AddWithValue("@name", customer.Name);
                    cmd.Parameters.AddWithValue("@city", customer.City);
                    cmd.Parameters.AddWithValue("@street", customer.Street);
                    cmd.Parameters.AddWithValue("@contact", customer.Contact);

                    cmd.ExecuteNonQuery();

                    return true;

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return false;
                }
            }
        }




    }
}
