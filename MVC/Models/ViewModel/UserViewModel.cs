namespace MVC.Models.ViewModel
{
    public class UserViewModel
    {
        public string Id { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public List<string> Roles { get; set; }= new List<string>();
    }
}
