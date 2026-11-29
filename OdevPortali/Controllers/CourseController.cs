using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OdevPortali.Models;
using OdevPortali.Repositories;
using OdevPortali.ViewModels;

namespace OdevPortali.Controllers
{
    [Authorize(Roles = "Admin,Teacher")]
    public class CourseController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;

        public CourseController(CourseRepository courseRepository, IMapper mapper, INotyfService notify)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
            _notify = notify;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.Query()
                .Include(c => c.Homeworks)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(_mapper.Map<List<CourseModel>>(courses));
        }

        public IActionResult Add()
        {
            return View(new CourseModel { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Add(CourseModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var code = model.Code.Trim().ToUpperInvariant();
            if (await _courseRepository.Where(c => c.Code == code).AnyAsync())
            {
                _notify.Error("Girilen Ders Kodu Kayıtlıdır!");
                return View(model);
            }

            var course = new Course
            {
                Name = model.Name.Trim(),
                Code = code,
                Description = model.Description,
                IsActive = model.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            await _courseRepository.AddAsync(course);
            _notify.Success("Ders Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null) return NotFound();
            return View(_mapper.Map<CourseModel>(course));
        }

        [HttpPost]
        public async Task<IActionResult> Update(CourseModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var course = await _courseRepository.GetByIdAsync(model.Id);
            if (course == null) return NotFound();

            var code = model.Code.Trim().ToUpperInvariant();
            if (await _courseRepository.Where(c => c.Code == code && c.Id != model.Id).AnyAsync())
            {
                _notify.Error("Girilen Ders Kodu Başka Bir Derse Aittir!");
                return View(model);
            }

            course.Name = model.Name.Trim();
            course.Code = code;
            course.Description = model.Description;
            course.IsActive = model.IsActive;
            course.Updated = DateTime.Now;
            await _courseRepository.UpdateAsync(course);
            _notify.Success("Ders Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseRepository.Query().Include(c => c.Homeworks).FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            return View(_mapper.Map<CourseModel>(course));
        }

        [HttpPost]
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
