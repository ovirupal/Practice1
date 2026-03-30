using Microsoft.AspNetCore.Identity;

namespace Practice1.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string City { get; set; }
    }
}
