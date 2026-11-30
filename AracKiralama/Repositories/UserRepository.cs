using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class UserRepository : GenericRepository<User>       // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) User tablosu için miras al
    {
        public UserRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }
    }
}
