using System.ComponentModel.DataAnnotations;
using Steak_House.Models;

namespace Steak_House.ViewModel
{
    public class LoginVM
    {
        [Required]
        public string UsernameOrEmail { get; set; }
        [Required]
        public string Password { get; set; }
        public AppUser Email { get; internal set; }
        public bool RememberMe { get; internal set; }
    }
}