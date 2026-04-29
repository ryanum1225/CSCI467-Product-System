using PartSystem.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PartSystem.Data
{
    // This class extends ValidationAttribute and checks to make sure that the MaxWeight of a bracket is greater than the
    // MinWeight of a bracket.
    public class CompareWeightBracketsVal : ValidationAttribute
    {
        public CompareWeightBracketsVal() { }
        public string GetErrorMessage() => $"MaxWeight must be greater than MinWeight";

        protected override ValidationResult? IsValid(
        object? value, ValidationContext validationContext)
        {
            var bracket = (BracketDto)validationContext.ObjectInstance;
            var maxWeight = (float)value;

            if (maxWeight < bracket.MinWeight)
            {
                return new ValidationResult(GetErrorMessage());
            }

            return ValidationResult.Success;
        }
    }
}
