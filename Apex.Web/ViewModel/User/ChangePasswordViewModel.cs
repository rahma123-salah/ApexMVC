using System.ComponentModel.DataAnnotations;

namespace Apex.Web.ViewModel.User
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Required Field")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Required Field")]
        [DataType(DataType.Password)]
        [StringLength(64, ErrorMessage = "Must be between 3 and 64 characters", MinimumLength = 3)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Required Field")]
        [DataType(DataType.Password)]
        [StringLength(64, ErrorMessage = "Must be between 3 and 64 characters", MinimumLength = 3)]
        [Compare(nameof(NewPassword), ErrorMessage = "The new passwords are not the same")]
        public string NewPasswordAgain { get; set; }
    }
}

