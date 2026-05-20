namespace IPLManagementCore.Helpers
{
    public static class FileUploadHelper
    {
        public static string SaveFile(IFormFile file, string path)
        {
            var filePath = Path.Combine(path, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return file.FileName;
        }
    }
}
