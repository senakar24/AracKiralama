namespace AracKiralama.Models
{
    public class Location : BaseEntity
    {
        public string Name { get; set; } = "";
        public string City { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}
