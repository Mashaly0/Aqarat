using Aqarat.Application.DTOs;
using Aqarat.Application.DTOs.WebDashboard;
using Aqarat.Application.Interfaces;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Aqarat.Application.DTOs.WebDashboard.SettingsGeneralDTOs;

namespace Aqarat.Infrastructure.Services
{
    public class WebDashboardService : IWebDashboardService
    {
        private readonly ApplicationDbContext _context;

        public WebDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }




        #region 🏢 Offices
        #endregion

        #region 👤 Owners
        #endregion

        #region 👥 Users

        /*
        public async Task<ResponseDto<bool>> UpdateUserForAdminAsyncOLD(AdminUpdateUserRequestDto dto, string language)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.User.UserId);

            if (user == null)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }

            // 👤 تحديث بيانات المستخدم
            user.FirstName = dto.User.FirstName;
            user.LastName = dto.User.LastName;
            user.Email = dto.User.Email;
            user.PhoneNumber = dto.User.PhoneNumber;
            user.IsPhoneVerified = dto.User.IsPhoneVerified;
            user.UserTypeId = dto.User.UserTypeId;
            user.IsVerifiedByAbsher = dto.User.IsVerifiedByAbsher ?? false;
            user.BusinessName = dto.User.BusinessName;
            user.BusinessLogo = dto.User.BusinessLogo;
            user.ContactPhoneNumber = dto.User.ContactPhoneNumber;
            user.WhatsAppNumber = dto.User.WhatsAppNumber;
            user.CityId = dto.User.CityId;
            user.DistrictId = dto.User.DistrictId;
            user.Latitude = dto.User.Latitude;
            user.Longitude = dto.User.Longitude;
            user.CommercialRegistrationNumber = dto.User.CommercialRegistrationNumber;
            user.CommercialRegistrationPhoto = dto.User.CommercialRegistrationPhoto;
            user.IsCommercialRegistrationVerified = dto.User.IsCommercialRegistrationVerified ?? false;
            user.IsFeatured = dto.User.IsFeatured ?? false;

            var existingCerts = await _context.User_FAL_Certificates
                .Where(c => c.UserId == dto.User.UserId)
                .ToListAsync();

            var incomingCerts = dto.Certificates.Where(c => !string.IsNullOrWhiteSpace(c.CertificateNumber)).ToList();

            // 📌 تحديث أو إضافة
            foreach (var cert in incomingCerts)
            {
                var existing = existingCerts.FirstOrDefault(c => c.LicenseId == cert.LicenseId);

                if (existing != null)
                {
                    existing.CertificateNumber = cert.CertificateNumber;
                    existing.CertificatePhoto = cert.CertificatePhoto;
                    existing.IsDeleted = false;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    _context.User_FAL_Certificates.Add(new User_FAL_Certificate
                    {
                        UserId = dto.User.UserId,
                        LicenseId = cert.LicenseId,
                        CertificateNumber = cert.CertificateNumber,
                        CertificatePhoto = cert.CertificatePhoto,
                        IsVerified = false,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // 🗑 حذف التي لم ترسل
            foreach (var existing in existingCerts)
            {
                var stillExists = incomingCerts.Any(c => c.LicenseId == existing.LicenseId);
                if (!stillExists)
                {
                    existing.IsDeleted = true;
                    existing.DeletedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم تحديث المستخدم والشهادات بنجاح",
                Data = true
            };
        }
        */

        public async Task<ResponseDto<bool>> UpdateUserForAdminAsync(AdminUpdateUserRequestDto dto, string language)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.User.UserId);

            if (user == null)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }

            // 👤 تحديث بيانات المستخدم
            user.FirstName = dto.User.FirstName;
            user.LastName = dto.User.LastName;
            user.Email = dto.User.Email;
            user.PhoneNumber = dto.User.PhoneNumber;
            user.UserTypeId = dto.User.UserTypeId;
            user.BusinessName = dto.User.BusinessName;
            user.BusinessLogo = dto.User.BusinessLogo;
            user.ContactPhoneNumber = dto.User.ContactPhoneNumber;
            user.WhatsAppNumber = dto.User.WhatsAppNumber;
            user.CityId = dto.User.CityId;
            user.DistrictId = dto.User.DistrictId;
            user.Latitude = dto.User.Latitude;
            user.Longitude = dto.User.Longitude;
            user.CommercialRegistrationNumber = dto.User.CommercialRegistrationNumber;
            user.CommercialRegistrationPhoto = dto.User.CommercialRegistrationPhoto;

            // 🔷 الشهادات الحالية للمستخدم
            var existingCerts = await _context.User_FAL_Certificates
                .Where(c => c.UserId == dto.User.UserId)
                .ToListAsync();

            // 🔷 الشهادات المرسلة: فقط التي تحتوي على LicenseId != null && CertificateNumber != null
            var incomingCerts = dto.Certificates?
                .Where(c => c.LicenseId.HasValue && !string.IsNullOrWhiteSpace(c.CertificateNumber))
                .ToList() ?? new List<UserCertificateDto>();

            // 📌 تحديث أو إضافة الشهادات
            foreach (var cert in incomingCerts)
            {
                var existing = existingCerts.FirstOrDefault(c => c.LicenseId == cert.LicenseId.Value);

                if (existing != null)
                {
                    // تحديث شهادة موجودة
                    existing.CertificateNumber = cert.CertificateNumber;
                    existing.CertificatePhoto = cert.CertificatePhoto;
                    existing.IsDeleted = false;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    // إضافة شهادة جديدة
                    _context.User_FAL_Certificates.Add(new User_FAL_Certificate
                    {
                        UserId = dto.User.UserId,
                        LicenseId = cert.LicenseId.Value,
                        CertificateNumber = cert.CertificateNumber,
                        CertificatePhoto = cert.CertificatePhoto,
                        IsVerified = false,
                        IsDeleted = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // 🗑 حذف الشهادات التي لم تُرسل (تمت إزالتها من الواجهة)
            foreach (var existing in existingCerts)
            {
                var stillExists = incomingCerts.Any(c => c.LicenseId.Value == existing.LicenseId);
                if (!stillExists)
                {
                    existing.IsDeleted = true;
                    existing.DeletedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم تحديث المستخدم والشهادات بنجاح",
                Data = true
            };
        }


        public async Task<ResponseDto<AdminUserDetailsDto>> GetUserDetailsForAdminAsync(string userId, string language)
        {
            var user = await _context.Users
                .Include(u => u.UserType)
                .Include(u => u.City)
                .Include(u => u.District)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new ResponseDto<AdminUserDetailsDto>
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }

            var userDto = new AdminUpdateUserDto
            {
                UserId = user.Id,
                UserName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                IsPhoneVerified = user.IsPhoneVerified,
                UserTypeId = user.UserTypeId,
                UserTypeName = user.UserType?.TypeName,
                IsVerifiedByAbsher = user.IsVerifiedByAbsher,
                BusinessName = user.BusinessName,
                BusinessLogo = user.BusinessLogo,
                ContactPhoneNumber = user.ContactPhoneNumber,
                WhatsAppNumber = user.WhatsAppNumber,
                CityId = user.CityId,
                CityName = user.City?.CityNameEn, // لو عندك لغة ممكن تختار En/Ar
                DistrictId = user.DistrictId,
                DistrictName = user.District?.DistrictNameEn,
                Latitude = user.Latitude,
                Longitude = user.Longitude,
                CommercialRegistrationNumber = user.CommercialRegistrationNumber,
                CommercialRegistrationPhoto = user.CommercialRegistrationPhoto,
                IsCommercialRegistrationVerified = user.IsCommercialRegistrationVerified,
                AqaratUniqueId = user.AqaratUniqueId,
                ReferrerAqaratUniqueId = user.ReferrerAqaratUniqueId,
                OtpCode = user.OtpCode,
                OtpExpiryTime = user.OtpExpiryTime,
                IsFeatured = user.IsFeatured,
                IsDeleted = user.IsDeleted,
                DeletedAt = user.DeletedAt
            };

            var allLicenses = await _context.FAL_Licenses
                .OrderBy(l => l.SortOrder)
                .Select(l => new FALLicenseDto
                {
                    LicenseId = l.LicenseId,
                    LicenseNameEn = l.LicenseNameEn,
                    LicenseNameAr = l.LicenseNameAr,
                    SortOrder = l.SortOrder
                })
                .ToListAsync();

            var userCertificates = await _context.User_FAL_Certificates
                .Where(c => c.UserId == userId)
                .Select(c => new UserCertificateDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    LicenseId = c.LicenseId,
                    CertificateNumber = c.CertificateNumber,
                    CertificatePhoto = c.CertificatePhoto,
                    IsVerified = c.IsVerified,
                    IsDeleted = c.IsDeleted,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    DeletedAt = c.DeletedAt
                })
                .ToListAsync();

            var result = new AdminUserDetailsDto
            {
                User = userDto,
                AllLicenses = allLicenses,
                UserCertificates = userCertificates
            };

            return new ResponseDto<AdminUserDetailsDto>
            {
                IsSuccess = true,
                Data = result
            };
        }

        public async Task<ResponseDto<List<AdminUserDetailsDto>>> GetAllUsersDetailsForAdminAsync(string language, string? requiredType)
        {
            var isArabic = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);

            var officeTypeIds = new List<Guid>
            {
                Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Guid.Parse("44444444-4444-4444-4444-444444444444")
            };

            var AllBrokerIndividual = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var AllMainOffices = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var AllOwnersId = Guid.Parse("22222222-2222-2222-2222-222222222222");



            var query = _context.Users
            .Include(u => u.UserType)
            .Include(u => u.City)
            .Include(u => u.District)
            .AsQueryable();

            if (string.IsNullOrWhiteSpace(requiredType) || requiredType == "AllUsers")
            {
                query = query.IgnoreQueryFilters();
            }
            else
            {
                switch (requiredType)
                {
                    case "AllOffices":
                        query = query.Where(u =>
                            u.UserTypeId != null &&
                            officeTypeIds.Contains(u.UserTypeId.Value));
                        break;

                    case "MainOffices":
                        query = query.Where(u =>
                            u.UserTypeId != null &&
                            u.UserTypeId.Value == AllMainOffices &&
                           string.IsNullOrEmpty(u.ReferrerAqaratUniqueId) &&
                            u.IsCommercialRegistrationVerified == true);
                        break;

                    case "AllBrokerIndividual":
                        query = query.Where(u =>
                            u.UserTypeId != null &&
                            u.UserTypeId.Value == AllBrokerIndividual &&
                             u.IsCommercialRegistrationVerified == true);
                        break;

                    case "AllOwners":
                        query = query.Where(u =>
                            u.UserTypeId != null &&
                            u.UserTypeId.Value == AllOwnersId);
                        break;


                    case "SubOffices":
                        query = query.Where(u =>
                            u.UserTypeId != null &&
                            u.UserTypeId.Value == AllMainOffices &&
                            !string.IsNullOrWhiteSpace(u.ReferrerAqaratUniqueId) &&
                             u.IsCommercialRegistrationVerified == true);
                        break;

                    case "PendingOffices":
                        query = query.Where(u =>
                            u.UserTypeId != null &&
                            officeTypeIds.Contains(u.UserTypeId.Value) &&
                            u.IsCommercialRegistrationVerified == false);
                        break;

                    default:
                        // fallback, optional: treat unknown values same as AllUsers
                        query = query.IgnoreQueryFilters();
                        break;
                }
            }

            var users = await query.ToListAsync();

            if (users == null || users.Count == 0)
            {
                return new ResponseDto<List<AdminUserDetailsDto>>
                {
                    IsSuccess = false,
                    Message = isArabic ? "لم يتم العثور على مستخدمين" : "No users found",
                    Data = new List<AdminUserDetailsDto>()
                };
            }


            var allLicenses = await _context.FAL_Licenses
                .OrderBy(l => l.SortOrder)
                .Select(l => new FALLicenseDto
                {
                    LicenseId = l.LicenseId,
                    LicenseNameEn = l.LicenseNameEn,
                    LicenseNameAr = l.LicenseNameAr,
                    SortOrder = l.SortOrder
                })
                .ToListAsync();

            var allCertificates = await _context.User_FAL_Certificates.ToListAsync();

            var result = users.Select(user =>
            {
                var userDto = new AdminUpdateUserDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    PhoneNumber = user.PhoneNumber,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    IsPhoneVerified = user.IsPhoneVerified,
                    UserTypeId = user.UserTypeId,
                    UserTypeName = user.UserType?.TypeName,
                    IsVerifiedByAbsher = user.IsVerifiedByAbsher,
                    BusinessName = user.BusinessName,
                    BusinessLogo = user.BusinessLogo,
                    ContactPhoneNumber = user.ContactPhoneNumber,
                    WhatsAppNumber = user.WhatsAppNumber,
                    CityId = user.CityId,
                    CityName = isArabic ? user.City?.CityNameAr : user.City?.CityNameEn,
                    DistrictId = user.DistrictId,
                    DistrictName = isArabic ? user.District?.DistrictNameAr : user.District?.DistrictNameEn,
                    Latitude = user.Latitude,
                    Longitude = user.Longitude,
                    CommercialRegistrationNumber = user.CommercialRegistrationNumber,
                    CommercialRegistrationPhoto = user.CommercialRegistrationPhoto,
                    IsCommercialRegistrationVerified = user.IsCommercialRegistrationVerified,
                    AqaratUniqueId = user.AqaratUniqueId,
                    ReferrerAqaratUniqueId = user.ReferrerAqaratUniqueId,
                    OtpCode = user.OtpCode,
                    OtpExpiryTime = user.OtpExpiryTime,
                    IsFeatured = user.IsFeatured,
                    IsDeleted = user.IsDeleted,
                    DeletedAt = user.DeletedAt
                };

                var userCertificates = allCertificates
                    .Where(c => c.UserId == user.Id)
                    .Select(c => new UserCertificateDto
                    {
                        Id = c.Id,
                        UserId = c.UserId,
                        LicenseId = c.LicenseId,
                        CertificateNumber = c.CertificateNumber,
                        CertificatePhoto = c.CertificatePhoto,
                        IsVerified = c.IsVerified,
                        IsDeleted = c.IsDeleted,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        DeletedAt = c.DeletedAt
                    }).ToList();

                return new AdminUserDetailsDto
                {
                    User = userDto,
                    AllLicenses = allLicenses,
                    UserCertificates = userCertificates
                };
            }).ToList();

            return new ResponseDto<List<AdminUserDetailsDto>>
            {
                IsSuccess = true,
                Data = result
            };
        }




        #endregion

        #region 🏠 Properties


        public async Task<ResponseDto<object>> UpdatePropertyStatusOnlyAsync(long id, byte status)
        {
            var property = await _context.Properties.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "العقار غير موجود"
                };
            }

            if (status > 2)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "الحالة غير صحيحة"
                };
            }

            // تحديث ReviewStatus بناءً على status
            switch (status)
            {
                case 0:
                    property.ReviewStatus = Domain.Enums.ModerationStatus.Pending;
                    property.UpdatedAt = DateTime.UtcNow;
                    property.IsActive = false;               // تعطيل العقار عند الرفض

                    break;

                case 1:
                    property.ReviewStatus = Domain.Enums.ModerationStatus.Approved;
                    property.UpdatedAt = DateTime.UtcNow;
                    property.IsActive = true;                // تفعيل العقار عند الموافقة
                    break;

                case 2:
                    property.ReviewStatus = Domain.Enums.ModerationStatus.Rejected;
                    property.UpdatedAt = DateTime.UtcNow;
                    property.IsActive = false;               // تعطيل العقار عند الرفض
                    break;
            }




            property.PropertyStatusId = status;
            property.UpdatedAt = DateTime.UtcNow;


            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = "تم تحديث حالة العقار بنجاح"
            };
        }


        public async Task<ResponseDto<object>> UpdatePropertyStatusAsync(long id, string field, object value)
        {
            var property = await _context.Properties.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
            if (property == null)
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "العقار غير موجود"
                };
            }

            if (field == "isActive")
                property.IsActive = Convert.ToBoolean(value);
            else if (field == "isDeleted")
            {
                property.IsDeleted = Convert.ToBoolean(value);
                property.DeletedAt = property.IsDeleted ? DateTime.UtcNow : null;
            }
            else if (field == "propertyStatusId")
            {
                if (!byte.TryParse(value.ToString(), out byte statusId) || statusId > 2)
                {
                    return new ResponseDto<object>
                    {
                        IsSuccess = false,
                        Message = "الحالة غير صحيحة"
                    };
                }
                property.PropertyStatusId = statusId;
            }
            else
            {
                return new ResponseDto<object>
                {
                    IsSuccess = false,
                    Message = "الحقل غير مدعوم"
                };
            }

            property.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponseDto<object>
            {
                IsSuccess = true,
                Message = "تم تحديث الحالة بنجاح"
            };
        }


        #endregion

        #region 📝 Property Requests

        public async Task<List<PropertyRequestSimpleDto>> GetAllPropertyRequestsSimpleAsync(string language, string? requiredType)
        {
            bool isArabic = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);

            var query = _context.PropertyRequests
                .Include(r => r.PropertyCategory)
                .Include(r => r.PropertyType)
                .Include(r => r.City)
                .Include(r => r.Districts)
                    .ThenInclude(pd => pd.District)
                .Where(r => !r.IsDeleted);

            if (string.IsNullOrWhiteSpace(requiredType) || requiredType == "AllPropertyRequests")
            {
                // لا شيء إضافي
            }
            else if (requiredType == "PendingPropertyRequests")
            {
                query = query.Where(r => r.Status == AppConstants.UnderReviewStatusId);
            }

            return await query
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new PropertyRequestSimpleDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    Purpose = r.Purpose,
                    MinMonthlyRent = r.MinMonthlyRent,
                    MaxMonthlyRent = r.MaxMonthlyRent,
                    MinYearlyRent = r.MinYearlyRent,
                    MaxYearlyRent = r.MaxYearlyRent,
                    MinPurchasePrice = r.MinPurchasePrice,
                    MaxPurchasePrice = r.MaxPurchasePrice,
                    PurchasePaymentType = r.PurchasePaymentType,
                    RequiredArea = r.RequiredArea,
                    PropertyCategoryName = isArabic ? r.PropertyCategory.PropertyCategoryNameAr : r.PropertyCategory.PropertyCategoryNameEn,
                    PropertyTypeName = isArabic ? r.PropertyType.PropertyTypeNameAr : r.PropertyType.PropertyTypeNameEn,
                    CityName = isArabic ? r.City.CityNameAr : r.City.CityNameEn,
                    IsFeatured = r.IsFeatured,
                    ContactPhoneNumber = r.ContactPhoneNumber,
                    WhatsAppNumber = r.WhatsAppNumber,
                    Status = r.Status,
                    DistrictNames = r.Districts
                        .Select(d => isArabic ? d.District.DistrictNameAr : d.District.DistrictNameEn)
                        .ToList()
                })
                .ToListAsync();
        }



        #endregion

        #region 📢 Advertisements



        #endregion

        #region 💳 Payments
        #endregion

        #region 🔐 Roles & Admins
        #endregion

        #region ⚙️ Settings



        public async Task<ResponseDto<bool>> DeletePropertyTypeAsync(int id)
        {
            var type = await _context.PropertyTypes.FindAsync(id);
            if (type == null || type.IsDeleted)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "النوع غير موجود أو محذوف مسبقًا"
                };
            }

            type.IsDeleted = true;
            type.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم حذف النوع بنجاح",
                Data = true
            };
        }


        public async Task<ResponseDto<bool>> AddPropertyTypeAsync(AddPropertyTypeDto dto)
        {
            _context.PropertyTypes.Add(new PropertyType
            {
                Id = Guid.NewGuid(),
                CategoryId = dto.PropertyCategoryId,
                PropertyTypeNameAr = dto.PropertyTypeNameAr,
                PropertyTypeNameEn = dto.PropertyTypeNameEn,
                SortOrder = dto.SortOrder,
                IsDeleted = false
            });

            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تمت إضافة نوع العقار بنجاح",
                Data = true
            };
        }


        public async Task<ResponseDto<bool>> UnmapAttributeAsync(int id)
        {
            var mapping = await _context.PropertyAttributeMappings.FindAsync(id);
            if (mapping == null)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "لم يتم العثور على هذا الربط."
                };
            }

            mapping.IsDeleted = true;
            mapping.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم حذف الخاصية من النوع",
                Data = true
            };
        }



        public async Task<ResponseDto<bool>> UnmapFeatureAsync(int id)
        {
            var mapping = await _context.PropertyFeatureMappings.FindAsync(id);
            if (mapping == null)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "لم يتم العثور على هذا الربط."
                };
            }

            mapping.IsDeleted = true;
            mapping.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم حذف الميزة من النوع",
                Data = true
            };
        }


        public class IdOnlyDto
        {
            public int Id { get; set; }
        }

        public async Task<ResponseDto<bool>> MapAttributeToTypeAsync(MapAttributeToTypeDto dto)
        {
            var exists = await _context.PropertyAttributeMappings.AnyAsync(m =>
                m.PropertyTypeId == dto.PropertyTypeId &&
                m.PropertyCategoryId == dto.PropertyCategoryId &&
                m.PropertyAttributeId == dto.PropertyAttributeId &&
                !m.IsDeleted);

            if (exists)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "الخاصية مرتبطة مسبقًا."
                };
            }

            _context.PropertyAttributeMappings.Add(new PropertyAttributeMapping
            {
                PropertyTypeId = dto.PropertyTypeId,
                PropertyCategoryId = dto.PropertyCategoryId,
                PropertyAttributeId = dto.PropertyAttributeId,
                SortOrder = 0, // أو القيمة المناسبة
                IsRequired = false
            });


            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم ربط الخاصية بنجاح.",
                Data = true
            };
        }

        public async Task<ResponseDto<bool>> MapFeatureToTypeAsync(MapFeatureToTypeDto dto)
        {
            var exists = await _context.PropertyFeatureMappings.AnyAsync(f =>
                f.PropertyTypeId == dto.PropertyTypeId &&
                f.PropertyCategoryId == dto.PropertyCategoryId &&
                f.PropertyFeatureId == dto.PropertyFeatureId &&
                !f.IsDeleted);

            if (exists)
            {
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    Message = "الميزة مرتبطة مسبقًا."
                };
            }

            _context.PropertyFeatureMappings.Add(new PropertyFeatureMapping
            {
                PropertyTypeId = dto.PropertyTypeId,
                PropertyCategoryId = dto.PropertyCategoryId,
                PropertyFeatureId = dto.PropertyFeatureId,
                SortOrder = 0,
                IsRequired = false
            });

            await _context.SaveChangesAsync();

            return new ResponseDto<bool>
            {
                IsSuccess = true,
                Message = "تم ربط الميزة بنجاح.",
                Data = true
            };
        }

        public async Task<ResponseDto<List<CategoryWithTypesDto>>> GetCategories()
        {
            var categories = await _context.PropertyCategories
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            return new ResponseDto<List<CategoryWithTypesDto>>
            {
                IsSuccess = true,
                Message = "Types and mappings fetched",
                Data = categories.Select(c => new CategoryWithTypesDto()
                {
                    CategoryId = c.Id,
                    CategoryNameAr = c.PropertyCategoryNameAr,
                    CategoryNameEn = c.PropertyCategoryNameEn
                }).ToList()
            };
        }
        public async Task<ResponseDto<List<CategoryWithTypesDto>>> GetCategoriesWithTypesAndMappingsAsync()
        {
            var categories = await _context.PropertyCategories
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            var types = await _context.PropertyTypes
                .Where(pt => !pt.IsDeleted)
                .ToListAsync();

            var attributeMappings = await _context.PropertyAttributeMappings
                .Include(m => m.PropertyAttribute)
                .Where(m => !m.IsDeleted)
                .ToListAsync();

            var featureMappings = await _context.PropertyFeatureMappings
                .Include(f => f.PropertyFeature)
                .Where(f => !f.IsDeleted)
                .ToListAsync();

            var result = categories.Select(cat => new CategoryWithTypesDto
            {
                CategoryId = cat.Id,
                CategoryNameAr = cat.PropertyCategoryNameAr,
                CategoryNameEn = cat.PropertyCategoryNameEn,
                Types = types
                    .Where(t => t.CategoryId == cat.Id)
                    .OrderBy(t => t.SortOrder)
                    .Select(t => new PropertyTypeDashboardDto
                    {
                        TypeId = t.Id,
                        TypeNameAr = t.PropertyTypeNameAr,
                        TypeNameEn = t.PropertyTypeNameEn,
                        SortOrder = t.SortOrder,
                        CategoryId = cat.Id,
                        Attributes = attributeMappings
                            .Where(m => m.PropertyTypeId == t.Id && m.PropertyCategoryId == cat.Id)
                            .Select(m => new DashboardPropertyAttributeDto
                            {
                                Id = m.PropertyAttribute.Id,
                                MappingId = m.Id,
                                NameAr = m.PropertyAttribute.PropertyAttributeNameAr,
                                NameEn = m.PropertyAttribute.PropertyAttributeNameEn,
                                Type = m.PropertyAttribute.PropertyAttributeType,
                                UnitAr = m.PropertyAttribute.PropertyAttributeUnitAr,
                                UnitEn = m.PropertyAttribute.PropertyAttributeUnitEn
                            }).ToList(),

                        Features = featureMappings
                            .Where(f => f.PropertyTypeId == t.Id && f.PropertyCategoryId == cat.Id)
                            .Select(f => new DashboardPropertyFeatureDto
                            {
                                Id = f.PropertyFeature.Id,
                                MappingId = f.Id,
                                NameAr = f.PropertyFeature.PropertyFeatureNameAr,
                                NameEn = f.PropertyFeature.PropertyFeatureNameEn,
                                Type = f.PropertyFeature.PropertyFeatureType,
                                UnitAr = f.PropertyFeature.PropertyFeatureUnitAr,
                                UnitEn = f.PropertyFeature.PropertyFeatureUnitEn
                            }).ToList()
                    }).ToList()
            }).ToList();

            return new ResponseDto<List<CategoryWithTypesDto>>
            {
                IsSuccess = true,
                Message = "Types and mappings fetched",
                Data = result
            };
        }


        public async Task<ResponseDto<List<DashboardPropertyAttributeDto>>> GetAllPropertyAttributesAsync(string language)
        {
            var attributes = await _context.PropertyAttributes
                .Where(a => !a.IsDeleted)
                .OrderBy(a => a.SortOrder)
                .Select(a => new DashboardPropertyAttributeDto
                {
                    Id = a.Id,
                    NameAr = a.PropertyAttributeNameAr,
                    NameEn = a.PropertyAttributeNameEn,
                    Type = a.PropertyAttributeType,
                    UnitAr = a.PropertyAttributeUnitAr,
                    UnitEn = a.PropertyAttributeUnitEn
                })
                .ToListAsync();

            return new ResponseDto<List<DashboardPropertyAttributeDto>>
            {
                IsSuccess = true,
                Message = "Attributes fetched",
                Data = attributes
            };
        }

        public async Task<ResponseDto<List<DashboardPropertyFeatureDto>>> GetAllPropertyFeaturesAsync(string language)
        {
            var features = await _context.PropertyFeatures
                .Where(f => !f.IsDeleted)
                .OrderBy(f => f.SortOrder)
                .Select(f => new DashboardPropertyFeatureDto
                {
                    Id = f.Id,
                    NameAr = f.PropertyFeatureNameAr,
                    NameEn = f.PropertyFeatureNameEn,
                    Type = f.PropertyFeatureType,
                    UnitAr = f.PropertyFeatureUnitAr,
                    UnitEn = f.PropertyFeatureUnitEn
                })
                .ToListAsync();

            return new ResponseDto<List<DashboardPropertyFeatureDto>>
            {
                IsSuccess = true,
                Message = "Features fetched",
                Data = features
            };
        }



        #endregion




    }


}