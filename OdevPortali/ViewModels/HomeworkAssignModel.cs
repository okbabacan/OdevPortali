namespace OdevPortali.ViewModels
{
    public class StudentCheckModel
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public bool AlreadyAssigned { get; set; }
    }

    public class HomeworkAssignModel
    {
        public int HomeworkId { get; set; }
        public string? HomeworkTitle { get; set; }
        public string? CourseName { get; set; }
        public DateTime DueDate { get; set; }
        public List<StudentCheckModel> Students { get; set; } = new();
    }
}
