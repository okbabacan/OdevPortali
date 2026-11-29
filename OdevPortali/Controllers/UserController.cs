using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
using NETCore.Encrypt.Extensions;
using OdevPortali.Helpers;
using OdevPortali.Models;
using OdevPortali.Repositories;
using OdevPortali.ViewModels;

namespace OdevPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {

        private readonly UserRepository _userRepository;
        private readonly CourseRepository _courseRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;
        public UserController(UserRepository userRepository, CourseRepository courseRepository, IMapper mapper, INotyfService notyf, IFileProvider fileProvider, IConfiguration config)
        {
            _userRepository = userRepository;
            _courseRepository = courseRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _config = config;
        }


        private static readonly string[] ValidRoles = { "Admin", "Teacher", "Student" };

        // Öğretmen rolünden çıkarılan ya da silinen kullanıcının dersleri boşa çıkarılır
        private async Task UnassignCourses(int teacherId)
        {
            var courses = await _courseRepository.Where(c => c.TeacherId == teacherId).ToListAsync();
            foreach (var course in courses)
            {
                course.TeacherId = null;
                course.Updated = DateTime.Now;
                await _courseRepository.UpdateAsync(course);
            }
        }

        public async Task<IActionResult> Index(string? role)
        {
            var query = _userRepository.Query();
            if (!string.IsNullOrEmpty(role) && ValidRoles.Contains(role))
            {
                query = query.Where(u => u.Role == role);
            }
            else
            {
                role = null;
            }
            var users = await query.OrderBy(u => u.FullName).ToListAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);

            // Öğretmenlerin verdiği dersler
            var teacherCourses = await _courseRepository.Where(c => c.TeacherId != null)
                .Select(c => new { c.TeacherId, c.Code })
                .ToListAsync();
            ViewBag.TeacherCourses = teacherCourses
                .GroupBy(c => c.TeacherId!.Value)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.Code)));
            ViewBag.Role = role;

            return View(userModels);
        }


        public IActionResult Add(string? role)
        {
            return View(new RegisterModel { Role = role != null && ValidRoles.Contains(role) ? role : "Student" });
        }

        [HttpPost]
        public async Task<IActionResult> Add(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!ValidRoles.Contains(model.Role))
            {
                _notyf.Error("Geçersiz rol!");
                return View(model);
            }

            if (_userRepository.Where(s => s.UserName == model.UserName).Count() > 0)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email).Count() > 0)
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                if (!PhotoHelper.IsValid(model.PhotoFile, out var error))
                {
                    _notyf.Error(error);
                    return View(model);
                }
                photoUrl = await PhotoHelper.SaveAsync(model.PhotoFile, _fileProvider);
            }

            var hashedpass = MD5Hash(model.Password);
            var user = new User();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Password = hashedpass;
            user.Email = model.Email;
            user.PhotoUrl = photoUrl;
            user.Role = model.Role;
            user.IsActive = true;
            user.Created = DateTime.Now;
            user.Updated = DateTime.Now;
            await _userRepository.AddAsync(user);


            _notyf.Success("Üye Kaydı Yapılmıştır.");

            return RedirectToAction("Index", new { role = model.Role });
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            if (model.Role != "Admin" && user.Role == "Admin")
            {
                if (_userRepository.Where(s => s.Role == "Admin").Count() < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return View(model);
                }
            }

            if (model.Role != "Admin" && model.Role != "Teacher" && model.Role != "Student")
            {
                _notyf.Error("Geçersiz rol!");
                return View(model);
            }

            if (_userRepository.Where(s => s.Email == model.Email && s.Id != model.Id).Count() > 0)
            {
                _notyf.Error("Girilen E-Posta Adresi Başka Bir Üyeye Aittir!");
                return View(model);
            }

            // Kullanıcı adı başka bir üyede kayıtlı olamaz (veritabanında da benzersiz index vardır)
            var userName = model.UserName!.Trim();
            if (_userRepository.Where(s => s.UserName == userName && s.Id != model.Id).Count() > 0)
            {
                _notyf.Error("Girilen Kullanıcı Adı Başka Bir Üyeye Aittir!");
                return View(model);
            }
            var userNameChanged = user.UserName != userName;

            // Öğretmenlikten alınan kullanıcının dersleri boşa çıkar
            if (user.Role == "Teacher" && model.Role != "Teacher")
            {
                await UnassignCourses(user.Id);
                _notyf.Information("Kullanıcının dersleri öğretim elemanı atanmamış duruma getirildi. Derslere yeni öğretim elemanı atayınız.");
            }

            user.FullName = model.FullName;
            user.UserName = userName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);
            _notyf.Success("Kullanıcı Güncellendi");

            // Yönetici kendi kullanıcı adını değiştirdiyse bir sonraki girişi için uyar
            if (userNameChanged && user.Id == User.GetUserId())
            {
                _notyf.Information("Kullanıcı adınız değişti. Bir sonraki oturum açışınızda \"" + userName + "\" kullanıcı adını kullanınız.");
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            if (user.Role == "Admin")
            {
                if (_userRepository.Where(s => s.Role == "Admin").Count() < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return View(_mapper.Map<UserModel>(user));
                }
            }

            if (user.Role == "Teacher")
            {
                await UnassignCourses(user.Id);
            }

            await _userRepository.DeleteAsync(model.Id);

            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }

        public string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var password = pass + salt;
            var hashed = password.MD5();
            return hashed;
        }

    }
}
