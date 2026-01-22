namespace Steak_House.Areas.Admin.ViewModels.AccountVM
{
    public class RegisterVM
    {
        public string Name { get; set; }          
        public string Email { get; set; }
        public string Surname { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class LoginVM
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
