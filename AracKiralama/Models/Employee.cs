using System.ComponentModel.DataAnnotations.Schema;             // [Column] gibi veritabanı etiketleri buradan gelir

namespace AracKiralama.Models                                   // Bu dosya AracKiralama.Models grubuna (klasörüne) ait
{
    // Çalışan (personel) tablosu. Her çalışan bir şubede görev yapar (LocationId = yabancı anahtar).
    public class Employee : BaseEntity                          // Employee tablosu. BaseEntity'den kalıtım: Id, IsActive, Created, Updated burada da var
    {
        public string FullName { get; set; } = "";              // Ad soyad
        public string Position { get; set; } = "";   // Şube Müdürü, Satış Danışmanı, Teslim Görevlisi, Teknisyen
        public string Phone { get; set; } = "";                 // Telefon numarası
        public string Email { get; set; } = "";       // Çalışan giriş yaparken e-posta adresini kullanır
        public string Password { get; set; } = "";    // MD5 ile şifrelenmiş parola
        public DateTime HireDate { get; set; }        // İşe başlama tarihi

        [Column(TypeName = "decimal(18,2)")]                    // Veritabanında para tipi olarak sakla (virgülden sonra 2 hane)
        public decimal Salary { get; set; }                     // Maaş

        public int LocationId { get; set; }                     // Hangi şubede çalışıyor? (Locations tablosundaki Id)
        public Location? Location { get; set; }                 // O şubenin kendisi (? = boş bırakılabilir)
    }
}
