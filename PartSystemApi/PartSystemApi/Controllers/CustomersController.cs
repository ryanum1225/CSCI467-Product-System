using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartSystemApi.Data;
using PartSystemApi.Models;
using MySqlConnector;

namespace PartSystemApi.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : Controller
    {
        private string connectionString = "Server=blitz.cs.niu.edu;Port=3306;Database=csci467;User ID=student;Password=student;";

        // GET all Customers.
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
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

            return Ok(customers);
        }

        // GET Customer by Id.
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetCustomerById(int? id)
        {
            Customer searchCustomer = null!;

            var connection = new MySqlConnection(connectionString);

            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"SELECT id, name, city, street, contact FROM customers WHERE id=@id;";
            command.Parameters.AddWithValue("@id", id);

            using ( var reader = await command.ExecuteReaderAsync() )
            {
                while (reader.Read())
                {
                    searchCustomer = new Customer();
                    searchCustomer.Id = reader.GetInt32("id");
                    searchCustomer.Name = reader.GetString("name");
                    searchCustomer.City = reader.GetString("city");
                    searchCustomer.Street = reader.GetString("street");
                    searchCustomer.Contact = reader.GetString("contact");
                }
            }

            await connection.CloseAsync();

            if (searchCustomer == null)
            {
                return NotFound();
            }

            return Ok(searchCustomer);
        }

    }
}
