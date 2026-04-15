namespace PartSystemApi.Models
{
    public class Bracket
    {
        public int Id { get; set; }
        public float MinimumWeight { get; set; }
        public float MaximumWeight { get; set; }
        public decimal Fee { get; set; } = 0.00M;
    }
}
