using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagmentBLL.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string[] AllowedExtention = { ".jpg", ".jpeg", ".png" };
        private readonly long MaxSize = 5 * 1024 * 1024;
        private readonly IWebHostEnvironment _environment;

        public AttachmentService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        public string? UploadAttachmentAsync(string FolderName, IFormFile file)
        {
            if (FolderName is null || file is null || file.Length == 0) return null;
            if (file.Length > MaxSize) return null;
            var Extention  = Path.GetExtension(file.FileName).ToLower();  
            if(!AllowedExtention.Contains(Extention)) return null;

            var folderLocated = Path.Combine(_environment.WebRootPath,"images",FolderName);
            if(!Directory.Exists(folderLocated))
            {
                Directory.CreateDirectory(folderLocated);
            }
            // C:\Users\maboy\Desktop\GymMangmentSystemSolution\GymMangmentPL\wwwroot\images\FolderName

            var fileName = Guid.NewGuid().ToString() + Extention;// C:\Users\maboy\Desktop\GymMangmentSystemSolution\GymMangmentPL\wwwroot\FolderName\nameFile

            var filePath = Path.Combine(folderLocated, fileName);

            using var filestream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(filestream);

            return fileName;
        }
        public bool Delete(string fileName, string FolderName)
        {
            if (fileName is null || FolderName is null) return false;
            else
            {
                var folderLocated = Path.Combine(_environment.WebRootPath, "images", FolderName);
                var filePath = Path.Combine(folderLocated, fileName);
                if(File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
        }

    }
}
