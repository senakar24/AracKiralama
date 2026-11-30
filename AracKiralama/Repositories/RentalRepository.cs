using AracKiralama.Models;                                      // Models klasöründeki sınıfları (tablolar) kullanacağım
using Microsoft.EntityFrameworkCore;                            // EF Core (veritabanı aracı) buradan gelir

namespace AracKiralama.Repositories                             // Bu dosya AracKiralama.Repositories grubuna (klasörüne) ait
{
    public class RentalRepository : GenericRepository<Rental>   // GenericRepository'nin bütün metotlarını (ekle, sil, listele...) Rental tablosu için miras al
    {
        public RentalRepository(AppDbContext context) : base(context)  // Yapıcı metot: veritabanı nesnesini üst sınıfa (GenericRepository) ilet
        {
        }

        // Kiralamaları araç, marka, müşteri ve şube bilgileriyle birlikte getirir
        public async Task<List<Rental>> GetAllWithDetailsAsync()  // Bütün kiralamaları araç, müşteri ve şubelerle birlikte getirir
        {
            return await _context.Rentals                       // Rentals tablosundan
                .Include(r => r.Car).ThenInclude(c => c!.Brand)  // aracını getir, SONRA (ThenInclude) o aracın markasını da getir
                .Include(r => r.User)                           // kiralayan müşteriyi getir
                .Include(r => r.PickupLocation)                 // alış şubesini getir
                .Include(r => r.ReturnLocation)                 // iade şubesini getir
                .OrderByDescending(r => r.StartDate)            // en yeni tarih en üstte olacak şekilde sırala
                .ToListAsync();                                 // Liste olarak ver
        }

        // PROJENİN FARKI: Çakışma kontrolü
        // İki tarih aralığı çakışıyorsa: (mevcutBaşlangıç < yeniBitiş) VE (mevcutBitiş > yeniBaşlangıç)
        // İptal edilen ve tamamlanan kiralamalar aracı meşgul etmez.
        public bool IsCarAvailable(int carId, DateTime start, DateTime end, int excludeRentalId = 0)  // "Bu araç bu tarihlerde boş mu?" sorusuna true/false cevap verir
        {
            var conflict = _context.Rentals.Any(r =>            // Şu koşulların HEPSİNE uyan en az bir kiralama var mı? (Any)
                r.CarId == carId &&                             // aynı araç VE (&& = ve)
                r.Id != excludeRentalId &&                      // güncellenen kiralamanın kendisi değil VE
                r.Status != RentalStatus.Iptal &&               // iptal edilmemiş VE
                r.Status != RentalStatus.Tamamlandi &&          // tamamlanmamış VE
                r.StartDate < end &&                            // mevcut kiralama, yenisi bitmeden başlıyor VE
                r.EndDate > start);                             // mevcut kiralama, yenisi başladıktan sonra bitiyor = TARİHLER ÇAKIŞIYOR

            return !conflict;                                   // Çakışma YOKSA araç müsait (true). ! = tersi
        }

        // Gün sayısı: iade tarihi - alış tarihi (aynı gün iade = 1 gün sayılır)
        public static int CalculateDays(DateTime start, DateTime end)  // Kaç gün kiralandığını hesaplar
        {
            var days = (end.Date - start.Date).Days;            // İki tarih arasındaki gün farkı
            return days < 1 ? 1 : days;                         // 1'den küçükse 1, değilse kendisi (? : = kısa if)
        }
    }
}
