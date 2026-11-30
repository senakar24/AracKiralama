using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class CategoryRepository : GenericRepository<Category>  // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) Category tablosu için miras al
    {
        public CategoryRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }
    }
}
