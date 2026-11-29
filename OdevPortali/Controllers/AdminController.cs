using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevPortali.Repositories;
using OdevPortali.ViewModels;

namespace OdevPortali.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class AdminController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly HomeworkRepository _homeworkRepository;
        private readonly HomeworkAssignmentRepository _assignmentRepository;
        private readonly UserRepository _userRepository;

        public AdminController(CourseRepository courseRepository, HomeworkRepository homeworkRepository,
            HomeworkAssignmentRepository assignmentRepository, UserRepository userRepository)
        {
            _courseRepository = courseRepository;
            _homeworkRepository = homeworkRepository;
            _assignmentRepository = assignmentRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardModel
            {
                CourseCount = await _courseRepository.Query().CountAsync(),
                HomeworkCount = await _homeworkRepository.Query().CountAsync(),
                StudentCount = await _userRepository.Where(u => u.Role == "Student").CountAsync(),
                AssignmentCount = await _assignmentRepository.Query().CountAsync(),
                PendingCount = await _assignmentRepository.Where(a => a.Status == 0).CountAsync(),
                WaitingCount = await _assignmentRepository.Where(a => a.Status == 1).CountAsync()
            };

            model.WaitingList = await _assignmentRepository.Where(a => a.Status == 1)
                .OrderByDescending(a => a.SubmittedDate)
                .Take(5)
                .Select(a => new HomeworkAssignmentModel
                {
                    Id = a.Id,
                    HomeworkId = a.HomeworkId,
                    HomeworkTitle = a.Homework.Title,
                    CourseName = a.Homework.Course.Name,
                    StudentName = a.Student.FullName,
                    SubmittedDate = a.SubmittedDate
                })
                .ToListAsync();

            return View(model);
        }
    }
}
