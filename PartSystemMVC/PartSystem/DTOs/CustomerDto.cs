using System.ComponentModel.DataAnnotations;

namespace PartSystem.DTOs
{
    public class CustomerDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Street { get; set; }

        [Required]
        public string Contact { get; set; }
    }
}
