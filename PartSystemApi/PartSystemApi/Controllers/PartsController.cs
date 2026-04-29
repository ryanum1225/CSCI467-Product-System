using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using PartSystemApi.Data;
using PartSystemApi.Migrations;
using PartSystemApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PartSystemApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/parts")]
    public class PartsController : ControllerBase
    {
        private string connectionString = "Server=blitz.cs.niu.edu;Port=3306;Database=csci467;User ID=student;Password=student;";

        // GET all Parts.
        public async Task<IActionResult> GetAllParts()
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

            return Ok(parts);
        }


        // GET one part by part-number.
        [HttpGet("{num:int}")]
        public async Task<IActionResult> GetPartByNum(int? num)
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

            if (part == null)
            {
                return NotFound();
            }

            return Ok(part);
        }

        
    }
}
