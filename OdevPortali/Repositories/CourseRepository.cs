using OdevPortali.Models;

namespace OdevPortali.Repositories
{
    public class CourseRepository : GenericRepository<Course>
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }
    }
}
