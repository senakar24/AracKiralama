namespace AracKiralama.Helpers
{
    public static class FileHelper
    {
        public static string SavePhoto(IFormFile file, string webRootPath, string folderName)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var folder = Path.Combine(webRootPath, folderName);
            Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, fileName);
            using var stream = new FileStream(fullPath, FileMode.Create);
            file.CopyTo(stream);

            return fileName;
        }
    }
}
