using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace PartSystem.DTOs
{
    public class PurchaseableDto
    {
        [Display(Name = "Part")]
        [Required(ErrorMessage = "Part Number is Required.")]
        public int PartNum { get; set; }

        [AllowNull]
        [Range(0, int.MaxValue, ErrorMessage = "Threshold must be greater than zero.")]
        public int Threshold { get; set; } = 0;
    }
}
