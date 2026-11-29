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
    public class CourseController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        public CourseController(CourseRepository courseRepository, UserRepository userRepository, IMapper mapper, INotyfService notify)
        {
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _notify = notify;
        }

        // Öğretmen seçimi için aktif öğretmen listesi
        private async Task FillTeachers()
        {
            var teachers = await _userRepository.Where(u => u.Role == "Teacher" && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();
            ViewBag.Teachers = teachers.Select(t => new SelectListItem
            {
                Text = t.FullName + " (" + t.UserName + ")",
                Value = t.Id.ToString()
            }).ToList();
        }

        // Seçilen öğretmen gerçekten aktif bir öğretmen mi?
        private async Task<bool> IsValidTeacher(int? teacherId)
        {
            if (!teacherId.HasValue) return true;
            return await _userRepository.Where(u => u.Id == teacherId.Value && u.Role == "Teacher" && u.IsActive).AnyAsync();
        }

        public async Task<IActionResult> Index()
        {
            var query = _courseRepository.Query()
                .Include(c => c.Homeworks)
                .Include(c => c.Teacher)
                .AsQueryable();

            // Öğretmen yalnızca kendisine atanmış dersleri görür
            if (User.IsTeacherOnly())
            {
                var userId = User.GetUserId();
                query = query.Where(c => c.TeacherId == userId);
            }

            var courses = await query.OrderBy(c => c.Name).ToListAsync();
            return View(_mapper.Map<List<CourseModel>>(courses));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add()
        {
            await FillTeachers();
            return View(new CourseModel { IsActive = true });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(CourseModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillTeachers();
                return View(model);
            }

            var code = model.Code.Trim().ToUpperInvariant();
            if (await _courseRepository.Where(c => c.Code == code).AnyAsync())
            {
                _notify.Error("Girilen Ders Kodu Kayıtlıdır!");
                await FillTeachers();
                return View(model);
            }

            if (!await IsValidTeacher(model.TeacherId))
            {
                _notify.Error("Seçilen kullanıcı aktif bir öğretim elemanı değil!");
                await FillTeachers();
                return View(model);
            }

            var course = new Course
            {
                Name = model.Name.Trim(),
                Code = code,
                Description = model.Description,
                TeacherId = model.TeacherId,
                IsActive = model.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            await _courseRepository.AddAsync(course);
            _notify.Success("Ders Eklendi.");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return NotFound();
            await FillTeachers();
            return View(_mapper.Map<CourseModel>(course));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(CourseModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillTeachers();
                return View(model);
            }

            var course = await _courseRepository.GetByIdAsync(model.Id);
            if (course == null) return NotFound();

            var code = model.Code.Trim().ToUpperInvariant();
            if (await _courseRepository.Where(c => c.Code == code && c.Id != model.Id).AnyAsync())
            {
                _notify.Error("Girilen Ders Kodu Başka Bir Derse Aittir!");
                await FillTeachers();
                return View(model);
            }

            if (!await IsValidTeacher(model.TeacherId))
            {
                _notify.Error("Seçilen kullanıcı aktif bir öğretim elemanı değil!");
                await FillTeachers();
                return View(model);
            }

            course.Name = model.Name.Trim();
            course.Code = code;
            course.Description = model.Description;
            course.TeacherId = model.TeacherId;
            course.IsActive = model.IsActive;
            course.Updated = DateTime.Now;
            await _courseRepository.UpdateAsync(course);
            _notify.Success("Ders Güncellendi.");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseRepository.Query()
                .Include(c => c.Homeworks)
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            return View(_mapper.Map<CourseModel>(course));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(CourseModel model)
        {
            var course = await _courseRepository.Query().Include(c => c.Homeworks).FirstOrDefaultAsync(c => c.Id == model.Id);
            if (course == null) return NotFound();

            if (course.Homeworks.Count > 0)
            {
                _notify.Error("Ödevi bulunan ders silinemez! Önce derse ait ödevleri siliniz.");
                return RedirectToAction("Index");
            }

            await _courseRepository.DeleteAsync(model.Id);
            _notify.Success("Ders Silindi.");
            return RedirectToAction("Index");
        }
    }
}
