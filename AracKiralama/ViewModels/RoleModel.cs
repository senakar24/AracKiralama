using System.ComponentModel.DataAnnotations;

namespace AracKiralama.ViewModels
{
    public class RoleModel
    {
        public int Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Rol adında sadece İngilizce harf kullanınız (boşluk ve Türkçe karakter olmadan)!")]
        public string Name { get; set; } = "";

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Kullanıcı Sayısı")]
        public int UserCount { get; set; }

        public bool IsSystemRole => Name == "Admin" || Name == "Calisan" || Name == "Uye";
    }

    public class UserRolesModel
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public List<RoleCheckModel> Roles { get; set; } = new();
    }

    public class RoleCheckModel
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public bool Selected { get; set; }
    }
}
