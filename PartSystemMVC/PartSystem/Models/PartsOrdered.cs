using Microsoft.EntityFrameworkCore;
using PartSystem.Models.Legacy;
using System.ComponentModel.DataAnnotations;

namespace PartSystem.Models
{
    [PrimaryKey(nameof(OrderId), nameof(PartNum))]
    public class PartsOrdered
    {
        public int OrderId { get; set; }

        public int PartNum { get; set; }
        public Part part { get; init; }

        public int Quan { get; set; }
    }
}
