using PartSystem.Models;
using PartSystem.Services;

namespace PartSystem.Data
{
    public class DbSeeder
    {
        public static async Task InitializeInventory(PartsDbContext context, AccessLeg leg)
        {
            // Check if Inventory is already seeded.
            if (context.Inventory.Any())
            {
                return;
            }

            var inven = new List<Quantity>();
            Random rnd = new Random();
            var parts = leg.GetParts();
            var partCount = parts.Count();

            foreach (var item in parts)
            {
                Quantity newQuan = new Quantity();

                newQuan.PartNum = item.Number;
                newQuan.Num = rnd.Next(1, 20);

                inven.Add(newQuan);
            }

            context.Inventory.AddRange(inven);
            context.SaveChanges();
        }
    }
}
