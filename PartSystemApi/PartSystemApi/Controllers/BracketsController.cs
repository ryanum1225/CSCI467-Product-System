using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartSystemApi.Data;
using PartSystemApi.Models;

namespace PartSystemApi.Controllers
{
    [ApiController]
    [Route("api/brackets")]
    public class BracketsController : ControllerBase
    {
        private PartSystemApiContext _context;
        public BracketsController(PartSystemApiContext context) => _context = context;

        // GET all Brackets.
        [HttpGet]
        public async Task<IActionResult> GetAllBracks()
        {
            return Ok(await _context.Brackets.ToListAsync());
        }

        // POST a new Bracket.
        [HttpPost]
        public async Task<IActionResult> AddBrack(Bracket newBracket)
        {
            _context.Add(newBracket);

            await _context.SaveChangesAsync();

            return Ok(newBracket);
        }

        // UPDATE an already existing Bracket.
        [HttpPut("{minWeight:float}")]
        public async Task<IActionResult> UpdateBrack(float minWeight)
        {
            var brack = await _context.Brackets.FindAsync(minWeight);

            if (brack  == null)
            {
                return NotFound();
            }

            _context.Update(brack);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // DELETE an already existing Bracket.
        [HttpDelete("{minWeight:float}")]
        public async Task<IActionResult> DeleteBrack(float minWeight)
        {
            var brack = await _context.Brackets.FindAsync(minWeight);

            if (brack == null)
            {
                return NotFound();
            }

            _context.Remove(brack);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
