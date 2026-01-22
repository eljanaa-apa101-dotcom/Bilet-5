using Microsoft.AspNetCore.Identity;

namespace Steak_House.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}