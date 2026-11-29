using System.ComponentModel.DataAnnotations;

namespace OdevPortali.ViewModels
{
    public class HomeworkModel : BaseModel
    {
        [Display(Name = "Ders")]
        [Range(1, int.MaxValue, ErrorMessage = "Ders Seçiniz!")]
        public int CourseId { get; set; }

        public string? CourseName { get; set; }

        [Display(Name = "Ödev Başlığı")]
        [Required(ErrorMessage = "Ödev Başlığı Giriniz!")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir!")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Giriniz!")]
        public string Description { get; set; }

        [Display(Name = "Son Teslim Tarihi")]
        [Required(ErrorMessage = "Son Teslim Tarihi Giriniz!")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Atanan Öğrenci")]
        public int AssignmentCount { get; set; }
    }
}
