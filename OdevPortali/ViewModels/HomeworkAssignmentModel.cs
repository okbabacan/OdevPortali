namespace OdevPortali.ViewModels
{
    /// <summary>AJAX ile listelenen/güncellenen ödev atama (teslim) kaydı.</summary>
    public class HomeworkAssignmentModel
    {
        public int Id { get; set; }
        public int HomeworkId { get; set; }
        public string? HomeworkTitle { get; set; }
        public string? CourseName { get; set; }
        public DateTime DueDate { get; set; }
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public int Status { get; set; }
        public string? SubmissionNote { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int? Score { get; set; }
        public string? Feedback { get; set; }
    }
}
