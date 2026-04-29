using System.ComponentModel.DataAnnotations;

namespace PartSystem.DTOs
{
    public class PurchaseInfoDto
    {
        [Required]
        [CreditCard]
        public int CreditCardNum { get; set; }

        [Required]
        public int ExpMonth { get; set; }

        [Required]
        public int ExpYear { get; set; }

        [Required]
        public string Name { get; set; }

        public decimal Amount { get; set; }
        public float TotalWeight { get; set; }
        public string VendorId { get; set; } = "VE467-7A";
        public string TransactionId { get; set; }
        public string ShipStreet { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int PostCode { get; set; }
        public DateTime OrderDateTime { get; set; } = DateTime.Now;

    }
}
