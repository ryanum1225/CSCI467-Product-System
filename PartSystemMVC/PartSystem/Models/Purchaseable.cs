using Microsoft.EntityFrameworkCore;
using PartSystem.Models.Legacy;

namespace PartSystem.Models
{
    [PrimaryKey(nameof(PartNum))]
    public class Purchaseable
    {
        public int PartNum { get; set; }
        public Part part { get; set; }

        public int Threshold { get; set; } = 0;
    }
}
