namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Üye tablosu. Role alanı "Admin" ya da "Uye" olur.
    public class User : BaseEntity                              // User tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public string FullName { get; set; } = "";              // Ad soyad
        public string UserName { get; set; } = "";              // Kullanıcı adı
        public string Email { get; set; } = "";                 // E-posta adresi
        public string Phone { get; set; } = "";                 // Telefon numarası
        public string TcNo { get; set; } = "";        // TC Kimlik No (11 hane)
        public string LicenseNo { get; set; } = "";   // Ehliyet No
        public string Password { get; set; } = "";    // MD5 ile şifrelenmiş hali saklanır
        public string Role { get; set; } = "Uye";               // Rol: Admin (yönetici) ya da Uye (müşteri)
        public string PhotoUrl { get; set; } = "no-img.png";    // Fotoğraf dosyasının adı

        public List<Rental>? Rentals { get; set; }              // Bu kayda bağlı kiralamaların listesi (bire-çok ilişki) (? = boş bırakılabilir)
    }
}
