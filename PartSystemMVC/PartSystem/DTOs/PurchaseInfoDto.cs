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
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string CardName { get; set; }

        public List<PartSystem.DTOs.CartItem>? CartItems { get; set; }
        public decimal ShippingFee { get; set; } = -1;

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
