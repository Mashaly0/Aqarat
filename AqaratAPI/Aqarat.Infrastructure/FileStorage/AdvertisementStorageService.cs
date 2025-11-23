using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.FileStorage
{
    public class AdvertisementStorageService
    {
        private readonly string _advertisementFolder;
        private readonly string _baseUrl;

        public AdvertisementStorageService(IWebHostEnvironment env)
        {
            string webRootPath = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            _advertisementFolder = Path.Combine(webRootPath, "uploads", "advertisements");

            // 🔹 تأكد من وجود المجلد
            if (!Directory.Exists(_advertisementFolder))
                Directory.CreateDirectory(_advertisementFolder);
        }

        public async Task<string> SaveAdvertisementImageAsync(IFormFile file, string advertisementId)
        {
            string fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
            {
                throw new Exception("Unsupported file format. Only JPG and PNG are allowed.");
            }

            // 🔹 توليد اسم فريد للملف
            string fileName = $"ad_{advertisementId}{fileExtension}";
            string filePath = Path.Combine(_advertisementFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            Console.WriteLine($" Advertisement File saved: {filePath}");
            return fileName; //  إرجاع **اسم الملف فقط**
        }

        public string GetAdvertisementUrl(string fileName)
        {
            return $"{_baseUrl}/advertisements/{fileName}";
        }

        public bool DeleteAdvertisementImage(string fileName)
        {
            try
            {
                string filePath = Path.Combine(_advertisementFolder, fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error deleting advertisement image: {ex.Message}");
                return false;
            }
        }
    }
}