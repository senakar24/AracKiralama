using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class CarRepository : GenericRepository<Car>         // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) Car tablosu için miras al
    {
        public CarRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }

        // Araçları marka ve kategori bilgisiyle birlikte getirir (Include = SQL'deki JOIN)
        public async Task<List<Car>> GetAllWithDetailsAsync()   // Bütün araçları marka ve kategori bilgisiyle getirir
        {
            return await _context.Cars                          // Cars tablosundan
                .Include(c => c.Brand)                          // markasını da getir (Include = JOIN). Yoksa car.Brand boş kalır
                .Include(c => c.Category)                       // kategorisini de getir
                .OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model)  // Önce marka adına, sonra model adına göre sırala
                .ToListAsync();                                 // Liste olarak ver
        }

        // Tek bir aracı marka ve kategori bilgisiyle getirir
        public async Task<Car?> GetWithDetailsAsync(int id)     // Tek aracı marka ve kategorisiyle getirir
        {
            return await _context.Cars                          // Cars tablosundan
                .Include(c => c.Brand)                          // markasını da getir (Include = JOIN). Yoksa car.Brand boş kalır
                .Include(c => c.Category)                       // kategorisini de getir
                .FirstOrDefaultAsync(c => c.Id == id);          // Id'si eşleşen ilk aracı getir (yoksa null)
        }
    }
}
