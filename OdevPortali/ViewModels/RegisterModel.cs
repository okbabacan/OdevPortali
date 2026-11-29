using System.ComponentModel.DataAnnotations;

namespace OdevPortali.ViewModels
{
    public class RegisterModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir!")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-Posta Giriniz!")]
        [StringLength(100, ErrorMessage = "E-Posta en fazla 100 karakter olabilir!")]
        public string Email { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Parola en az 6 karakter olmalıdır!")]
        public string Password { get; set; }

        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parola Tekrar Giriniz!")]
        [Compare("Password", ErrorMessage = "Parolalar uyuşmuyor!")]
        public string PasswordConfirm { get; set; }

        // Yalnızca yönetici kullanıcı eklerken kullanılır; dışarıdan kayıt olanlar her zaman Öğrenci olur
        [Display(Name = "Rol")]
        public string Role { get; set; } = "Student";

        [Display(Name = "Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }
    }
}
