using NETCore.Encrypt.Extensions;                               // NETCore.Encrypt paketinin .MD5() metodu buradan gelir

namespace AracKiralama.Helpers                                  // Bu dosya AracKiralama.Helpers grubuna (klasörüne) ait
{
    // Parolayı veritabanına açık halde yazmıyoruz.
    // Hocanın projesindeki gibi NETCore.Encrypt paketiyle:
    // parolanın sonuna "tuz" (salt) ekleyip MD5 özetini alıyoruz.
    public static class PasswordHelper                          // static: nesne oluşturmadan PasswordHelper.MD5Hash(...) diye çağrılır
    {
        public static string MD5Hash(string password, string salt)  // Parola ve tuz alır, şifreli halini (32 karakter) döndürür
        {
            var saltedPassword = password + salt;   // 123456 + ArAc.KiRa2026!
            return saltedPassword.MD5();            // NETCore.Encrypt'in MD5 metodu
        }
    }
}
