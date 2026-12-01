using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ParcelTrack.Validation;

public class TrackingCodeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            return ValidationResult.Success; // Let [Required] handle empty

        string code = value.ToString()!;
        if (!Regex.IsMatch(code, @"^PT-\d{6}$"))
            return new ValidationResult("Tracking code must look like PT-123456");

        return ValidationResult.Success;
    }
}