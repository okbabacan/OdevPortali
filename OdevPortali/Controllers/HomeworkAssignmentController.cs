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
    /// <summary>
    /// Ödev atamalarının (teslim/değerlendirme) AJAX ile yönetildiği sayfa.
    /// </summary>
    [Authorize(Roles = "Admin,Teacher")]
    public class HomeworkAssignmentController : Controller
    {
        private readonly HomeworkAssignmentRepository _assignmentRepository;
        private readonly HomeworkRepository _homeworkRepository;

        public HomeworkAssignmentController(HomeworkAssignmentRepository assignmentRepository, HomeworkRepository homeworkRepository)
        {
            _assignmentRepository = assignmentRepository;
            _homeworkRepository = homeworkRepository;
        }

        // Öğretmen yalnızca kendi derslerine ait ödev teslimlerini görür ve değerlendirir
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

        public async Task<IActionResult> Index(int? homeworkId)
        {
            var homeworkQuery = _homeworkRepository.Query();
            if (User.IsTeacherOnly())
            {
                var userId = User.GetUserId();
                homeworkQuery = homeworkQuery.Where(h => h.Course.TeacherId == userId);
            }
            var homeworks = await homeworkQuery.OrderBy(h => h.Title).ToListAsync();
            ViewBag.Homeworks = homeworks.Select(h => new SelectListItem
            {
                Text = h.Title,
                Value = h.Id.ToString(),
                Selected = homeworkId.HasValue && homeworkId.Value == h.Id
            }).ToList();
            return View();
        }

        public async Task<IActionResult> List(int? homeworkId)
        {
            var query = AllowedAssignments();
            if (homeworkId.HasValue && homeworkId.Value > 0)
            {
                query = query.Where(a => a.HomeworkId == homeworkId.Value);
            }

            var list = await query
                .OrderByDescending(a => a.Updated)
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

            return Json(list);
        }

        public async Task<IActionResult> GetById(int id)
        {
            var item = await AllowedAssignments().Where(a => a.Id == id)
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
                .FirstOrDefaultAsync();

            if (item == null) return NotFound();
            return Json(item);
        }

        [HttpPost]
        public async Task<IActionResult> Save(HomeworkAssignmentModel model)
        {
            var result = new ResultModel();

            var assignment = await AllowedAssignments().FirstOrDefaultAsync(a => a.Id == model.Id);
            if (assignment == null)
            {
                result.Status = false;
                result.Message = "Kayıt bulunamadı!";
                return Json(result);
            }

            // 0 = Bekliyor, 1 = Teslim Edildi, 2 = Değerlendirildi, 3 = Teslim Edilmedi
            if (model.Status < 0 || model.Status > 3)
            {
                result.Status = false;
                result.Message = "Geçersiz durum!";
                return Json(result);
            }

            if (model.Score.HasValue && (model.Score.Value < 0 || model.Score.Value > 100))
            {
                result.Status = false;
                result.Message = "Puan 0 ile 100 arasında olmalıdır!";
                return Json(result);
            }

            if (model.Status == 2 && !model.Score.HasValue)
            {
                result.Status = false;
                result.Message = "Değerlendirildi durumu için puan giriniz!";
                return Json(result);
            }

            if (model.Status != 2 && model.Score.HasValue)
            {
                result.Status = false;
                result.Message = "Puan yalnızca Değerlendirildi durumunda verilebilir!";
                return Json(result);
            }

            // Bekliyor veya Teslim Edilmedi durumunda teslim tarihi olmaz
            if (model.Status == 0 || model.Status == 3)
            {
                assignment.SubmittedDate = null;
            }
            else if (assignment.SubmittedDate == null)
            {
                assignment.SubmittedDate = DateTime.Now;
            }

            assignment.Status = model.Status;
            assignment.Score = model.Score;
            assignment.Feedback = model.Feedback;
            assignment.Updated = DateTime.Now;
            await _assignmentRepository.UpdateAsync(assignment);

            result.Status = true;
            result.Message = "Kayıt güncellendi.";
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = new ResultModel();
            var assignment = await AllowedAssignments().FirstOrDefaultAsync(a => a.Id == id);
            if (assignment == null)
            {
                result.Status = false;
                result.Message = "Kayıt bulunamadı!";
                return Json(result);
            }

            await _assignmentRepository.DeleteAsync(id);
            result.Status = true;
            result.Message = "Atama kaldırıldı.";
            return Json(result);
        }
    }
}
