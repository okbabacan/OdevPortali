# Akdeniz Üniversitesi Ödev Dağıtım Sistemi (Vize)

> İnternet Programcılığı I dersi kapsamında hazırlanmış öğrenci projesidir. Arayüz Akdeniz Üniversitesi'ne uyarlanmış bir örnek olarak tasarlanmıştır; üniversitenin resmî bir sistemi değildir.

İnternet Programcılığı I – ASP.NET Core MVC (.NET 7), SQL Server, Code-First + Repository, Bootstrap 4 (SB Admin 2).
Hocanın `CoreMVC-db-uygulama` (uy01) projesi temel alınmıştır.

## Çalıştırma

1. `OdevPortali.sln` dosyasını Visual Studio 2022'de açın.
2. `OdevPortali/appsettings.json` içindeki `ConnectionStrings:sqlCon` değerini kendi SQL Server'ınıza göre düzenleyin.
3. **Package Manager Console** (Default project: OdevPortali):
   ```
   Add-Migration m1
   Update-Database
   ```
4. Projeyi çalıştırın (F5). Açılışta varsayılan yönetici otomatik oluşturulur.

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `Admin123!` (appsettings → `DefaultAdminPassword`) |
| Öğretmen (demo, Development) | `ogretmen1` | `Ogretmen123!` |
| Öğrenci (demo, Development) | `ogrenci1`, `ogrenci2` | `Ogrenci123!` |

**Öğretmen ataması:** Yönetici, *Kullanıcılar* sayfasında bir kullanıcıyı Öğretmen rolüyle ekler (ya da rolünü Öğretmen yapar), ardından *Dersler → Düzenle* ekranından derse öğretmen seçer. Öğretmen panele girdiğinde yalnızca kendisine atanmış dersleri, bu derslerin ödevlerini ve teslimlerini görür; ders ve kullanıcı yönetimi yalnızca yöneticiye açıktır.

> Yayına almadan önce yönetici parolasını değiştirin.

## Vize iş paketleri → projedeki karşılığı

| İş paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/` : `User`, `Course`, `Homework`, `HomeworkAssignment` |
| Model + ViewModel | `Models/`, `ViewModels/` (AutoMapper: `Mapping/MapProfile.cs`) |
| Bağlantı + Migration | `AppDbContext`, `appsettings.json`, `Migrations/` (siz üretirsiniz) |
| Repository | `Repositories/GenericRepository.cs` + `Course/Homework/HomeworkAssignment/UserRepository` |
| Admin panel tasarımı | `Views/Shared/_LayoutAdmin.cshtml` (SB Admin 2, Bootstrap 4) |
| Cookie auth + yetkilendirme | `Program.cs`, `HomeController` (Login/Register/Logout), `[Authorize(Roles=...)]` |
| Yönetici sayfaları | `Course`, `Homework` (+ `Assign` dağıtım), `User`, `Admin` (dashboard) |
| AJAX | `Views/HomeworkAssignment/Index.cshtml` + `HomeworkAssignmentController` (List/GetById/Save/Delete JSON) |
| GitHub | Aşağıdaki komutlar |

## GitHub'a yükleme

```
git init
git add .
git commit -m "Odev Dagitim Portali - vize"
git branch -M main
git remote add origin https://github.com/<kullanici>/<repo>.git
git push -u origin main
```

## Roller
`Admin` (tüm panel + kullanıcılar), `Teacher` (ders/ödev/teslim yönetimi), `Student` (kayıt olunca; öğrenci arayüzü final aşamasında).
