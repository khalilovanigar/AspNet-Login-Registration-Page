using System.ComponentModel.DataAnnotations;

namespace LoginAndRegister.Models.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Name can't be empty")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Surname can't be empty")]
        public string? Surname { get; set; }

        [Required(ErrorMessage = "Email can't be empty")]
        [EmailAddress(ErrorMessage = "Email format is not true")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password can't be empty")]
        [MinLength(6, ErrorMessage = "Password must be min 6 characters")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Password can't be repeated")]
        [Compare("Password", ErrorMessage = "Passwords are not same")]
        public string? ConfirmPassword { get; set; }
    }
}
