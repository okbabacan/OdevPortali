namespace OdevPortali.Models
{
    public class Homework : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public List<HomeworkAssignment> Assignments { get; set; } = new();
    }
}
