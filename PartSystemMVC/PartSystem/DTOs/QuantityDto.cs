using PartSystem.Models;
using PartSystem.Models.Legacy;
using System.ComponentModel.DataAnnotations;

namespace PartSystem.DTOs
{
    public class QuantityDto
    {
        [Required]
        public int PartNum { get; set; }
        public int Threshold { get; set; } = 0;
        public int Num { get; set; } = 0;

        [Required]
        public string WarehouseName { get; set; }
    }
}
