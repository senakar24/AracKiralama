namespace AracKiralama.ViewModels                               // Bu dosya AracKiralama.ViewModels grubuna (klasörüne) ait
{
    // AJAX isteklerine JSON olarak döndürdüğümüz cevap
    public class ResultModel                                    // ResultModel adında bir sınıf (kalıp) tanımlıyorum
    {
        public bool Status { get; set; }                        // Durum (Beklemede, Onaylandı, Tamamlandı, İptal)
        public string Message { get; set; } = "";               // Kullanıcıya gösterilecek mesaj
        public int Days { get; set; }                           // Kaç gün kiralanıyor
        public decimal TotalPrice { get; set; }                 // Toplam kira ücreti
    }
}
