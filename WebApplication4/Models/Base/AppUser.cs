using Microsoft.AspNetCore.Identity;

namespace WebApplication4.Models
{
    public class AppUser : IdentityUser
    {
        public string Name {  get; set; }
        public string Surname {  get; set; }
    }
}
