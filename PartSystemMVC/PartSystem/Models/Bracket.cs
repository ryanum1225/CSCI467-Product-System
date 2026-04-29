using System.ComponentModel.DataAnnotations;

namespace PartSystem.Models
{
    public class Bracket
    {
        [Key]
        public int Id { get; set; }
        public float MinWeight { get; set; }
        public float MaxWeight { get; set; }

        public decimal Fee { get; set; }
    }
}
