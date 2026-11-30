namespace AracKiralama.Helpers                                  // Bu dosya AracKiralama.Helpers grubuna (klasörüne) ait
{
    // Formdan gelen fotoğrafı wwwroot altındaki bir klasöre benzersiz bir adla kaydeder.
    public static class FileHelper                              // static: nesne oluşturmadan FileHelper.SavePhoto(...) diye çağrılır
    {
        public static string SavePhoto(IFormFile file, string webRootPath, string folderName)  // Formdan gelen dosyayı (IFormFile) wwwroot altındaki klasöre kaydeder
        {
            // Aynı isimde dosya çakışmasın diye Guid ile yeni bir ad üretiyoruz
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);  // Benzersiz rastgele isim üret + orijinal uzantıyı (.jpg) ekle. Aynı isimli dosyalar birbirini ezmesin
            var folder = Path.Combine(webRootPath, folderName);  // Kaydedilecek klasör: wwwroot/carPhotos gibi
            Directory.CreateDirectory(folder);                  // Klasör yoksa oluştur

            var fullPath = Path.Combine(folder, fileName);      // Dosyanın tam yolu: wwwroot/carPhotos/abc123.jpg
            using var stream = new FileStream(fullPath, FileMode.Create);  // Diskte yeni boş bir dosya aç
            file.CopyTo(stream);                                // Yüklenen dosyayı içine kopyala

            return fileName;                                    // Dosya adını geri ver (veritabanına PhotoUrl olarak yazılacak)
        }
    }
}
