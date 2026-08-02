using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagmentBLL.Services.AttachmentService
{
    public interface IAttachmentService
    {
        // علشان استخدم ال IFormFile لازم انزل ال package بتاعه من ال nuget واللي هيا اسمها Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation

        public string? UploadAttachmentAsync(string FolderName,IFormFile file);
        public bool Delete(string fileName, string FolderName);
    }
}
