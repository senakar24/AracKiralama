using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class LocationRepository : GenericRepository<Location>  // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) Location tablosu için miras al
    {
        public LocationRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }
    }
}
