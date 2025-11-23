using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Aqarat.Infrastructure.FileStorage
{
    public class CommercialRegistrationStorageService
    {
        private readonly string _crpFolder;
        private readonly string _businessLogoFolder;
        private readonly string _certificatesFolder;
        private readonly string _baseUrl;

        public CommercialRegistrationStorageService(IConfiguration configuration, IWebHostEnvironment env)
        {
            // ✅ استخدم `wwwroot` فقط إذا كان `WebRootPath` غير فارغ، وإلا استخدم مسارًا افتراضيًا
            string webRootPath = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            _crpFolder = Path.Combine(webRootPath, "uploads", "crp");
            _businessLogoFolder = Path.Combine(webRootPath, "uploads", "businesslogo"); // ✅ مجلد شعار النشاط التجاري
            _certificatesFolder = Path.Combine(webRootPath, "uploads", "certificates"); // ✅ مجلد حفظ شهادات FAL
            _baseUrl = configuration["ApiBaseUrl"] + "/api/files"; // ✅ المسار المحمي للملفات

            // ✅ التأكد من وجود المجلدات، وإنشاؤها إذا لم تكن موجودة
            CreateDirectoryIfNotExists(_crpFolder);
            CreateDirectoryIfNotExists(_businessLogoFolder);
            CreateDirectoryIfNotExists(_certificatesFolder);

        }

        private void CreateDirectoryIfNotExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        //  إضافة `SaveCertificatePhotoAsync` لحفظ شهادات FAL
        public async Task<string?> SaveCertificatePhotoAsync(IFormFile file, string userId, Guid licenseId)
        {
            try
            {
                string fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png" && fileExtension != ".pdf")
                {
                    throw new Exception("Unsupported file format. Only JPG, PNG, and PDF are allowed.");
                }

                string fileName = $"certificate_{userId}_{licenseId}{fileExtension}";
                string filePath = Path.Combine(_certificatesFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                Console.WriteLine($"Certificate File saved at: {filePath}");
                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error saving certificate file: {ex.Message}");
                return null;
            }
        }


        public async Task<string?> SaveCommercialRegistrationAsync(IFormFile file, string username)
        {
            try
            {
                string fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png" && fileExtension != ".pdf")
                {
                    throw new Exception("Unsupported file format. Only JPG, PNG, and PDF are allowed.");
                }

                string fileName = $"crp_{username}{fileExtension}";
                string filePath = Path.Combine(_crpFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                Console.WriteLine($"✅ Commercial Registration File saved at: {filePath}");
                return fileName; // ✅ إرجاع اسم الملف فقط ليتم استرجاعه لاحقًا عبر `FileController`
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving commercial registration file: {ex.Message}");
                return null;
            }
        }

        public async Task<string?> SaveBusinessLogoAsync(IFormFile file, string username)
        {
            try
            {
                string fileExtension = Path.GetExtension(file.FileName).ToLower();
                if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
                {
                    throw new Exception("Unsupported file format. Only JPG and PNG are allowed.");
                }

                string fileName = $"businesslogo_{username}{fileExtension}";
                string filePath = Path.Combine(_businessLogoFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                Console.WriteLine($"✅ Business Logo File saved at: {filePath}");
                return fileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving business logo file: {ex.Message}");
                return null;
            }
        }
    }
}