using System.ComponentModel.DataAnnotations;

namespace MVC.Models.ViewModel
{
    public class UserRoleViewModel
    {
        [Display(Name = "User ID")]
        public string UserId { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public List<UpdateRoleViewModel> Roles { get; set; } = new List<UpdateRoleViewModel>();
    }
}
