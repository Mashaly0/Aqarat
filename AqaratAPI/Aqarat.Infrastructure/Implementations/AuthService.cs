using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Aqarat.Infrastructure.FileStorage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NetTopologySuite.Geometries;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static QRCoder.PayloadGenerator;

namespace Aqarat.Infrastructure.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        private readonly CommercialRegistrationStorageService _commercialStorageService;
        private readonly ISmsService _smsService;
        private readonly QrCodeStorageService _qrCodeStorageService;


        public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration, ApplicationDbContext dbContext, CommercialRegistrationStorageService commercialStorageService, ISmsService smsService, QrCodeStorageService qrCodeStorageService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _dbContext = dbContext;
            _commercialStorageService = commercialStorageService;
            _smsService = smsService;
            _qrCodeStorageService = qrCodeStorageService;
        }

        public async Task<ResponseDto<object>> GetLockStatusAsync(string PhoneNumber, string language)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.UserName == PhoneNumber);

            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            // ✅ نحدد الحالة من حقول قاعدة البيانات مباشرة
            bool isAdminBlocked = user.IsBlocked;          // حظر إداري
            bool isLockoutEnabled = user.LockoutEnabled;   // مفعّل عليه نظام الـ Lockout

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = "OK",
                Data = new
                {
                    IsAdminBlocked = isAdminBlocked,
                    IsLockoutEnabled = isLockoutEnabled
                }
            };
        }



        public async Task<ResponseDto<object>> BlockUserAsync(string PhoneNumber, string? reason, string language)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == PhoneNumber);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            if (user.IsBlocked)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    Message = LocalizationHelper.GetLocalizedMessage("UserAlreadyBlocked", language)
                };
            }

            user.IsBlocked = true;
            user.BlockReason = reason;
            user.BlockedAt = DateTime.UtcNow;

            // تنظيف الريفريش توكن لو كان نشطاً
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("UserBlockedSuccess", language)
            };
        }

        public async Task<ResponseDto<object>> UnblockUserAsync(string PhoneNumber, string language)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == PhoneNumber);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            if (!user.IsBlocked)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    Message = LocalizationHelper.GetLocalizedMessage("UserAlreadyUnblocked", language)
                };
            }

            user.IsBlocked = false;
            user.BlockReason = null;
            user.BlockedAt = null;

            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("UserUnblockedSuccess", language)
            };
        }


        public async Task AssignUserToRoleAsync(string userIdentifier, Guid? userTypeId)
        {
            // التحقق من المدخلات
            if (string.IsNullOrWhiteSpace(userIdentifier) || userTypeId is null)
                return;

            // البحث عن المستخدم إما بواسطة Id أو UserName (رقم الجوال)
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userIdentifier || u.UserName == userIdentifier);

            if (user is null)
                return;

            // تحديد اسم الدور بناءً على UserTypeId
            string roleName = userTypeId switch
            {
                Guid g when g == Guid.Parse("11111111-1111-1111-1111-111111111111") => "PropertySeeker",
                Guid g when g == Guid.Parse("22222222-2222-2222-2222-222222222222") => "PropertyOwner",
                Guid g when g == Guid.Parse("33333333-3333-3333-3333-333333333333") => "BrokerCommercial",
                Guid g when g == Guid.Parse("44444444-4444-4444-4444-444444444444") => "BrokerIndividual",
                _ => null
            };

            if (string.IsNullOrEmpty(roleName))
                return;

            // الحصول على الأدوار الحالية
            var currentRoles = await _userManager.GetRolesAsync(user);

            // إزالة الأدوار القديمة إن وجدت
            if (currentRoles.Any())
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // إضافة الدور الجديد
            await _userManager.AddToRoleAsync(user, roleName);
        }


        public async Task<ResponseDto<object>> EnsureQrCodeExistsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "User not found."
                };
            }

            var fileName = $"qr_{user.AqaratUniqueId}.png";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "qrcodes", fileName);

            if (!System.IO.File.Exists(filePath))
            {
                // 🔹 Generate the QR code
                var savedFileName = await _qrCodeStorageService.SaveQrCodeAsync(user.AqaratUniqueId);
                if (string.IsNullOrEmpty(savedFileName))
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = "Failed to generate QR code."
                    };
                }
            }

            var qrUrl = $"{_configuration["ApiBaseUrl"]}/uploads/qrcodes/{fileName}";

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = "QR code is available.",
                Data = new { QrCodeUrl = qrUrl }
            };
        }


        public async Task<ResponseDto<object>> GetQrCodeByUserIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "User not found."
                };
            }

            var fileName = $"qr_{user.AqaratUniqueId}.png";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "qrcodes", fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "QR Code not found for this user."
                };
            }

            // ارجع رابط مباشر بدلاً من الصورة
            var qrUrl = fileName;

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Data = new { QrCodeUrl = qrUrl },
                Message = "QR code retrieved successfully."
            };
        }

        public async Task<ResponseDto<object>> DeleteAccountAsync(string userId, string language)
        {
            var user = await _userManager.FindByNameAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            user.SetDeleted(); // يُفعّل IsDeleted ويحدد DeletedAt
            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("AccountDeleted", language)
            };
        }

        public async Task<ResponseDto<object>> ConfirmPhoneChangeAsync(string userId, ConfirmPhoneChangeDto dto, string language)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            if (user.OtpCode != dto.OtpCode || user.OtpExpiryTime < DateTime.UtcNow)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("OtpInvalid", language)
                };
            }

            // ✅ تحديث رقم الجوال واسم المستخدم
            user.PhoneNumber = dto.NewPhoneNumber;
            user.UserName = dto.NewPhoneNumber;
            user.IsPhoneVerified = true;

            user.OtpCode = null;
            user.OtpExpiryTime = null;

            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PhoneNumberUpdated", language)
            };
        }

        public async Task<ResponseDto<object>> RequestPhoneChangeOtpAsync(string userId, string newPhoneNumber, string language)
        {

            if (!PhoneNumberValidator.IsValidSaudiPhoneNumber(newPhoneNumber))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidPhoneFormat", language)
                };
            }


            if (string.IsNullOrWhiteSpace(newPhoneNumber))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneRequired", language)
                };
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            // التأكد أن الرقم الجديد غير مستخدم
            var existing = await _userManager.FindByNameAsync(newPhoneNumber);
            if (existing != null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneAlreadyRegistered", language)
                };
            }

            // توليد OTP على المستخدم الحالي (بما أن قاعدة بياناتنا تعتمد على User)
            return await GenerateOtpForUserAsync(user, language);
        }
        public async Task<ResponseDto<object>> UpdateUserProfileAsync(string userId, UpdateProfileDto dto, string language)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            // في حال رغب المستخدم بتغيير كلمة المرور
            if (!string.IsNullOrWhiteSpace(dto.CurrentPassword) && !string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                var passwordCheck = await _userManager.CheckPasswordAsync(user, dto.CurrentPassword);
                if (!passwordCheck)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("InvalidCurrentPassword", language)
                    };
                }

                var changeResult = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
                if (!changeResult.Succeeded)
                {
                    var errors = string.Join(", ", changeResult.Errors.Select(e => e.Description));
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = $"{LocalizationHelper.GetLocalizedMessage("PasswordUpdateFailed", language)}: {errors}"
                    };
                }
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("ProfileUpdated", language)
            };
        }

        public async Task<ResponseDto<List<FeaturedBrokerCommercialDto>>> GetAllFeaturedBrokersAsync()
        {
            var users = await _dbContext.Users
                .Where(u =>
                    !u.IsDeleted &&
                    u.IsFeatured &&
                    u.UserTypeId == AppConstants.UserTypeBrokerCommercial &&
                    !string.IsNullOrEmpty(u.BusinessName)
                )
                .OrderByDescending(u => u.CreatedAt)
                .Take(10)
                .Select(u => new FeaturedBrokerCommercialDto
                {
                    Id = u.Id,
                    BusinessName = u.BusinessName,
                    BusinessLogo = u.BusinessLogo
                })
                .ToListAsync();

            return new ResponseDto<List<FeaturedBrokerCommercialDto>>
            {
                IsSuccess = true,
                Data = users
            };
        }
        public async Task<ResponseDto<List<FeaturedBrokerCommercialDto>>> GetLatestFeaturedBrokersAsync()
        {
            var users = await _dbContext.Users
                .Where(u =>
                    !u.IsDeleted &&
                    u.IsFeatured &&
                    u.UserTypeId == AppConstants.UserTypeBrokerCommercial &&
                    !string.IsNullOrEmpty(u.BusinessName)
                )
                .OrderByDescending(u => u.CreatedAt)
                .Take(10)
                .Select(u => new FeaturedBrokerCommercialDto
                {
                    Id = u.Id,
                    BusinessName = u.BusinessName,
                    BusinessLogo = AppUrlHelper.GetBusinessLogoUrl(u.BusinessLogo)
                })
                .ToListAsync();

            return new ResponseDto<List<FeaturedBrokerCommercialDto>>
            {
                IsSuccess = true,
                Data = users
            };
        }

        public async Task<ResponseDto<object>> RegisterStepOneAsync(RegisterStepOneDto stepOneDto, string language)
        {
            if (!PhoneNumberValidator.IsValidSaudiPhoneNumber(stepOneDto.PhoneNumber))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidPhoneFormat", language)
                };
            }

            if (!stepOneDto.UserTypeId.HasValue)
            {
                stepOneDto.UserTypeId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            }

            // التأكد أن الرقم غير مسجل سابقًا (حتى لو كان محذوف)
            var existingUser = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.UserName == stepOneDto.PhoneNumber);

            if (existingUser != null)
            {
                if (existingUser.IsDeleted)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("AccountDeletedContactSupport", language)
                    };
                }

                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneAlreadyRegistered", language)
                };
            }

            // التأكد من قوة كلمة المرور
            var passwordValidationResult = await _userManager.PasswordValidators[0].ValidateAsync(_userManager, null, stepOneDto.Password);
            if (!passwordValidationResult.Succeeded)
            {
                var passwordErrors = string.Join(", ", passwordValidationResult.Errors.Select(e => e.Description));
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = $"{LocalizationHelper.GetLocalizedMessage("WeakPassword", language)}: {passwordErrors}"
                };
            }

            const int maxRetries = 3;
            int attempt = 0;

            while (attempt < maxRetries)
            {
                attempt++;

                using var transaction = await _dbContext.Database.BeginTransactionAsync();

                try
                {
                    // إنشاء كائن المستخدم
                    var user = new ApplicationUser
                    {
                        UserName = stepOneDto.PhoneNumber,
                        PhoneNumber = stepOneDto.PhoneNumber,
                        FirstName = stepOneDto.FirstName,
                        LastName = stepOneDto.LastName,
                        Email = stepOneDto.Email,
                        IsPhoneVerified = false,
                        AqaratUniqueId = await GenerateUniqueId(),
                        ReferrerAqaratUniqueId = stepOneDto.ReferrerAqaratUniqueId,
                        UserTypeId = stepOneDto.UserTypeId
                    };

                    // إضافة المستخدم إلى قاعدة البيانات
                    var createResult = await _userManager.CreateAsync(user, stepOneDto.Password);
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                        await transaction.RollbackAsync();

                        return new ResponseDto<object>
                        {
                            IsSuccess = false,
                            Message = $"{LocalizationHelper.GetLocalizedMessage("UserCreationFailed", language)}: {errors}"
                        };
                    }

                    // إنشاء QR code
                    await _qrCodeStorageService.SaveQrCodeAsync(user.AqaratUniqueId);

                    // توليد وإرسال OTP
                    var otpResult = await GenerateOtpForUserAsync(user, language);
                    if (!otpResult.IsSuccess)
                    {
                        // إذا فشل إرسال SMS → Rollback
                        await transaction.RollbackAsync();

                        return new ResponseDto<object>
                        {
                            IsSuccess = false,
                            Message = otpResult.Message
                        };
                    }

                    // تعيين الدور
                    await AssignUserToRoleAsync(user.Id, stepOneDto.UserTypeId);

                    // إذا وصلنا هنا → كل شيء تمام → تأكيد الحفظ
                    await transaction.CommitAsync();
                    var token = await GenerateJwtToken(user);
                    return new ResponseDto<object>
                    {
                        IsSuccess = true,
                        Message = LocalizationHelper.GetLocalizedMessage("OtpSent", language),
                        Data = new
                        {
                            UserId = user.Id,
                            token = token,
                            FirstName = user.FirstName,
                            LastName = user.LastName
                        }
                    };
                }
                catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_Users_AqaratUniqueId") == true)
                {
                    await transaction.RollbackAsync();

                    if (attempt == maxRetries)
                    {
                        return new ResponseDto<object>
                        {
                            IsSuccess = false,
                            Message = "AqaratUniqueId conflict. Please try again."
                        };
                    }
                    // إذا لم نصل للحد الأقصى → نعيد المحاولة
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = $"Unexpected error: {ex.Message}"
                    };
                }
            }

            return new ResponseDto<object>
            {
                IsSuccess = false,
                Message = "Failed to register user after multiple attempts."
            };
        }

        public async Task<ResponseDto<object>> RegisterStepTwoAsync(RegisterStepTwoDto stepTwoDto,
            IFormFile? commercialRegistrationDocument,
            IFormFile? businessLogo,
            string language)
        {


            // 1️⃣ التحقق من وجود المستخدم
            var user = await _userManager.FindByNameAsync(stepTwoDto.PhoneNumber);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            // 2️⃣ التحقق من توثيق الهاتف
            if (!user.IsPhoneVerified)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneNotVerified", language)
                };
            }

            // 3️⃣ البحث عن UserTypeId بناءً على `UserTypeName`
            var userTypeId = await _dbContext.UserTypes
                .Where(ut => ut.TypeName == stepTwoDto.UserTypeName)
                .Select(ut => ut.UserTypeId)
                .FirstOrDefaultAsync();

            // لا تغيّر UserTypeId إذا كان مضبوطًا بالفعل
            if (user.UserTypeId == Guid.Empty || user.UserTypeId == null)
            {
                if (userTypeId == Guid.Empty)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = string.Format(LocalizationHelper.GetLocalizedMessage("InvalidUserType", language), stepTwoDto.UserTypeName)
                    };
                }

                user.UserTypeId = userTypeId;
            }


            // 4️⃣ التحقق من عدم تكرار رقم السجل التجاري
            if (!string.IsNullOrEmpty(stepTwoDto.CommercialRegistrationNumber))
            {
                var existingUserWithCRN = await _dbContext.Users
                    .AnyAsync(u => u.CommercialRegistrationNumber == stepTwoDto.CommercialRegistrationNumber);
                if (existingUserWithCRN)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("CommercialNumberExists", language)
                    };
                }
            }

            // 5️⃣ تحديث بيانات المستخدم
            user.Email = stepTwoDto.Email;
            user.BusinessName = stepTwoDto.BusinessName;
            user.CommercialRegistrationNumber = stepTwoDto.CommercialRegistrationNumber;
            user.ContactPhoneNumber = stepTwoDto.ContactPhoneNumber;
            user.WhatsAppNumber = stepTwoDto.WhatsAppNumber;

            if (stepTwoDto.Latitude.HasValue && stepTwoDto.Longitude.HasValue)
            {
                user.Latitude = stepTwoDto.Latitude;
                user.Longitude = stepTwoDto.Longitude;
                user.Location = new Point((double)stepTwoDto.Longitude.Value, (double)stepTwoDto.Latitude.Value) { SRID = 4326 };
            }


            //  البحث باستخدام `CityId` فقط، وعدم استخدام `CityName`
            if (stepTwoDto.CityId.HasValue)
            {
                user.CityId = stepTwoDto.CityId.Value;
            }

            //  البحث باستخدام `DistrictId` فقط، وعدم استخدام `DistrictName`
            if (stepTwoDto.DistrictId.HasValue)
            {
                user.DistrictId = stepTwoDto.DistrictId.Value;
            }

            // 6️⃣ حفظ المستند التجاري إذا تم تحميله
            if (commercialRegistrationDocument != null)
            {
                if (!string.IsNullOrWhiteSpace(user.CommercialRegistrationNumber))
                {
                    var fileName = await _commercialStorageService.SaveCommercialRegistrationAsync(
                        commercialRegistrationDocument,
                        user.CommercialRegistrationNumber
                    );
                    user.CommercialRegistrationPhoto = fileName;
                }
            }

            // 7️⃣ حفظ شعار النشاط التجاري إذا تم تحميله
            if (businessLogo != null)
            {
                var logoFileName = await _commercialStorageService.SaveBusinessLogoAsync(
                    businessLogo,
                    user.CommercialRegistrationNumber
                );
                user.BusinessLogo = logoFileName;
            }

            /* 8  إسناد الدور المناسب -------------------------------------------------- */
            string? roleName = stepTwoDto.UserTypeName switch
            {
                "Property Seeker" => AppConstants.PropertySeeker,
                "Property Owner" => AppConstants.PropertyOwner,
                "Broker - Commercial" => AppConstants.BrokerCommercial,
                "Broker - Individual" => AppConstants.BrokerIndividual,
                _ => null       // لا دور (أو ارجع بخطأ حسب احتياجك)
            };

            if (!string.IsNullOrWhiteSpace(roleName) &&
                !await _userManager.IsInRoleAsync(user, roleName))      // تفاد ي التكرار
            {
                await _userManager.AddToRoleAsync(user, roleName);
            }

            // ✅ إنشاء `JWT Token` بعد نجاح التسجيل
            var token = await GenerateJwtToken(user);

            // ✅ إنشاء `Refresh Token`
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30);

            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Token = token,  // إرجاع التوكن مباشرة بعد التسجيل
                RefreshToken = refreshToken,
                Message = LocalizationHelper.GetLocalizedMessage("RegistrationStep2Completed", language),
                Data = new
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    AqaratUniqueId = user.AqaratUniqueId
                }
            };
        }

        public async Task<ResponseDto<object>> RegisterStepThreeAsync(RegisterStepThreeDto model, string language)
        {
            try
            {
                if (model == null)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("InvalidRequest", language),
                        StatusCode = 400
                    };
                }

                if (string.IsNullOrEmpty(model.UserId))
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("UserIdRequired", language),
                        StatusCode = 400
                    };
                }

                var user = await _dbContext.Users.FindAsync(model.UserId);
                if (user == null)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language),
                        StatusCode = 404
                    };
                }

                var userCertificates = new List<User_FAL_Certificate>();

                if (model.Certificates != null && model.Certificates.Any())
                {
                    for (int i = 0; i < model.Certificates.Count; i++)
                    {
                        var certificate = model.Certificates[i];

                        if (certificate.LicenseId.HasValue)
                        {
                            // البحث عن الشهادة الموجودة للمستخدم بنفس LicenseId
                            var existingCertificate = await _dbContext.User_FAL_Certificates
                                .FirstOrDefaultAsync(c => c.UserId == model.UserId && c.LicenseId == certificate.LicenseId.Value);

                            if (existingCertificate != null)
                            {
                                // تحديث البيانات إذا كانت الشهادة موجودة مسبقًا
                                existingCertificate.CertificateNumber = certificate.CertificateNumber ?? existingCertificate.CertificateNumber;
                                existingCertificate.UpdatedAt = DateTime.UtcNow;
                            }
                            else
                            {
                                // إضافة شهادة جديدة إذا لم تكن موجودة مسبقًا
                                userCertificates.Add(new User_FAL_Certificate
                                {
                                    UserId = model.UserId,
                                    LicenseId = certificate.LicenseId.Value,
                                    CertificateNumber = certificate.CertificateNumber,
                                    IsVerified = false,
                                    CreatedAt = DateTime.UtcNow,
                                    UpdatedAt = DateTime.UtcNow
                                });
                            }
                        }
                    }
                }

                if (userCertificates.Any())
                {
                    await _dbContext.User_FAL_Certificates.AddRangeAsync(userCertificates);
                }

                await _dbContext.SaveChangesAsync();

                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    Message = LocalizationHelper.GetLocalizedMessage("RegistrationStepThreeCompleted", language),
                    StatusCode = 200,
                    Data = new
                    {
                        UserId = user.Id,
                        Certificates = _dbContext.User_FAL_Certificates
                            .Where(c => c.UserId == model.UserId)
                            .Select(c => new
                            {
                                c.Id,
                                c.LicenseId,
                                c.CertificateNumber,
                                c.IsVerified
                            })
                            .ToList()
                    }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = $"An error occurred: {ex.Message}",
                    StatusCode = 500
                };
            }
        }

        public async Task<ResponseDto<CheckPhoneResponseDto>> CheckPhoneAsync(string phoneNumber, string language)
        {

            if (!PhoneNumberValidator.IsValidSaudiPhoneNumber(phoneNumber))
            {
                return new ResponseDto<CheckPhoneResponseDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidPhoneFormat", language),
                    Data = new CheckPhoneResponseDto
                    {
                        IsRegistrationStepOneCompleted = false,
                        IsRegistrationStepTwoCompleted = false,
                        IsPhoneVerified = false,
                        MessageCode = "InvalidPhoneFormat"
                    }
                };
            }


            // 1️⃣ التحقق من صحة الرقم المدخل
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return new ResponseDto<CheckPhoneResponseDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneRequired", language),
                    Data = new CheckPhoneResponseDto
                    {
                        IsRegistrationStepOneCompleted = false,
                        IsRegistrationStepTwoCompleted = false,
                        IsPhoneVerified = false,
                        MessageCode = "PhoneRequired"

                    }
                };
            }

            // 2️⃣ البحث عن المستخدم في قاعدة البيانات

            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.UserName == phoneNumber);

            // 🛡️ تحقق من null قبل أي شيء
            if (user == null)
            {
                return new ResponseDto<CheckPhoneResponseDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language),
                    Data = new CheckPhoneResponseDto
                    {
                        IsRegistrationStepOneCompleted = false,
                        IsRegistrationStepTwoCompleted = false,
                        IsPhoneVerified = false,
                        MessageCode = "UserNotFound"

                    }
                };
            }

            if (user.IsDeleted)
            {
                return new ResponseDto<CheckPhoneResponseDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("AccountDeletedContactSupport", language),
                    Data = new CheckPhoneResponseDto
                    {
                        IsRegistrationStepOneCompleted = true,
                        IsRegistrationStepTwoCompleted = true,
                        IsPhoneVerified = true,
                        MessageCode = "AccountDeletedContactSupport"

                    }
                };
            }


            // 3️⃣ تحقق مما إذا كان المستخدم أكمل المرحلة الأولى
            bool isStepOneCompleted = true; // أي مستخدم موجود في النظام أكمل Step 1

            // 4️⃣ التحقق مما إذا كان المستخدم قام بتوثيق رقم الهاتف (يجب أن يتم قبل Step 2)
            bool isPhoneVerified = user.IsPhoneVerified;
            if (!isPhoneVerified)
            {
                return new ResponseDto<CheckPhoneResponseDto>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneNotVerified", language),
                    Data = new CheckPhoneResponseDto
                    {
                        IsRegistrationStepOneCompleted = isStepOneCompleted,
                        IsRegistrationStepTwoCompleted = false, // لا يمكن أن يكون أكمل Step 2 بدون التحقق من الهاتف
                        IsPhoneVerified = false,
                        MessageCode = "PhoneNotVerified"

                    }
                };
            }

            // 5️⃣ تحقق مما إذا كان المستخدم أكمل المرحلة الثانية
            bool isStepTwoCompleted = user.UserTypeId.HasValue; // إذا كان لديه UserTypeId، فقد أكمل المرحلة الثانية

            // 6️⃣ تحديد الرسالة المناسبة للحالة
            string messageKey = isStepTwoCompleted ? "UserFullyRegistered" : "UserStepTwoIncomplete";

            // 7️⃣ إرجاع الاستجابة مع تحديث الحقول المطلوبة
            return new ResponseDto<CheckPhoneResponseDto>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage(messageKey, language),
                Data = new CheckPhoneResponseDto
                {
                    IsRegistrationStepOneCompleted = isStepOneCompleted,
                    IsRegistrationStepTwoCompleted = isStepTwoCompleted,
                    IsPhoneVerified = isPhoneVerified,
                    MessageCode = isStepTwoCompleted ? "UserFullyRegistered" : "UserStepTwoIncomplete"

                }
            };
        }

        /// <summary>
        /// Logs in a user using phone number and password.
        /// </summary>
        public async Task<ResponseDto<object>> LoginAsync(LoginDto loginDto, string language)
        {

            if (!PhoneNumberValidator.IsValidSaudiPhoneNumber(loginDto.PhoneNumber))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidPhoneFormat", language)
                };
            }


            // استخدام IgnoreQueryFilters لعرض الحسابات المحذوفة
            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.UserName == loginDto.PhoneNumber);


            if (user == null)
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidLogin", language)
                };

            // 🔹 التحقق مما إذا كان الحساب مغلقًا بسبب محاولات تسجيل الدخول الفاشلة
            if (await _userManager.IsLockedOutAsync(user))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("AccountLocked", language)
                };
            }

            // بعد جلب المستخدم مباشرةً
            if (user.IsBlocked)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("AccountBlockedContactSupport", language)
                };
            }


            if (user.IsDeleted)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("AccountDeletedContactSupport", language)
                };
            }


            // 🔹 محاولة تسجيل الدخول
            var passwordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);

            if (!passwordValid)
            {
                // 🔹 زيادة عدد المحاولات الفاشلة للمستخدم
                await _userManager.AccessFailedAsync(user);

                // 🔹 التحقق مما إذا كان الحساب قد تم قفله بعد الفشل
                if (await _userManager.IsLockedOutAsync(user))
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = LocalizationHelper.GetLocalizedMessage("AccountLockedRetry", language)
                    };
                }

                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidLogin", language)
                };
            }

            // 🔹 إذا نجح تسجيل الدخول، إعادة تعيين عدد المحاولات الفاشلة
            await _userManager.ResetAccessFailedCountAsync(user);

            // 🔹 إنشاء التوكن
            var token = await GenerateJwtToken(user);

            // 🔹 إنشاء أو تحديث Refresh Token
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30); // ⏳ صالح لمدة 30 يومًا

            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Token = token,
                RefreshToken = refreshToken,
                Message = LocalizationHelper.GetLocalizedMessage("LoginSuccess", language),
                Data = new { UserId = user.Id, FirstName = user.FirstName, LastName = user.LastName, AqaratUniqueId = user.AqaratUniqueId, Email = user.Email, IsVerifiedByAbsher = user.IsVerifiedByAbsher } //  إرجاع UserId داخل Data
            };

        }

        // Helper method to generate Refresh Token
        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)); // 🔹 Refresh Token أكثر أمانًا
        }

        public async Task<ResponseDto<object>> RefreshTokenAsync(string refreshToken, string language)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                if (user != null)
                {
                    user.RefreshToken = null;
                    user.RefreshTokenExpiryTime = null;
                    await _userManager.UpdateAsync(user);
                }

                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidRefreshToken", language)
                };
            }

            // 🔹 إنشاء Access Token جديد
            var newAccessToken = await GenerateJwtToken(user);

            // 🔹 إنشاء Refresh Token جديد
            var newRefreshToken = GenerateRefreshToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(30); // تجديد صلاحية 30 يومًا

            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Token = newAccessToken,
                RefreshToken = newRefreshToken, // ✅ يتم إرجاع `Refresh Token` جديد!
                Message = LocalizationHelper.GetLocalizedMessage("TokenRefreshed", language)
            };
        }

        public async Task<ResponseDto<object>> LogoutAsync(string userId, string language)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };

            }

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("LogoutSuccess", language)
            };

        }

        private string GenerateRandomOtp()
        {
            var random = new Random();
            return random.Next(1000, 9999).ToString(); // OTP مكون من 4 أرقام
        }


        private async Task<ResponseDto<object>> GenerateOtpForUserAsync(ApplicationUser user, string language)
        {
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            if (!string.IsNullOrEmpty(user.OtpCode) && user.OtpExpiryTime > DateTime.UtcNow)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    Message = LocalizationHelper.GetLocalizedMessage("OtpStillValid", language)
                };
            }

            var newOtp = GenerateRandomOtp();
            user.OtpCode = newOtp;
            user.OtpExpiryTime = DateTime.UtcNow.AddMinutes(5);

            await _userManager.UpdateAsync(user);

            var smsTemplate = LocalizationHelper.GetLocalizedMessage("OtpMessageForAccountVerification", language);
            var smsMessage = string.Format(smsTemplate, newOtp);

            //var smsResult = await _smsService.SendSmsAsync(user.PhoneNumber, smsMessage, language);

            //if (!smsResult.IsSuccess)
            //{
            //    return smsResult;
            //}

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("OtpSent", language)
            };
        }

        public async Task<ResponseDto<object>> GenerateOtpAsync(string phoneNumber, string language)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };
            }

            return await GenerateOtpForUserAsync(user, language);
        }


        /// <summary>
        /// Verifies OTP for first-time login.
        /// (This should integrate with an SMS provider)
        /// </summary>
        public async Task<ResponseDto<object>> VerifyOtpAsync(OtpVerificationDto otpVerificationDto, string language)
        {
            var user = await _userManager.FindByNameAsync(otpVerificationDto.PhoneNumber);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };

            }

            if (user.OtpCode == otpVerificationDto.OtpCode && user.OtpExpiryTime > DateTime.UtcNow)
            {
                user.IsPhoneVerified = true;
                user.OtpCode = null;
                user.OtpExpiryTime = null;
                await _userManager.UpdateAsync(user);

                return new ResponseDto<object>
                {
                    IsSuccess = true,
                    Message = LocalizationHelper.GetLocalizedMessage("OtpVerified", language)
                };

            }

            return new ResponseDto<object>
            {
                IsSuccess = false,
                Message = LocalizationHelper.GetLocalizedMessage("OtpInvalid", language)
            };

        }

        /// <summary>
        /// Generates JWT Token for authenticated users.
        /// </summary>
        /// <summary>
        /// Generates JWT Token for authenticated users.
        /// </summary>
        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            // 1) إعداد المفاتيح من التكوين
            var secretKey = _configuration["Jwt:SecretKey"]
                ?? throw new Exception("JWT secret missing");
            var issuers = _configuration.GetSection("Jwt:Issuer").Get<string[]>() ?? Array.Empty<string>();
            var audiences = _configuration.GetSection("Jwt:Audience").Get<string[]>() ?? Array.Empty<string>();
            var expiryMin = int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var m) ? m : 1440;

            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            if (keyBytes.Length < 32)
                throw new Exception("JWT secret must be >= 32 bytes");

            // 2) جلب الأدوار
            var roles = await _userManager.GetRolesAsync(user);   // <-- أهم سطر

            // 3) إنشاء قائمة مطالبات
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? ""),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? ""),
                new Claim("AqaratUniqueId", user.AqaratUniqueId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // إضافة Claim لكل دور
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            // 4) إنشاء التوكن
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expiryMin),
                Issuer = issuers.FirstOrDefault(),
                Audience = audiences.FirstOrDefault(),
                SigningCredentials = new SigningCredentials(
                                        new SymmetricSecurityKey(keyBytes),
                                        SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


        /// <summary>
        /// Generates a unique user identifier in the format AQxxxxxxxx.
        /// </summary>
        private async Task<string> GenerateUniqueId()
        {
            // 1️ جلب أكبر AqaratUniqueId موجود حاليًا
            var lastUser = await _dbContext.Users
                .OrderByDescending(u => u.AqaratUniqueId)
                .Select(u => u.AqaratUniqueId)
                .FirstOrDefaultAsync();

            // 2️ إذا لم يكن هناك مستخدمون، نبدأ من "AQ1000000"
            if (string.IsNullOrEmpty(lastUser))
            {
                return "AQ1000000";
            }

            // 3️ استخراج الرقم من `AqaratUniqueId` (يتم إزالة "AQ")
            if (int.TryParse(lastUser.Substring(2), out int lastNumber))
            {
                int newNumber = lastNumber + 1;
                string newUniqueId = "AQ" + newNumber;

                // 4️ التحقق من أن المعرف الجديد غير مستخدم (نادرًا ما يحدث تكرار، لكن هذه خطوة احتياطية)
                while (await _dbContext.Users.AnyAsync(u => u.AqaratUniqueId == newUniqueId))
                {
                    newNumber++; // زيادة الرقم إلى رقم جديد غير مستخدم
                    newUniqueId = "AQ" + newNumber;
                }

                return newUniqueId;
            }

            // 5️ إذا لم يكن `lastUser` يحتوي على رقم صحيح، نبدأ من AQ1000000 لتجنب أي مشاكل
            return "AQ1000000";
        }
        public async Task<ResponseDto<object>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto, string language)
        {

            if (!PhoneNumberValidator.IsValidSaudiPhoneNumber(forgotPasswordDto.PhoneNumber))
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("InvalidPhoneFormat", language)
                };
            }


            var user = await _userManager.FindByNameAsync(forgotPasswordDto.PhoneNumber);
            if (user == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("PhoneNotRegistered", language)
                };
            }

            // 🔹 بدلاً من تكرار منطق توليد الـ OTP، نعتمد على الدالة الموحدة GenerateOtpAsync
            var otpResult = await GenerateOtpForUserAsync(user, language);

            return otpResult;
        }

        public async Task<ResponseDto<object>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto, string language)
        {
            var user = await _userManager.FindByNameAsync(resetPasswordDto.PhoneNumber);
            if (user == null)
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("UserNotFound", language)
                };

            // 🔹 Generate a reset token
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 🔹 Reset password
            var resetResult = await _userManager.ResetPasswordAsync(user, resetToken, resetPasswordDto.NewPassword);
            if (!resetResult.Succeeded)
            {
                var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = string.Format(LocalizationHelper.GetLocalizedMessage("PasswordResetFailed", language), errors)
                };
            }

            // 🔹 Clear OTP after successful reset
            user.OtpCode = null;
            user.OtpExpiryTime = null;
            await _userManager.UpdateAsync(user);

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("PasswordResetSuccess", language)
            };
        }

        public async Task<bool> DeleteUserAsync(string userId, string language)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            user.IsDeleted = true; // تفعيل Soft Delete بدلاً من الحذف النهائي
            await _userManager.UpdateAsync(user);

            return true;
        }
        public async Task<bool> RestoreUserAsync(string userId, string language)
        {
            var user = await _userManager.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || !user.IsDeleted) return false;

            user.IsDeleted = false;
            await _userManager.UpdateAsync(user);

            return true;
        }
        public async Task<ResponseDto<List<FAL_LicenseDto>>> GetFALLicensesAsync(string language)
        {
            var licenses = await _dbContext.FAL_Licenses
                .OrderBy(l => l.SortOrder)
                .Select(l => new FAL_LicenseDto
                {
                    LicenseId = l.LicenseId,
                    LicenseName = language.ToLower() == "ar" ? l.LicenseNameAr : l.LicenseNameEn,
                    SortOrder = l.SortOrder
                })
                .ToListAsync();

            if (licenses == null || licenses.Count == 0)
            {
                return new ResponseDto<List<FAL_LicenseDto>>
                {
                    IsSuccess = false,
                    Message = LocalizationHelper.GetLocalizedMessage("NoLicensesFound", language),
                    Data = new List<FAL_LicenseDto>()
                };
            }

            return new ResponseDto<List<FAL_LicenseDto>>
            {
                IsSuccess = true,
                Message = LocalizationHelper.GetLocalizedMessage("LicensesFetched", language),
                Data = licenses
            };
        }

    }
}