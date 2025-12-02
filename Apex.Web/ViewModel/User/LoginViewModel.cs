using System.ComponentModel.DataAnnotations;

namespace Apex.Web.ViewModel.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "The Email Field is Required.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "The Password Field is Required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
