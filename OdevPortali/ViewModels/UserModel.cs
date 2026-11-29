using System.ComponentModel.DataAnnotations;

namespace OdevPortali.ViewModels
{
    public class UserModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir!")]
        public string? UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        public string Email { get; set; }

        public string? Password { get; set; }

        [Display(Name = "Rol")]
        [Required(ErrorMessage = "Rol Seçiniz!")]
        public string Role { get; set; }

        public string? PhotoUrl { get; set; }
    }
}
