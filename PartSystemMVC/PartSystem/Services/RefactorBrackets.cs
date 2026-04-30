using Microsoft.EntityFrameworkCore;
using PartSystem.Data;
using PartSystem.Models;

namespace PartSystem.Services
{
    public class RefactorBrackets
    {
        private PartsDbContext _context;
        public RefactorBrackets(PartsDbContext context)
        {
            _context = context;
        }

        // Refactor existing brackets so that there is no overlap between brackets or holes in between brackets.
        public async Task AutoAdjust()
        {
            var brackets = await _context.Brackets.ToListAsync();

            int brackCount = brackets.Count;

            float lastMin = brackets[0].MinWeight;
            float lastMax = brackets[0].MaxWeight;

            for (int i = 1; i < brackCount; i++)
            {
                Bracket iBrak = brackets[i];

                if (iBrak.MinWeight != lastMax)
                {

                    float brakSpan = iBrak.MaxWeight - iBrak.MinWeight;

                    iBrak.MinWeight = lastMax;
                    iBrak.MaxWeight = iBrak.MinWeight + brakSpan;

                    _context.Update(iBrak);
                    await _context.SaveChangesAsync();
                }

                lastMin = brackets[i].MinWeight;
                lastMax = brackets[i].MaxWeight;
            }
        }
    }
}
