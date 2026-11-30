using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using AracKiralama.ViewModels;                                  // ViewModels klasöründeki sınıfları kullanacağım
using AutoMapper;                                               // AutoMapper paketini kullanacağım

namespace AracKiralama.Mapping                                  // Bu dosya AracKiralama.Mapping grubuna (klasörüne) ait
{
    // AutoMapper: Entity -> ViewModel dönüşümünde aynı isimli alanları otomatik kopyalar.
    // (Car.Brand.Name -> CarModel.BrandName gibi alanları da kendisi doldurur.)
    public class MapProfile : Profile                           // Profile'dan kalıtım: AutoMapper bu dosyayı kendisi bulur
    {
        public MapProfile()                                     // Yapıcı metot: dönüşüm kuralları burada yazılır
        {
            CreateMap<Brand, BrandModel>();                     // Brand nesnesini BrandModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
            CreateMap<Category, CategoryModel>();               // Category nesnesini CategoryModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
            CreateMap<Location, LocationModel>();               // Location nesnesini LocationModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
            CreateMap<Employee, EmployeeModel>();               // Employee nesnesini EmployeeModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
            CreateMap<Car, CarModel>();                         // Car nesnesini CarModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
            CreateMap<Rental, RentalModel>();                   // Rental nesnesini RentalModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
            CreateMap<User, UserModel>();                       // User nesnesini UserModel'e çevirebilirsin: aynı isimli alanları otomatik kopyala
        }
    }
}
