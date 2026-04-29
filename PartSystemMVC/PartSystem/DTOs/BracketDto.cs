using System.ComponentModel.DataAnnotations;
using PartSystem.Data;

namespace PartSystem.DTOs
{
    public class BracketDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Minimum Weight is required")]
        [Display(Name = "Minimum Weight")]
        [Range(0, float.MaxValue, ErrorMessage = "Minimum Weight must be a positive number")]
        public float MinWeight { get; set; }

        [Display(Name = "Maximum Weight")]
        [Range(0, float.MaxValue, ErrorMessage = "Maximum Weight must be a positive number")]
        //[CompareWeightBracketsVal()]
        public float MaxWeight { get; set; }

        [Required(ErrorMessage = "Shipping Fee is required")]
        [Range(0, float.MaxValue, ErrorMessage = "Minimum Weight must be a positive number")]
        public float Fee { get; set; }
    }
}
