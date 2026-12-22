namespace AracKiralama.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }

        public List<Car>? Cars { get; set; }
    }
}
