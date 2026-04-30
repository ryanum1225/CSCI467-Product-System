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
<<<<<<< HEAD
        public Part part { get; set; }
=======
        public Part part { get; init; }
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382

        public int Quan { get; set; }
    }
}
