using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.ViewModels
{
    public class ShowcaseModel
    {
        public List<CarModel> Cars { get; set; } = new();

        public List<SelectListItem> Brands { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();

        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public string? Sort { get; set; }

        public int? PickupLocationId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<SelectListItem> LocationItems { get; set; } = new();
        public bool DateSearch => StartDate != null && EndDate != null;

        public List<LocationModel> Locations { get; set; } = new();

        public List<RentalModel> MyRentals { get; set; } = new();
    }
}
