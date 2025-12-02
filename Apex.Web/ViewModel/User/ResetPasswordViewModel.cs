using System.ComponentModel.DataAnnotations;

namespace Apex.Web.ViewModel.User
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "يجب ادخال بريد الكترونى")]
        [EmailAddress(ErrorMessage = "يجب ادخال بريد الكترونى صحيح")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "يجب ادخال كلمة المرور")]
        [StringLength(100, ErrorMessage = "يجب الا تقل كلمة المرور عن 6 ارقام", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "كلمة المرور لا تطابق تأكيد كلمة المرور")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "من فضلك ادخل البريد الاكترونى")]
        [EmailAddress(ErrorMessage = "من فضلك ادخل بريد الكترونى صحيح")]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
