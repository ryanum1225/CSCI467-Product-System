using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartSystemApi.Data;
using PartSystemApi.Models;
using PartSystemApi.Services;

namespace PartSystemApi.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private PartSystemApiContext _context;
        private LegacyConnector _connector;
        public InventoryController(PartSystemApiContext context, LegacyConnector connector)
        {
            _context = context;
            _connector = connector;
        }

        // GET all Part Quantities.
        [HttpGet]
        public async Task<IActionResult> GetQuantities()
        {
            // Placeholder return statement until method is properly implemented.
            return NotFound();
        }

        // GET a single Part Quantity.
        [HttpGet("{num:int}")]
        public async Task<IActionResult> GetQuantityByNum(int num)
        {
            var part = await _connector.GetPartByNum(num);
            var quan = await _context.Inventory.FindAsync(num);

            if (part == null || quan == null)
            {
                return NotFound();
            }

            quan.part = part;

            return Ok(quan);
        }

        // POST a part quantity to add it to the Inventory.
        [HttpPost]
        public async Task<IActionResult> PostQuantity(Inventory inven)
        {
            var part = await _connector.GetPartByNum(inven.PartNumber);

            if (part == null)
            {
                return BadRequest();
            }

            else
            {
                _context.Inventory.Add(inven);
                await _context.SaveChangesAsync();

                return Ok();
            }
        }

        // UPDATE the amount of a single part in stock.
        [HttpPut]
        public async Task<IActionResult> UpdateQuantity(Inventory newQuan)
        {
            var quan = await _context.Inventory.FindAsync(newQuan.PartNumber);

            if (quan == null)
            {
                return NotFound();
            }

            _context.Update(newQuan);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{num:int}")]
        public async Task<IActionResult> DeleteQuan(int num)
        {
            var part = await _connector.GetPartByNum(num);
            var quan = await _context.Inventory.FindAsync(num);

            if (quan == null || part == null)
            {
                return NotFound();
            }

            else
            {
                _context.Inventory.Remove(quan);
                await _context.SaveChangesAsync();

                return NoContent();
            }
        }
    }
}
