namespace PartSystemApi.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public string AuthorizationNum { get; set; }
        public DateTime OrderDateTime { get; set; }
        public string OrderStatus { get; set; }
        public List<PartOrdered> PartsOrdered { get; init; }
        public float TotalWeight { get; set; }
        public decimal TotalPrice { get; set; }
        public int CustomerId { get; set; }
        public Customer customer { get; init; }
    }
}
