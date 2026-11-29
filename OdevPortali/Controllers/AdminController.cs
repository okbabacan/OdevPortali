using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevPortali.Helpers;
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
            var courses = _courseRepository.Query();
            var homeworks = _homeworkRepository.Query();
            var assignments = _assignmentRepository.Query();

            // Öğretmen panelinde yalnızca kendi derslerine ait istatistikler gösterilir
            if (User.IsTeacherOnly())
            {
                var userId = User.GetUserId();
                courses = courses.Where(c => c.TeacherId == userId);
                homeworks = homeworks.Where(h => h.Course.TeacherId == userId);
                assignments = assignments.Where(a => a.Homework.Course.TeacherId == userId);
            }

            var model = new DashboardModel
            {
                CourseCount = await courses.CountAsync(),
                HomeworkCount = await homeworks.CountAsync(),
                StudentCount = User.IsTeacherOnly()
                    ? await assignments.Select(a => a.StudentId).Distinct().CountAsync()
                    : await _userRepository.Where(u => u.Role == "Student").CountAsync(),
                TeacherCount = await _userRepository.Where(u => u.Role == "Teacher").CountAsync(),
                AssignmentCount = await assignments.CountAsync(),
                PendingCount = await assignments.Where(a => a.Status == 0).CountAsync(),
                WaitingCount = await assignments.Where(a => a.Status == 1).CountAsync()
            };

            model.WaitingList = await assignments.Where(a => a.Status == 1)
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
