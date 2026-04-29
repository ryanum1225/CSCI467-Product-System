using Microsoft.EntityFrameworkCore;

namespace PartSystemApi.Models
{
    [PrimaryKey(nameof(PartNumber))]
    public class Inventory
    {
        public int PartNumber { get; set; }
        public Part part { get; set; }
        public int Quantity { get; set; }
        public int Threshold { get; set; }
    }
}
