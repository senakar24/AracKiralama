using Microsoft.AspNetCore.Identity;

namespace AracKiralama.Models
{
    public class AppRole : IdentityRole<int>
    {
        public string? Description { get; set; }
    }
}
