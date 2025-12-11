using System.ComponentModel.DataAnnotations;

namespace Day_3___Authentication.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name Required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email Required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password Required")]
        [StringLength(40, MinimumLength = 8, ErrorMessage ="The {0} must be at {2} and at max {1} characther")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage ="Password do not match")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
