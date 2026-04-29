using Microsoft.EntityFrameworkCore;
using PartSystem.Models.Legacy;
using System.ComponentModel.DataAnnotations;

namespace PartSystem.Models
{
    [PrimaryKey(nameof(PartNum))]
    public class Quantity
    {
        public int PartNum { get; set; }
        public Part part { get; set; }
        public int Num { get; set; } = 0;
    }
}
