using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevPortali.Helpers;
using OdevPortali.Models;
using OdevPortali.Repositories;
using OdevPortali.ViewModels;

namespace OdevPortali.Controllers
{
    /// <summary>
    /// Öğretmen ve yöneticinin öğrencileri ve ödev durumlarını görüntülediği sayfa (salt okunur).
    /// Öğrenci ekleme/düzenleme/silme yalnızca yöneticinin Kullanıcılar sayfasındadır.
    /// </summary>
    [Authorize(Roles = "Admin,Teacher")]
    public class StudentController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly HomeworkAssignmentRepository _assignmentRepository;

        public StudentController(UserRepository userRepository, HomeworkAssignmentRepository assignmentRepository)
        {
            _userRepository = userRepository;
            _assignmentRepository = assignmentRepository;
        }

        // Öğretmen yalnızca kendi derslerine ait ödev atamalarını görür; yönetici hepsini görür
        private IQueryable<HomeworkAssignment> AllowedAssignments()
        {
            var query = _assignmentRepository.Query();
            if (User.IsTeacherOnly())
            {
                var userId = User.GetUserId();
                query = query.Where(a => a.Homework.Course.TeacherId == userId);
            }
            return query;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var studentQuery = _userRepository.Where(u => u.Role == "Student");

            // Öğretmen pasif öğrencileri görmez
            if (User.IsTeacherOnly())
            {
                studentQuery = studentQuery.Where(u => u.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                studentQuery = studentQuery.Where(u => u.FullName.Contains(term) || u.UserName.Contains(term) || u.Email.Contains(term));
            }

            var students = await studentQuery.OrderBy(u => u.FullName).ToListAsync();

            // Öğrenci başına ödev istatistikleri (tek sorguda gruplanarak)
            var stats = await AllowedAssignments()
                .GroupBy(a => a.StudentId)
                .Select(g => new
                {
                    StudentId = g.Key,
                    Assigned = g.Count(),
                    Pending = g.Count(a => a.Status == 0),
                    Submitted = g.Count(a => a.Status == 1),
                    Graded = g.Count(a => a.Status == 2),
                    Average = g.Where(a => a.Score != null).Average(a => (double?)a.Score)
                })
                .ToDictionaryAsync(x => x.StudentId);

            var model = students.Select(s =>
            {
                stats.TryGetValue(s.Id, out var st);
                return new StudentSummaryModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    UserName = s.UserName,
                    Email = s.Email,
                    PhotoUrl = s.PhotoUrl ?? "no-img.png",
                    IsActive = s.IsActive,
                    AssignedCount = st?.Assigned ?? 0,
                    PendingCount = st?.Pending ?? 0,
                    SubmittedCount = st?.Submitted ?? 0,
                    GradedCount = st?.Graded ?? 0,
                    AverageScore = st?.Average
                };
            }).ToList();

            ViewBag.Search = search;
            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var student = await _userRepository.Where(u => u.Id == id && u.Role == "Student").FirstOrDefaultAsync();
            if (student == null) return NotFound();
            if (User.IsTeacherOnly() && !student.IsActive) return NotFound();

            var assignments = await AllowedAssignments()
                .Where(a => a.StudentId == id)
                .OrderByDescending(a => a.Homework.DueDate)
                .Select(a => new HomeworkAssignmentModel
                {
                    Id = a.Id,
                    HomeworkId = a.HomeworkId,
                    HomeworkTitle = a.Homework.Title,
                    CourseName = a.Homework.Course.Name,
                    DueDate = a.Homework.DueDate,
                    StudentId = a.StudentId,
                    StudentName = a.Student.FullName,
                    Status = a.Status,
                    SubmissionNote = a.SubmissionNote,
                    SubmittedDate = a.SubmittedDate,
                    Score = a.Score,
                    Feedback = a.Feedback
                })
                .ToListAsync();

            var scores = assignments.Where(a => a.Score.HasValue).Select(a => (double)a.Score!.Value).ToList();

            var model = new StudentDetailModel
            {
                Student = new StudentSummaryModel
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    UserName = student.UserName,
                    Email = student.Email,
                    PhotoUrl = student.PhotoUrl ?? "no-img.png",
                    IsActive = student.IsActive,
                    AssignedCount = assignments.Count,
                    PendingCount = assignments.Count(a => a.Status == 0),
                    SubmittedCount = assignments.Count(a => a.Status == 1),
                    GradedCount = assignments.Count(a => a.Status == 2),
                    AverageScore = scores.Count > 0 ? scores.Average() : null
                },
                Assignments = assignments
            };

            return View(model);
        }
    }
}
