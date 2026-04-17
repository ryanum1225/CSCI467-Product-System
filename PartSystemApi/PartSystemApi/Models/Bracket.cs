using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace PartSystemApi.Models
{
    [PrimaryKey(nameof(MinimumWeight))]
    public class Bracket
    {
        public float MinimumWeight { get; set; }
        [AllowNull]
        public float MaximumWeight { get; set; }
        public decimal Fee { get; set; } = 0.00M;
    }
}
