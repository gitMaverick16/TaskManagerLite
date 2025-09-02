using Microsoft.AspNetCore.Identity;

namespace TaskManagerLite.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
