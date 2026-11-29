using OdevPortali.Models;

namespace OdevPortali.Repositories
{
    public class HomeworkAssignmentRepository : GenericRepository<HomeworkAssignment>
    {
        public HomeworkAssignmentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
