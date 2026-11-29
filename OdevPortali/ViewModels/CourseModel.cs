using System.ComponentModel.DataAnnotations;

namespace OdevPortali.ViewModels
{
    public class CourseModel : BaseModel
    {
        [Display(Name = "Ders Adı")]
        [Required(ErrorMessage = "Ders Adı Giriniz!")]
        [StringLength(150, ErrorMessage = "Ders adı en fazla 150 karakter olabilir!")]
        public string Name { get; set; }

        [Display(Name = "Ders Kodu")]
        [Required(ErrorMessage = "Ders Kodu Giriniz!")]
        [StringLength(20, ErrorMessage = "Ders kodu en fazla 20 karakter olabilir!")]
        public string Code { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Öğretim Elemanı")]
        public int? TeacherId { get; set; }

        [Display(Name = "Öğretim Elemanı")]
        public string? TeacherName { get; set; }

        [Display(Name = "Ödev Sayısı")]
        public int HomeworkCount { get; set; }
    }
}
