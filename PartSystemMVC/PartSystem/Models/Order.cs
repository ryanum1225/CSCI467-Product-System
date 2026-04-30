using PartSystem.Models.Legacy;
using System.ComponentModel.DataAnnotations;

namespace PartSystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int AuthNum { get; set; }
        public string ShipStreet { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int PostCode { get; set; }

        public DateTime OrderDateTime { get; set; }
        public string OrderStatus { get; set; }

        public List<PartsOrdered> PartList { get; set; } = new List<PartsOrdered>();

        public float TotalWeight { get; set; }
        public decimal TotalCost { get; set; }
<<<<<<< HEAD
=======

        public int CustomerId { get; set; }
        public Customer customer { get; init; }
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
    }
}
