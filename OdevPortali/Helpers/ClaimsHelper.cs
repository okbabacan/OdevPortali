using System.Security.Claims;

namespace OdevPortali.Helpers
{
    public static class ClaimsHelper
    {
        /// <summary>Oturum açmış kullanıcının veritabanı Id'si.</summary>
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : 0;
        }

        /// <summary>Kullanıcı öğretmen ise yalnızca kendi derslerini görür; yönetici her şeyi görür.</summary>
        public static bool IsTeacherOnly(this ClaimsPrincipal user)
        {
            return user.IsInRole("Teacher") && !user.IsInRole("Admin");
        }
    }
}
