namespace OdevPortali.ViewModels
{
    /// <summary>
    /// Öğretmenin/yöneticinin öğrenci listesinde gördüğü özet bilgiler.
    /// İstatistikler öğretmen için yalnızca kendi derslerinden hesaplanır.
    /// </summary>
    public class StudentSummaryModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = "no-img.png";
        public bool IsActive { get; set; }

        public int AssignedCount { get; set; }   // Atanan ödev
        public int PendingCount { get; set; }    // Teslim bekleyen (Status = 0)
        public int SubmittedCount { get; set; }  // Teslim edilen, puanlanmamış (Status = 1)
        public int GradedCount { get; set; }     // Değerlendirilen (Status = 2)
        public double? AverageScore { get; set; }
    }

    /// <summary>Öğrenci detay sayfası: öğrenci bilgisi + ödevleri.</summary>
    public class StudentDetailModel
    {
        public StudentSummaryModel Student { get; set; } = new();
        public List<HomeworkAssignmentModel> Assignments { get; set; } = new();
    }
}
