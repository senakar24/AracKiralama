using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class BrandRepository : GenericRepository<Brand>     // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) Brand tablosu için miras al
    {
        public BrandRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }
    }
}
