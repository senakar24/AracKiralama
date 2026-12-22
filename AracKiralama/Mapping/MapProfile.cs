using AracKiralama.Models;
using AracKiralama.ViewModels;
using AutoMapper;

namespace AracKiralama.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Brand, BrandModel>();
            CreateMap<Category, CategoryModel>();
            CreateMap<Location, LocationModel>();
            CreateMap<Employee, EmployeeModel>();

            CreateMap<Car, CarModel>()
                .ForMember(d => d.AvgRating, o => o.MapFrom(s => s.Reviews != null && s.Reviews.Any(v => v.IsActive) ? s.Reviews.Where(v => v.IsActive).Average(v => v.Rating) : 0))
                .ForMember(d => d.ReviewCount, o => o.MapFrom(s => s.Reviews != null ? s.Reviews.Count(v => v.IsActive) : 0));
            CreateMap<Rental, RentalModel>()
                .ForMember(d => d.HasReview, o => o.MapFrom(s => s.Review != null));

            CreateMap<AppUser, UserModel>()
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.Roles, o => o.Ignore());

            CreateMap<AppRole, RoleModel>()
                .ForMember(d => d.UserCount, o => o.Ignore());
        }
    }
}
