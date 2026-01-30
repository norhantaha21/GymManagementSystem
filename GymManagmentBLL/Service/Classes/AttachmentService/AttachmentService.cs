using GymManagmentBLL.Service.InterFaces.AttachmentService;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Service.Classes.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string[] allowedExtensions = { ".jpeg", ".jpg", ".png" };
        private readonly long MaxFileSize = 5 * 1024 * 1024; 
        private readonly IWebHostEnvironment _webHost;

        public AttachmentService(IWebHostEnvironment webHost)
        {
            _webHost = webHost;
        }

        public string? Upload(string folderName, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                Console.WriteLine("Upload failed: File is null or empty");
                return null;
            }

            if (file.Length > MaxFileSize)
            {
                Console.WriteLine("Upload failed: File size exceeds 5MB");
                return null;
            }

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                Console.WriteLine($"Upload failed: File extension '{extension}' is not allowed");
                return null;
            }

            try
            {
                var folderPath = Path.Combine(_webHost.WebRootPath, "images", folderName);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(folderPath, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Upload failed for folder '{folderName}': {ex.Message}");
                return null;
            }
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
            {
                Console.WriteLine("Delete failed: Filename or folderName is null or empty");
                return false;
            }

            try
            {
                var fullPath = Path.Combine(_webHost.WebRootPath, "images", folderName, fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
                Console.WriteLine($"Delete failed: File '{fileName}' does not exist in folder '{folderName}'");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Delete failed for file '{fileName}': {ex.Message}");
                return false;
            }
        }
    }
}
