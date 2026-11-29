namespace OdevPortali.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }

        public List<Homework> Homeworks { get; set; } = new();
    }
}
