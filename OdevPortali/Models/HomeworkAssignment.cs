namespace OdevPortali.Models
{
    /// <summary>
    /// Bir ödevin bir öğrenciye atanmasını (dağıtımını) ve öğrencinin teslim/değerlendirme durumunu tutar.
    /// Status: 0 = Bekliyor, 1 = Teslim Edildi, 2 = Değerlendirildi, 3 = Teslim Edilmedi
    /// </summary>
    public class HomeworkAssignment : BaseEntity
    {
        public int HomeworkId { get; set; }
        public Homework Homework { get; set; } = null!;

        public int StudentId { get; set; }
        public User Student { get; set; } = null!;

        public int Status { get; set; }
        public string? SubmissionNote { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? Score { get; set; }
        public string? Feedback { get; set; }
    }
}
