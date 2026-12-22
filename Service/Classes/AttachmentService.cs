using MVC_02.Service.Interfaces;

namespace MVC_02.Service.Classes
{
    public class AttachmentService : IAttachmentService
    {


        public AttachmentService(IWebHostEnvironment env)
        {
            this.env = env;
        }


        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment env;

        public async Task<string?> UploadAsync(Stream streamFile, string fileName, string FolderName, CancellationToken ct = default)
        {
            if (streamFile is null || !streamFile.CanRead) return null;
            if(streamFile.Length==0 ) return null;
            if(streamFile.Length > MaxFileSize) return null;
            var Extension = Path.GetExtension(fileName);
            if(string.IsNullOrEmpty(Extension) || !AllowedExtensions.Contains(Extension.ToLower())) return null;
            var UploadFolderPath = GetFolderPath(FolderName);
            Directory.CreateDirectory(UploadFolderPath);
            var storedFileName = $"{Guid.NewGuid()}{Extension}";
            var fileFullPath = Path.Combine(UploadFolderPath, storedFileName);
            try
            {
            using var fs = new FileStream(fileFullPath, FileMode.Create,FileAccess.Write,FileShare.None);
                await streamFile.CopyToAsync(fs, ct);
                return storedFileName;

            }
            catch(Exception ex)
            {
                // Handle the exception (e.g., log it)
                Console.WriteLine($"Error uploading file: {ex.Message}");
                return null;
            }



        }
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(env.WebRootPath, folderName);
        }

        public bool Delete(string fileName, string foldeName, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(foldeName)) return false;
            try
            {
                var fullPath = Path.Combine(GetFolderPath(foldeName), Path.GetFileName(fileName));
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;

            }catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
                return false;
            }





        }

        public (Stream stream, string contentType)? GetFile(string fileName, string FolderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(FolderName)) return null;
            var fullPath = Path.Combine(GetFolderPath(FolderName), Path.GetFileName(fileName));
            if (!File.Exists(fullPath)) return null;
            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return (stream, contentType);




        }
    }
}
