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
<<<<<<< HEAD
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string CardName { get; set; }

        public List<PartSystem.DTOs.CartItem>? CartItems { get; set; }
        public decimal ShippingFee { get; set; } = -1;
=======
        public string Name { get; set; }
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382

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
