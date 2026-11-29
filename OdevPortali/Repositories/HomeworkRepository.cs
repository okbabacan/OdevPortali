using OdevPortali.Models;

namespace OdevPortali.Repositories
{
    public class HomeworkRepository : GenericRepository<Homework>
    {
        public HomeworkRepository(AppDbContext context) : base(context)
        {
        }
    }
}
