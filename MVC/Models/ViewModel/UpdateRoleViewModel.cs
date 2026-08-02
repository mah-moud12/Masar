using System.ComponentModel.DataAnnotations;

namespace MVC.Models.ViewModel
{
    public class UpdateRoleViewModel
    {
        [Required(ErrorMessage ="Id Is Required")]
        public string RoleId { get; set; } = default!;
        [Required(ErrorMessage ="Name Is Required")]
        public string Name { get; set; } = default!;
        public bool IsSelected { get; set; }
    }
}
