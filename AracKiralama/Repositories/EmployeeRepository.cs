using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class EmployeeRepository : GenericRepository<Employee>  // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) Employee tablosu için miras al
    {
        public EmployeeRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }

        // Çalışanları çalıştıkları şube bilgisiyle birlikte getirir
        public async Task<List<Employee>> GetAllWithLocationAsync()  // Bütün çalışanları şube bilgisiyle getirir
        {
            return await _context.Employees                     // Employees tablosundan
                .Include(e => e.Location)                       // şubesini de getir
                .OrderBy(e => e.LocationId).ThenBy(e => e.FullName)  // Önce şubeye, sonra ada göre sırala
                .ToListAsync();                                 // Liste olarak ver
        }
    }
}
