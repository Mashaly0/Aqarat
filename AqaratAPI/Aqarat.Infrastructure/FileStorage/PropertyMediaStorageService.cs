using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;
using Aqarat.Application.DTOs;

namespace Aqarat.Infrastructure.FileStorage
{
    public class PropertyMediaStorageService
    {
        private readonly string _baseFolder;

        public PropertyMediaStorageService(IWebHostEnvironment env)
        {
            // ✅ معالجة `WebRootPath` إذا كان `null`
            string webRootPath = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            _baseFolder = Path.Combine(webRootPath, "uploads", "properties");

            // ✅ إنشاء المجلد إذا لم يكن موجودًا
            CreateDirectoryIfNotExists(_baseFolder);
        }

        private void CreateDirectoryIfNotExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        public async Task<ResponseDto<bool>> DeletePropertyMediaFileAsync(string fileName)
        {
            try
            {
                // 1. تحديد المسار الحقيقي للملف
                string filePath = Path.Combine(_baseFolder, fileName);

                // 2. إذا كان الملف موجودًا فاحذفه
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                return new ResponseDto<bool>
                {
                    IsSuccess = true,
                    Message = "Property media file deleted successfully.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                // في حال حدوث خطأ
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "Error deleting media file: " + ex.Message,
                    Data = false
                };
            }
        }


        public async Task<ResponseDto<string>> SavePropertyMediaAsync(IFormFile file, long propertyId)
        {
            try
            {
                string fileExtension = Path.GetExtension(file.FileName).ToLower();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".mp4" };

                if (Array.IndexOf(allowedExtensions, fileExtension) == -1)
                {
                    return new ResponseDto<string>
                    {
                        IsSuccess = false,
                        Message = "Unsupported file format. Only JPG, PNG, and MP4 are allowed.",
                        Data = null
                    };
                }

                string uniqueFileName = $"Property_{propertyId}_{Guid.NewGuid()}{fileExtension}";
                string filePath = Path.Combine(_baseFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    await file.CopyToAsync(stream);
                }

                Console.WriteLine($"✅ Property media file saved at: {filePath}");

                return new ResponseDto<string>
                {
                    IsSuccess = true,
                    Message = "Property media file uploaded successfully.",
                    Data = uniqueFileName
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving property media file: {ex.Message}\n{ex.StackTrace}");
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "An error occurred while saving the file.",
                    Data = null
                };
            }
        }
    }
}