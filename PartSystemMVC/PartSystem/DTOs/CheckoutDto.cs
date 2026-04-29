namespace PartSystem.DTOs
{
    public class CheckoutDto
    {
        public List<PartSystem.DTOs.CartItem>? CartItems { get; set; }
        public decimal ShippingFee { get; set; } = -1;
    }
}
