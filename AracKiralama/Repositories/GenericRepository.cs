using System.Linq.Expressions;                                  // Where(...) içine yazılan koşul tipi (Expression) buradan gelir
using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    // Repository deseni: Veritabanı işlemlerini (ekle, sil, güncelle, listele)
    // tek bir yerde topluyoruz. <T> sayesinde her tablo için aynı kodu kullanırız.
    public class GenericRepository<T> where T : class           // <T> = herhangi bir tablo. GenericRepository<Car> denince T = Car olur
    {
        public readonly AppDbContext _context;                  // Veritabanı köprüsü (alt sınıflar da kullanabilsin diye public)
        private readonly DbSet<T> _dbSet;                       // Üzerinde çalışılan tablo (Cars, Brands...)

        public GenericRepository(AppDbContext context)          // Yapıcı metot: AppDbContext'i ASP.NET kendisi verir
        {
            _context = context;                                 // ASP.NET'in verdiği nesneyi değişkende sakla
            _dbSet = _context.Set<T>();                         // T hangi tabloysa onu seç
        }

        public async Task<List<T>> GetAllAsync()                // TÜMÜNÜ LİSTELE
        {
            return await _dbSet.ToListAsync();                  // Tablodaki bütün satırları liste olarak getir (SELECT * FROM ...)
        }

        public async Task<T?> GetByIdAsync(int id)              // ID İLE TEK KAYIT GETİR. T? = bulamazsa null döner
        {
            return await _dbSet.FindAsync(id);                  // Id'si eşleşen kaydı bul
        }

        public async Task AddAsync(T entity)                    // EKLE
        {
            await _dbSet.AddAsync(entity);                      // Yeni kaydı eklenecekler listesine koy
            await _context.SaveChangesAsync();                  // KAYDET: değişiklik asıl burada veritabanına gider
        }

        public async Task UpdateAsync(T entity)                 // GÜNCELLE
        {
            _dbSet.Update(entity);                              // Bu kaydın değiştiğini işaretle
            await _context.SaveChangesAsync();                  // KAYDET: değişiklik asıl burada veritabanına gider
        }

        public async Task DeleteAsync(int id)                   // SİL
        {
            var entity = await _dbSet.FindAsync(id);            // Önce silinecek kaydı bul
            if (entity != null)                                 // Gerçekten varsa
            {
                _dbSet.Remove(entity);                          // Silinecek olarak işaretle
                await _context.SaveChangesAsync();              // KAYDET: değişiklik asıl burada veritabanına gider
            }
        }

        public IQueryable<T> Where(Expression<Func<T, bool>> expression)  // FİLTRELE: koşula uyan kayıtları getirir. Örnek: Where(u => u.UserName == "ahmet")
        {
            return _dbSet.Where(expression);                    // Koşulu tabloya uygula
        }
    }
}
