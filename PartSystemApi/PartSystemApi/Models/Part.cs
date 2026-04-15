using System.ComponentModel.DataAnnotations;

namespace PartSystemApi.Models
{
    public class Part
    {
        [Key]
        public int Number { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public float Weight { get; set; } = 2.00f;
        public string PictureUrl { get; set; } = "http://blitz.cs.niu.edu/pics/any.jpg";
    }
}
