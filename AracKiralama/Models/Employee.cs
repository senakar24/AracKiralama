using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralama.Models
{
    public class Employee : BaseEntity
    {
        public string FullName { get; set; } = "";
        public string Position { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime HireDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        public int LocationId { get; set; }
        public Location? Location { get; set; }

        public int? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
