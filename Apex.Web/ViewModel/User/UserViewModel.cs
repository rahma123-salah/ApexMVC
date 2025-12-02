using Apex.Core.Infrastructure;
using System.ComponentModel.DataAnnotations;
using users = Apex.Core.Domain.Users;
namespace Apex.Web.ViewModel.User
{
    public class UserViewModel : AuditableViewModel, IMapTo<users.User>, IMapFrom<users.User>
    {
        [Required(ErrorMessage = "Required Field")]
        [Display(Name = "Email")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Required Field")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Required Field")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        public int? DocumentsAddedCount { get; set; }
        public string ImageUrl { get; set; } = "d";
        public string Language { get; set; } = "en";
        [Required(ErrorMessage = "Required Field")]
        [Display(Name = "HRID")]
        public string HRID { get; set; }

        public bool isActive { get; set; } = false;
        public bool EmailConfirmation { get; set; } = false;
        public int Id { get; set; }

    }
}
