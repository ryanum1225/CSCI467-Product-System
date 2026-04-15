namespace PartSystemApi.Models
{
    public class PartOrdered
    {
        public Guid OrderId { get; set; }
        public int PartNumber { get; set; }
        public int Quantity { get; set; }
    }
}
