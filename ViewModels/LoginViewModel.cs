using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Email is required!")]
        [EmailAddress(ErrorMessage ="Email is not valid!")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Password is required!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
