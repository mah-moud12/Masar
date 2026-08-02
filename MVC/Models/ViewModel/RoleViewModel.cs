using System.ComponentModel.DataAnnotations;

namespace MVC.Models.ViewModel
{
    public class RoleViewModel
    {
        [Required(ErrorMessage = "Name Is Required")]
        [StringLength(256, ErrorMessage = "Name cannot exceed 256 characters")]
        public string Name { get; set; } = default!;

    }
}
