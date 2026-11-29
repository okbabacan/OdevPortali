namespace OdevPortali.ViewModels
{
    public class DashboardModel
    {
        public int CourseCount { get; set; }
        public int HomeworkCount { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public int AssignmentCount { get; set; }
        public int PendingCount { get; set; }
        public int WaitingCount { get; set; }
        public List<HomeworkAssignmentModel> WaitingList { get; set; } = new();
    }
}
