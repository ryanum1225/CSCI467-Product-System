namespace PartSystem.DTOs
{
    public class CreditCardResponseDto
    {
        public string Vendor {  get; set; }
        public string Trans {  get; set; }
        public string CC { get; set; }
        public string Name { get; set; }
        public string Exp { get; set; }
        public string Amount { get; set; }
        public string Brand { get; set; }
        public int Authorization { get; set; }
        public string[] Errors { get; set; }
        public double Timestamp { get; set; }
        public string _Id { get; set; }
    }
}
