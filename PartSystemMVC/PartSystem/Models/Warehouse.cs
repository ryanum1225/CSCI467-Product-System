using System.ComponentModel.DataAnnotations;

namespace PartSystem.Models
{
    public class Warehouse
    {
        [Key]
        public string Name { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int PostalCode { get; set; }

        public List<Quantity> PartList { get; } = [];
    }
}
