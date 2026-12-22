using Microsoft.AspNetCore.Identity;

namespace AracKiralama.Models
{
    public class AppUser : IdentityUser<int>
    {
        public string FullName { get; set; } = "";
        public string TcNo { get; set; } = "";
        public string LicenseNo { get; set; } = "";
        public string PhotoUrl { get; set; } = "no-img.png";
        public bool IsActive { get; set; } = true;
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }

        public List<Rental>? Rentals { get; set; }
    }
}
