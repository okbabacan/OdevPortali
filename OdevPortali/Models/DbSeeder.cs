using NETCore.Encrypt.Extensions;

namespace OdevPortali.Models
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db, IConfiguration config, bool addDemoData)
        {
            string Hash(string password) => (password + config["AppSettings:MD5Salt"]).MD5();
            var now = DateTime.Now;

            // Sistemde hiç yönetici yoksa varsayılan yöneticiyi oluştur
            if (!db.Users.Any(u => u.Role == "Admin"))
            {
                db.Users.Add(new User
                {
                    FullName = "Sistem Yöneticisi",
                    UserName = "admin",
                    Email = "odevsistemi@akdeniz.edu.tr",
                    Password = Hash(config["AppSettings:DefaultAdminPassword"] ?? "Admin123!"),
                    Role = "Admin",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = now,
                    Updated = now
                });
                db.SaveChanges();
            }

            // Tanıtım/demo için örnek veriler (yalnızca Development ortamında ve veritabanı boşsa)
            if (addDemoData && !db.Courses.Any())
            {
                var student1 = new User { FullName = "Ali Yılmaz", UserName = "ogrenci1", Email = "ali.yilmaz@ogr.akdeniz.edu.tr", Password = Hash("Ogrenci123!"), Role = "Student", PhotoUrl = "no-img.png", IsActive = true, Created = now, Updated = now };
                var student2 = new User { FullName = "Ayşe Demir", UserName = "ogrenci2", Email = "ayse.demir@ogr.akdeniz.edu.tr", Password = Hash("Ogrenci123!"), Role = "Student", PhotoUrl = "no-img.png", IsActive = true, Created = now, Updated = now };

                var course1 = new Course { Name = "İnternet Programcılığı I", Code = "BIL201", Description = "ASP.NET Core MVC ile web programlama", IsActive = true, Created = now, Updated = now };
                var course2 = new Course { Name = "Veritabanı Yönetimi", Code = "BIL202", Description = "SQL Server ve ilişkisel veritabanı tasarımı", IsActive = true, Created = now, Updated = now };

                var homework1 = new Homework { Title = "Code-First Veritabanı Tasarımı", Description = "Proje konunuza uygun modelleri oluşturup migration çalıştırınız.", DueDate = now.Date.AddDays(7), Course = course1, IsActive = true, Created = now, Updated = now };
                var homework2 = new Homework { Title = "ER Diyagramı Hazırlama", Description = "Verilen senaryo için ER diyagramı çiziniz.", DueDate = now.Date.AddDays(10), Course = course2, IsActive = true, Created = now, Updated = now };

                db.Users.AddRange(student1, student2);
                db.Courses.AddRange(course1, course2);
                db.Homeworks.AddRange(homework1, homework2);

                db.HomeworkAssignments.AddRange(
                    new HomeworkAssignment { Homework = homework1, Student = student1, Status = 0, IsActive = true, Created = now, Updated = now },
                    new HomeworkAssignment { Homework = homework1, Student = student2, Status = 1, SubmittedDate = now, SubmissionNote = "Ödevimi tamamladım.", IsActive = true, Created = now, Updated = now },
                    new HomeworkAssignment { Homework = homework2, Student = student1, Status = 2, SubmittedDate = now.AddDays(-1), SubmissionNote = "ER diyagramı ektedir.", Score = 90, Feedback = "Çok iyi.", IsActive = true, Created = now, Updated = now }
                );
                db.SaveChanges();
            }

            // Demo öğretim elemanı: "İnternet Programcılığı I" dersine atanır (yalnızca Development ve hiç öğretim elemanı yoksa)
            if (addDemoData && !db.Users.Any(u => u.Role == "Teacher"))
            {
                var teacher = new User { FullName = "Dr. Öğr. Üyesi Mehmet Kaya", UserName = "ogretmen1", Email = "mehmet.kaya@akdeniz.edu.tr", Password = Hash("Ogretmen123!"), Role = "Teacher", PhotoUrl = "no-img.png", IsActive = true, Created = now, Updated = now };
                db.Users.Add(teacher);
                db.SaveChanges();

                var course = db.Courses.FirstOrDefault(c => c.Code == "BIL201" && c.TeacherId == null);
                if (course != null)
                {
                    course.TeacherId = teacher.Id;
                    course.Updated = now;
                    db.SaveChanges();
                }
            }

            // Önceki sürümde oluşturulmuş demo hesapları üniversite e-posta formatına taşı.
            // Yalnızca eski demo değerleri hâlâ duruyorsa değiştirilir; kullanıcının düzenlediği kayıtlara dokunulmaz.
            if (addDemoData)
            {
                var eskiDemoHesaplar = new[]
                {
                    (UserName: "admin",     EskiEmail: "admin@odevportali.com", YeniEmail: "odevsistemi@akdeniz.edu.tr",     EskiAd: "",            YeniAd: ""),
                    (UserName: "ogrenci1",  EskiEmail: "ali@ornek.com",         YeniEmail: "ali.yilmaz@ogr.akdeniz.edu.tr",  EskiAd: "",            YeniAd: ""),
                    (UserName: "ogrenci2",  EskiEmail: "ayse@ornek.com",        YeniEmail: "ayse.demir@ogr.akdeniz.edu.tr",  EskiAd: "",            YeniAd: ""),
                    (UserName: "ogretmen1", EskiEmail: "ogretmen1@ornek.com",   YeniEmail: "mehmet.kaya@akdeniz.edu.tr",     EskiAd: "Mehmet Hoca", YeniAd: "Dr. Öğr. Üyesi Mehmet Kaya")
                };

                foreach (var h in eskiDemoHesaplar)
                {
                    var user = db.Users.FirstOrDefault(u => u.UserName == h.UserName && u.Email == h.EskiEmail);
                    if (user == null) continue;

                    user.Email = h.YeniEmail;
                    if (h.EskiAd != "" && user.FullName == h.EskiAd)
                    {
                        user.FullName = h.YeniAd;
                    }
                    user.Updated = now;
                }
                db.SaveChanges();
            }
        }
    }
}
