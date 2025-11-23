using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aqarat.Application.Interfaces;
using Aqarat.Application.DTOs;
using Aqarat.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Aqarat.Application.Utilities;

namespace Aqarat.Infrastructure.Implementations
{
    public class FileService : IFileService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FileService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<ResponseDto<string>> GetFilePathIfAuthorizedAsync(string userId, string fileName, string language)
        {
            // 🔹 التحقق مما إذا كان الملف مرتبطًا بعقار يمتلكه المستخدم
            bool isPropertyFile = await _context.Properties
                .AnyAsync(p => p.UserId == userId &&
                               p.PropertyMedia.Any(m => m.FileName.EndsWith(fileName)));

            // 🔹 التحقق مما إذا كان الملف هو السجل التجاري للمستخدم
            bool isUserCommercialFile = await _context.Users
                .AnyAsync(u => u.Id == userId &&
                               u.CommercialRegistrationPhoto != null &&
                               u.CommercialRegistrationPhoto.EndsWith(fileName));

            if (!isPropertyFile && !isUserCommercialFile)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("AccessDeniedFile", language),
                    Data = null
                };
            }

            // 🔹 البحث عن المسار بناءً على نوع الملف
            string directory = isUserCommercialFile ? "CRP" : "properties";
            string filePath = Path.Combine(_env.WebRootPath, "uploads", directory, fileName);

            if (!File.Exists(filePath))
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("FileNotFound", language),
                    Data = null
                };
            }

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("FileFound", language),
                Data = filePath
            };
        }

        public async Task<ResponseDto<string>> GetPublicFilePathAsync(string fileName, string language)
        {
            return await Task.Run(() =>
            {
                // 🔹 البحث في نفس المجلدات المستخدمة في `GetFilePathIfAuthorizedAsync`
                string[] directories = new[]
                {
            Path.Combine(_env.WebRootPath, "uploads", "CRP"),
            Path.Combine(_env.WebRootPath, "uploads", "properties"),
            Path.Combine(_env.WebRootPath, "uploads", "businesslogo"),
            Path.Combine(_env.WebRootPath, "uploads", "advertisements"),
            Path.Combine(_env.WebRootPath, "uploads", "qrcodes")
        };

                // 🔍 البحث عن الملف في كل المجلدات
                foreach (var directory in directories)
                {
                    string filePath = Path.Combine(directory, fileName);

                    if (File.Exists(filePath))
                    {
                        return new ResponseDto<string>
                        {
                            IsSuccess = true,
                            Message = LocalizationHelper.GetLocalizedMessage("FileFound", language),
                            Data = filePath
                        };
                    }
                }

                // ❌ إذا لم يتم العثور على الملف
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("FileNotFound", language),
                    Data = null
                };
            });
        }




    }
}