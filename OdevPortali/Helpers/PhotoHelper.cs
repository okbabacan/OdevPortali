using Microsoft.Extensions.FileProviders;

namespace OdevPortali.Helpers
{
    public static class PhotoHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxSize = 2 * 1024 * 1024; // 2 MB

        public static bool IsValid(IFormFile file, out string error)
        {
            error = string.Empty;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                error = "Fotoğraf yalnızca jpg, jpeg, png, gif veya webp olabilir!";
                return false;
            }
            if (file.Length > MaxSize)
            {
                error = "Fotoğraf en fazla 2 MB olabilir!";
                return false;
            }
            return true;
        }

        public static async Task<string> SaveAsync(IFormFile file, IFileProvider fileProvider)
        {
            var rootFolder = fileProvider.GetDirectoryContents("wwwroot");
            var folder = rootFolder.First(x => x.Name == "userPhotos").PhysicalPath!;
            var filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = new FileStream(Path.Combine(folder, filename), FileMode.Create);
            await file.CopyToAsync(stream);
            return filename;
        }
    }
}
