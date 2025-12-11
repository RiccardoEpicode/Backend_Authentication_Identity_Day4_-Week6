using System.ComponentModel.DataAnnotations;

namespace Day_3___Authentication.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Email Required")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
