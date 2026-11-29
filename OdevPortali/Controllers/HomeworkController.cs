using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OdevPortali.Helpers;
using OdevPortali.Models;
using OdevPortali.Repositories;
using OdevPortali.ViewModels;

namespace OdevPortali.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class HomeworkController : Controller
    {
        private readonly HomeworkRepository _homeworkRepository;
        private readonly CourseRepository _courseRepository;
        private readonly UserRepository _userRepository;
        private readonly HomeworkAssignmentRepository _assignmentRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        public HomeworkController(HomeworkRepository homeworkRepository, CourseRepository courseRepository,
            UserRepository userRepository, HomeworkAssignmentRepository assignmentRepository,
            IMapper mapper, INotyfService notify)
        {
            _homeworkRepository = homeworkRepository;
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _assignmentRepository = assignmentRepository;
            _mapper = mapper;
            _notify = notify;
        }

        // Öğretmen yalnızca kendisine atanmış derslerle çalışabilir; yönetici tüm dersleri görür
        private IQueryable<Course> AllowedCourses()
        {
            var query = _courseRepository.Query();
            if (User.IsTeacherOnly())
            {
                var userId = User.GetUserId();
                query = query.Where(c => c.TeacherId == userId);
            }
            return query;
        }

        private IQueryable<Homework> AllowedHomeworks()
        {
            var query = _homeworkRepository.Query();
            if (User.IsTeacherOnly())
            {
                var userId = User.GetUserId();
                query = query.Where(h => h.Course.TeacherId == userId);
            }
            return query;
        }

        private Task<bool> CanUseCourse(int courseId) => AllowedCourses().AnyAsync(c => c.Id == courseId);
        private Task<bool> CanUseHomework(int homeworkId) => AllowedHomeworks().AnyAsync(h => h.Id == homeworkId);

        private async Task FillCourses()
        {
            var courses = await AllowedCourses().OrderBy(c => c.Name).ToListAsync();
            ViewBag.Courses = courses.Select(c => new SelectListItem
            {
                Text = c.Code + " - " + c.Name,
                Value = c.Id.ToString()
            }).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var homeworks = await AllowedHomeworks()
                .Include(h => h.Course)
                .Include(h => h.Assignments)
                .OrderByDescending(h => h.DueDate)
                .ToListAsync();
            return View(_mapper.Map<List<HomeworkModel>>(homeworks));
        }

        public async Task<IActionResult> Add()
        {
            await FillCourses();
            return View(new HomeworkModel { IsActive = true, DueDate = DateTime.Today.AddDays(7) });
        }

        [HttpPost]
        public async Task<IActionResult> Add(HomeworkModel model)
        {
            if (model.DueDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(model.DueDate), "Son teslim tarihi geçmiş bir tarih olamaz!");
            }
            if (!ModelState.IsValid)
            {
                await FillCourses();
                return View(model);
            }
            if (!await CanUseCourse(model.CourseId))
            {
                _notify.Error("Seçilen ders bulunamadı veya bu derse yetkiniz yok!");
                await FillCourses();
                return View(model);
            }

            var homework = new Homework
            {
                CourseId = model.CourseId,
                Title = model.Title.Trim(),
                Description = model.Description,
                DueDate = model.DueDate.Date,
                IsActive = model.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            await _homeworkRepository.AddAsync(homework);
            _notify.Success("Ödev Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var homework = await AllowedHomeworks().FirstOrDefaultAsync(h => h.Id == id);
            if (homework == null) return NotFound();
            await FillCourses();
            return View(_mapper.Map<HomeworkModel>(homework));
        }

        [HttpPost]
        public async Task<IActionResult> Update(HomeworkModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillCourses();
                return View(model);
            }

            var homework = await AllowedHomeworks().FirstOrDefaultAsync(h => h.Id == model.Id);
            if (homework == null) return NotFound();

            if (!await CanUseCourse(model.CourseId))
            {
                _notify.Error("Seçilen ders bulunamadı veya bu derse yetkiniz yok!");
                await FillCourses();
                return View(model);
            }

            homework.CourseId = model.CourseId;
            homework.Title = model.Title.Trim();
            homework.Description = model.Description;
            homework.DueDate = model.DueDate.Date;
            homework.IsActive = model.IsActive;
            homework.Updated = DateTime.Now;
            await _homeworkRepository.UpdateAsync(homework);
            _notify.Success("Ödev Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var homework = await AllowedHomeworks()
                .Include(h => h.Course)
                .Include(h => h.Assignments)
                .FirstOrDefaultAsync(h => h.Id == id);
            if (homework == null) return NotFound();
            return View(_mapper.Map<HomeworkModel>(homework));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(HomeworkModel model)
        {
            if (!await CanUseHomework(model.Id)) return NotFound();
            await _homeworkRepository.DeleteAsync(model.Id);
            _notify.Success("Ödev ve öğrenci atamaları silindi.");
            return RedirectToAction("Index");
        }

        // ---- Ödev Dağıtımı: ödevi seçilen öğrencilere ata ----

        public async Task<IActionResult> Assign(int id)
        {
            var homework = await AllowedHomeworks()
                .Include(h => h.Course)
                .FirstOrDefaultAsync(h => h.Id == id);
            if (homework == null) return NotFound();

            var assignedIds = await _assignmentRepository.Where(a => a.HomeworkId == id)
                .Select(a => a.StudentId)
                .ToListAsync();

            var students = await _userRepository.Where(u => u.Role == "Student" && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var model = new HomeworkAssignModel
            {
                HomeworkId = homework.Id,
                HomeworkTitle = homework.Title,
                CourseName = homework.Course.Name,
                DueDate = homework.DueDate,
                Students = students.Select(s => new StudentCheckModel
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    UserName = s.UserName,
                    AlreadyAssigned = assignedIds.Contains(s.Id)
                }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Assign(int homeworkId, List<int> studentIds)
        {
            var homework = await AllowedHomeworks().FirstOrDefaultAsync(h => h.Id == homeworkId);
            if (homework == null) return NotFound();

            studentIds ??= new List<int>();
            if (studentIds.Count == 0)
            {
                _notify.Warning("En az bir öğrenci seçiniz!");
                return RedirectToAction("Assign", new { id = homeworkId });
            }

            var alreadyAssigned = await _assignmentRepository.Where(a => a.HomeworkId == homeworkId)
                .Select(a => a.StudentId)
                .ToListAsync();

            // Yalnızca gerçekten öğrenci olan ve henüz atanmamış kullanıcılara ata
            var validStudentIds = await _userRepository
                .Where(u => u.Role == "Student" && u.IsActive && studentIds.Contains(u.Id))
                .Select(u => u.Id)
                .ToListAsync();

            var newAssignments = validStudentIds
                .Where(sid => !alreadyAssigned.Contains(sid))
                .Select(sid => new HomeworkAssignment
                {
                    HomeworkId = homeworkId,
                    StudentId = sid,
                    Status = 0,
                    IsActive = true,
                    Created = DateTime.Now,
                    Updated = DateTime.Now
                })
                .ToList();

            if (newAssignments.Count == 0)
            {
                _notify.Information("Seçilen öğrencilere ödev zaten atanmış.");
                return RedirectToAction("Assign", new { id = homeworkId });
            }

            await _assignmentRepository.AddRangeAsync(newAssignments);
            _notify.Success(newAssignments.Count + " öğrenciye ödev atandı.");
            return RedirectToAction("Index");
        }
    }
}
