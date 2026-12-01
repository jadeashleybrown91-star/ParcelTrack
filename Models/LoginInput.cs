using System;using System.ComponentModel.DataAnnotations;

namespace ParcelTrack.Models
{
    public class LoginInput
    {
        [Required(ErrorMessage = "Give me and email")]
        [EmailAddress(ErrorMessage ="That is not a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Give me a password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
