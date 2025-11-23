using Aqarat.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.Reflection.Emit;


namespace Aqarat.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<UserType> UserTypes { get; set; }
        public DbSet<FAL_License> FAL_Licenses { get; set; }
        public DbSet<User_FAL_Certificate> User_FAL_Certificates { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<PropertyCategory> PropertyCategories { get; set; }
        public DbSet<PropertyType> PropertyTypes { get; set; }
        public DbSet<PropertyStatus> PropertyStatuses { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyView> PropertyViews { get; set; }
        public DbSet<PropertyAttribute> PropertyAttributes { get; set; }
        public DbSet<PropertyAttributeMapping> PropertyAttributeMappings { get; set; }
        public DbSet<PropertyAttributeValue> PropertyAttributeValues { get; set; }
        public DbSet<PropertyMedia> PropertyMedia { get; set; }
        public DbSet<PropertyFeature> PropertyFeatures { get; set; }
        public DbSet<PropertyFeatureMapping> PropertyFeatureMappings { get; set; }
        public DbSet<PropertyFeatureValue> PropertyFeatureValues { get; set; }
        public DbSet<PropertyRequest> PropertyRequests { get; set; }
        public DbSet<PropertyRequestDistrict> PropertyRequestDistricts { get; set; }
        public DbSet<PropertyRequestResponse> PropertyRequestResponses { get; set; }
        public DbSet<Advertisement> Advertisements { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<ContactLog> ContactLogs { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<SavedCard> SavedCards { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<WebhookRegistration> WebhookRegistrations { get; set; }
        public DbSet<WebhookLog> WebhookLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<StaticContent> StaticContents { get; set; }
        public DbSet<DistrictRatingCriterion> DistrictRatingCriteria { get; set; }
        public DbSet<DistrictRatingCriterionMVP> DistrictRatingCriteriaMVP { get; set; }
        public DbSet<ReviewLog> ReviewLogs { get; set; }
        public DbSet<DistrictRating> DistrictRatings { get; set; }
        public DbSet<DistrictRatingMVP> DistrictRatingsMVP { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Region>().ToTable("Regions", tb => tb.ExcludeFromMigrations());
            builder.Entity<City>().ToTable("Cities", tb => tb.ExcludeFromMigrations());
            builder.Entity<District>().ToTable("Districts", tb => tb.ExcludeFromMigrations());


            builder.Entity<ContactMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ContactPhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.MessageType).IsRequired();
                entity.Property(e => e.MessageBody).IsRequired().HasMaxLength(2000);
            });


            // ✅ ضمان أن كل يوزر لا يمكنه إضافة نفس العقار مرتين للمفضلة
            builder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.PropertyId })
                .IsUnique();

            builder.Entity<Payment>()
                .HasIndex(p => p.PaymentGatewayId)
                .IsUnique();

            // تحديد العلاقة بين الإعلان والمستخدم
            builder.Entity<Advertisement>()
                .HasOne(a => a.User)
                .WithMany() // لا حاجة لإضافة مجموعة من الإعلانات داخل `ApplicationUser` ما لم تكن ضرورية
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //***** نظام طلب عقار *****//
            // فلترة الطلبات المحذوفة
            builder.Entity<PropertyRequest>().HasQueryFilter(pr => !pr.IsDeleted);

            // العلاقة بين الطلب والمدينة (One-to-Many)
            builder.Entity<PropertyRequest>()
                .HasOne(pr => pr.City)
                .WithMany()
                .HasForeignKey(pr => pr.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PropertyRequest>()
                .HasOne(pr => pr.PropertyCategory)
                .WithMany()
                .HasForeignKey(pr => pr.PropertyCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PropertyRequest>()
                .HasOne(pr => pr.PropertyType)
                .WithMany()
                .HasForeignKey(pr => pr.PropertyTypeId)
                .OnDelete(DeleteBehavior.Restrict);


            // العلاقة بين الطلب والأحياء (Many-to-Many)
            builder.Entity<PropertyRequestDistrict>()
                .HasOne(prd => prd.Request)
                .WithMany(pr => pr.Districts)
                .HasForeignKey(prd => prd.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PropertyRequestDistrict>()
                .HasOne(prd => prd.District)
                .WithMany()
                .HasForeignKey(prd => prd.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة بين الطلب والردود (One-to-Many)
            builder.Entity<PropertyRequestResponse>()
                .HasOne(prr => prr.Request)
                .WithMany(pr => pr.Responses)
                .HasForeignKey(prr => prr.RequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // العلاقة بين الرد والوسيط العقاري
            builder.Entity<PropertyRequestResponse>()
                .HasOne(prr => prr.Agent)
                .WithMany()
                .HasForeignKey(prr => prr.AgentId)
                .OnDelete(DeleteBehavior.Restrict);
            //***** نظام طلب عقار *****//


            //Hide IsDeleted = true - Records
            builder.Entity<ApplicationUser>().HasQueryFilter(u => !u.IsDeleted);

            // إضافة فهرسة للبحث السريع عن المستخدمين برقم الهاتف
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            // Unique Constraint on AqaratUniqueId
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.AqaratUniqueId)
                .IsUnique();

            // Unique Constraint on Commercial Registration Number
            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.CommercialRegistrationNumber)
                .IsUnique();

            // Many-to-Many Relationship: Users ↔ FAL Licenses
            builder.Entity<User_FAL_Certificate>()
                .HasOne(uf => uf.User)
                .WithMany(u => u.FAL_Certificates)
                .HasForeignKey(uf => uf.UserId);


            builder.Entity<User_FAL_Certificate>()
                .HasOne(uf => uf.License)
                .WithMany(l => l.UserCertificates)
                .HasForeignKey(uf => uf.LicenseId);

            builder.Entity<DistrictRating>()
            .HasIndex(dr => new { dr.DistrictId, dr.UserId, dr.CriterionId });

            builder.Entity<DistrictRatingMVP>()
            .HasIndex(dr => new { dr.DistrictId, dr.UserId, dr.CriterionId });

            builder.Entity<DistrictRating>()
                .HasOne(dr => dr.District)
                .WithMany(d => d.DistrictRatings)
                .HasForeignKey(dr => dr.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DistrictRatingMVP>()
                .HasOne(dr => dr.District)
                .WithMany(d => d.DistrictRatingsMVP)
                .HasForeignKey(dr => dr.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<DistrictRating>()
                .HasOne(dr => dr.Criterion)
                .WithMany()
                .HasForeignKey(dr => dr.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DistrictRatingMVP>()
                .HasOne(dr => dr.Criterion)
                .WithMany()
                .HasForeignKey(dr => dr.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DistrictRating>()
                .HasOne(dr => dr.User)
                .WithMany()
                .HasForeignKey(dr => dr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DistrictRatingMVP>()
                .HasOne(dr => dr.User)
                .WithMany()
                .HasForeignKey(dr => dr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ReviewLog>(e =>
            {
                e.HasIndex(x => new { x.ResourceType, x.ResourceId, x.CreatedAt });
                e.HasIndex(x => x.ReviewerUserId);
            });


            builder.Entity<UserType>().HasData(
                new UserType
                {
                    UserTypeId = AppConstants.UserTypePropertySeeker,
                    TypeName = "Property Seeker",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new UserType
                {
                    UserTypeId = AppConstants.UserTypePropertyOwner,
                    TypeName = "Property Owner",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new UserType
                {
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    TypeName = "Broker - Commercial",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new UserType
                {
                    UserTypeId = AppConstants.UserTypeBrokerIndividual,
                    TypeName = "Broker - Individual",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            builder.Entity<PropertyAttributeMapping>()
                .HasOne(pam => pam.PropertyAttribute)
                .WithMany()
                .HasForeignKey(pam => pam.PropertyAttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PropertyAttributeMapping>()
                .HasOne(pam => pam.PropertyCategory)
                .WithMany()
                .HasForeignKey(pam => pam.PropertyCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PropertyAttributeMapping>()
                .HasOne(pam => pam.PropertyType)
                .WithMany()
                .HasForeignKey(pam => pam.PropertyTypeId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<PropertyFeatureMapping>()
                .HasOne(pfm => pfm.PropertyFeature)
                .WithMany()
                .HasForeignKey(pfm => pfm.PropertyFeatureId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ حل المشكلة

            builder.Entity<PropertyFeatureMapping>()
                .HasOne(pfm => pfm.PropertyCategory)
                .WithMany()
                .HasForeignKey(pfm => pfm.PropertyCategoryId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ أيضاً امن

            builder.Entity<PropertyFeatureMapping>()
                .HasOne(pfm => pfm.PropertyType)
                .WithMany()
                .HasForeignKey(pfm => pfm.PropertyTypeId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ تفادي المسار المتعدد




            // ----------------- Hybrid Global Query Filters for Soft Deletes -----------------
            // These filters automatically exclude deleted records unless "IncludeDeleted" is enabled.

            builder.Entity<City>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<District>().HasQueryFilter(d => !d.IsDeleted);
            builder.Entity<PropertyCategory>().HasQueryFilter(pc => !pc.IsDeleted);
            builder.Entity<PropertyType>().HasQueryFilter(pt => !pt.IsDeleted);
            builder.Entity<Property>().HasQueryFilter(p => !p.IsDeleted);
            builder.Entity<PropertyView>().HasQueryFilter(pv => !pv.IsDeleted);
            builder.Entity<PropertyAttribute>().HasQueryFilter(pa => !pa.IsDeleted);
            builder.Entity<PropertyAttributeValue>().HasQueryFilter(pav => !pav.IsDeleted);
            builder.Entity<PropertyMedia>().HasQueryFilter(pm => !pm.IsDeleted);
            builder.Entity<PropertyFeature>().HasQueryFilter(pf => !pf.IsDeleted);
            builder.Entity<PropertyFeatureValue>().HasQueryFilter(pfv => !pfv.IsDeleted);


            // ----------------- Define Relationships -----------------

            // City -> District: One-to-many with cascade on delete
            builder.Entity<District>()
                .HasOne(d => d.City)
                .WithMany(c => c.Districts)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.Cascade);

            // PropertyCategory -> PropertyType: One-to-many with cascade
            builder.Entity<PropertyType>()
                .HasOne(pt => pt.PropertyCategory)
                .WithMany(pc => pc.PropertyTypes)
                .HasForeignKey(pt => pt.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // PropertyStatus: Relationship in Property (each property must have a status)
            builder.Entity<Property>()
                .HasOne(p => p.PropertyStatus)
                .WithMany() // If you wish to add a navigation property to PropertyStatus, adjust accordingly.
                .HasForeignKey(p => p.PropertyStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Property -> ApplicationUser (owner): One-to-many
            builder.Entity<Property>()
                .HasOne(p => p.User)
                .WithMany() // Optionally add a navigation property in ApplicationUser.
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Property -> City & District (for location)
            builder.Entity<Property>()
                .HasOne(p => p.City)
                .WithMany() // Add navigation in City if desired.
                .HasForeignKey(p => p.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Property>()
                .HasOne(p => p.District)
                .WithMany() // Add navigation in District if desired.
                .HasForeignKey(p => p.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            // Property -> PropertyCategory & PropertyType
            builder.Entity<Property>()
                .HasOne(p => p.Category)
                .WithMany() // Optionally add a navigation property.
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Property>()
                .HasOne(p => p.PropertyType)
                .WithMany() // Optionally add a navigation property.
                .HasForeignKey(p => p.PropertyTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // PropertyView -> Property (and optional ApplicationUser)
            builder.Entity<PropertyView>()
                .HasOne(pv => pv.Property)
                .WithMany(p => p.PropertyViews)
                .HasForeignKey(pv => pv.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PropertyView>()
                .HasOne(pv => pv.User)
                .WithMany() // Optionally add a navigation property in ApplicationUser.
                .HasForeignKey(pv => pv.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            // PropertyAttributeValue: Each value belongs to a Property and an Attribute.
            builder.Entity<PropertyAttributeValue>()
                .HasOne(pav => pav.Property)
                .WithMany(p => p.PropertyAttributeValues)
                .HasForeignKey(pav => pav.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PropertyAttributeValue>()
                .HasOne(pav => pav.PropertyAttribute)
                .WithMany(pa => pa.PropertyAttributeValues)
                .HasForeignKey(pav => pav.PropertyAttributeId)
                .OnDelete(DeleteBehavior.Cascade);

            // PropertyMedia -> Property: One-to-many
            builder.Entity<PropertyMedia>()
                .HasOne(pm => pm.Property)
                .WithMany(p => p.PropertyMedia)
                .HasForeignKey(pm => pm.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ApplicationUser>()
            .HasOne(p => p.City)
            .WithMany() // Add navigation in City if desired.
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasOne(p => p.District)
                .WithMany() // Add navigation in District if desired.
                .HasForeignKey(p => p.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<ContactLog>()
            .HasOne(cl => cl.User)
            .WithMany()
            .HasForeignKey(cl => cl.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ContactLog>()
                .HasOne(cl => cl.BusinessOwner)
                .WithMany()
                .HasForeignKey(cl => cl.BusinessOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ContactLog>()
                .HasOne(cl => cl.Property)
                .WithMany()
                .HasForeignKey(cl => cl.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Region>()
            .HasMany(r => r.Cities)
            .WithOne(c => c.Region)
            .HasForeignKey(c => c.RegionId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<City>()
                .HasMany(c => c.Districts)
                .WithOne(d => d.City)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.Restrict);



            // ----------------- Indexes -----------------
            // إضافة فهرس على اسمي المدينة باللغتين لضمان أداء أفضل عند البحث
            builder.Entity<City>().HasIndex(c => new { c.CityNameEn, c.CityNameAr });
            // إضافة فهرس يشمل معرف المدينة + اسمي الحي باللغتين لبحث سريع
            builder.Entity<District>().HasIndex(d => new { d.CityId, d.DistrictNameEn, d.DistrictNameAr });
            builder.Entity<Property>().HasIndex(p => p.CityId);
            builder.Entity<Property>().HasIndex(p => p.DistrictId);
            builder.Entity<Property>().HasIndex(p => p.CategoryId);
            builder.Entity<Property>().HasIndex(p => p.PropertyTypeId);


            builder.Entity<Property>()
                .Property(p => p.Latitude)
                .HasColumnType("decimal(10, 6)"); // يسمح بـ 6 أرقام عشرية
            builder.Entity<Property>()
                .Property(p => p.Longitude)
                .HasColumnType("decimal(10, 6)"); // يسمح بـ 6 أرقام عشرية
            // Ensure Location is stored as a Geography column
            builder.Entity<Property>().Property(p => p.Location).HasColumnType("geography");

            builder.Entity<ApplicationUser>()
                .Property(p => p.Latitude)
                .HasColumnType("decimal(10, 6)"); // يسمح بـ 6 أرقام عشرية
            builder.Entity<ApplicationUser>()
                .Property(p => p.Longitude)
                .HasColumnType("decimal(10, 6)"); // يسمح بـ 6 أرقام عشرية
                                                  // Ensure Location is stored as a Geography column
            builder.Entity<ApplicationUser>()
                .Property(p => p.Location)
                .HasColumnType("geography");


            // 1- عرِّف الأدوار
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = AppConstants.SuperAdminId.ToString(),
                    Name = AppConstants.SuperAdmin,
                    NormalizedName = AppConstants.SuperAdmin.ToUpper()
                },
                new IdentityRole
                {
                    Id = AppConstants.AdminId.ToString(),
                    Name = AppConstants.Admin,
                    NormalizedName = AppConstants.Admin.ToUpper()
                },
                new IdentityRole
                {
                    Id = AppConstants.ModeratorId.ToString(),
                    Name = AppConstants.Moderator,
                    NormalizedName = AppConstants.Moderator.ToUpper()
                },
                new IdentityRole
                {
                    Id = AppConstants.BrokerComId.ToString(),
                    Name = AppConstants.BrokerCommercial,
                    NormalizedName = AppConstants.BrokerCommercial.ToUpper()
                },
                new IdentityRole
                {
                    Id = AppConstants.BrokerIndId.ToString(),
                    Name = AppConstants.BrokerIndividual,
                    NormalizedName = AppConstants.BrokerIndividual.ToUpper()
                },
                new IdentityRole
                {
                    Id = AppConstants.PropertyOwnerId.ToString(),
                    Name = AppConstants.PropertyOwner,
                    NormalizedName = AppConstants.PropertyOwner.ToUpper()
                },
                new IdentityRole
                {
                    Id = AppConstants.PropertySeekerId.ToString(),
                    Name = AppConstants.PropertySeeker,
                    NormalizedName = AppConstants.PropertySeeker.ToUpper()
                }
            );



            // Additional indexes for performance can be added as needed

            var residentialCategoryId = AppConstants.ResidentialCategoryId;
            var commercialCategoryId = AppConstants.CommercialCategoryId;
            // إضافة التصنيفات أولًا ✅
            builder.Entity<PropertyCategory>().HasData(
                    new PropertyCategory { Id = residentialCategoryId, PropertyCategoryNameAr = "سكني", PropertyCategoryNameEn = "Residential", SortOrder = 1, IsDeleted = false },
                    new PropertyCategory { Id = commercialCategoryId, PropertyCategoryNameAr = "تجاري", PropertyCategoryNameEn = "Commercial", SortOrder = 2, IsDeleted = false }
                );

            // إضافة الأنواع بعد التصنيفات ✅
            var villaTypeId = AppConstants.VillaTypeId;
            var apartmentTypeId = AppConstants.ApartmentTypeId;
            var shopTypeId = AppConstants.ShopTypeId;
            var landTypeId = AppConstants.LandTypeId;

            builder.Entity<PropertyType>().HasData(
                new PropertyType { Id = villaTypeId, CategoryId = residentialCategoryId, PropertyTypeNameEn = "Villa", PropertyTypeNameAr = "فيلا", SortOrder = 1, IsDeleted = false },
                new PropertyType { Id = apartmentTypeId, CategoryId = residentialCategoryId, PropertyTypeNameEn = "Apartment", PropertyTypeNameAr = "شقة", SortOrder = 2, IsDeleted = false },
                new PropertyType { Id = shopTypeId, CategoryId = commercialCategoryId, PropertyTypeNameEn = "Shop", PropertyTypeNameAr = "معرض", SortOrder = 1, IsDeleted = false },
                new PropertyType { Id = landTypeId, CategoryId = commercialCategoryId, PropertyTypeNameEn = "Land", PropertyTypeNameAr = "أرض", SortOrder = 2, IsDeleted = false }
            );


            builder.Entity<Setting>().HasData(
                new Setting
                {
                    Id = AppConstants.SettingAdPricePerDay,
                    Key = "AdPricePerDay",
                    Value = "50", // سعر الإعلان لليوم الواحد
                    Description = "The cost of an advertisement per day in SAR",
                    DataType = "int",
                    CreatedAt = DateTime.UtcNow
                },
                new Setting
                {
                    Id = AppConstants.SettingSystemProfitPercentage,
                    Key = "SystemProfitPercentage",
                    Value = "5", // نسبة الربح للنظام
                    Description = "Percentage of profit taken by the system per transaction",
                    DataType = "decimal",
                    CreatedAt = DateTime.UtcNow
                },
                new Setting
                {
                    Id = AppConstants.SettingPropertyRequestPrice,
                    Key = "PropertyRequestPrice",
                    Value = "20",
                    Description = "Price charged by the system for each property request (in SAR).",
                    DataType = "int",
                    CreatedAt = DateTime.UtcNow
                },
                new Setting
                {
                    Id = AppConstants.SettingIsUnderMaintenance,
                    Key = "IsUnderMaintenance",
                    Value = "false", // الوضع الافتراضي أن النظام ليس في صيانة
                    Description = "Indicates whether the system is currently under maintenance.",
                    DataType = "bool",
                    CreatedAt = DateTime.UtcNow
                }
            );



            builder.Entity<PropertyStatus>().HasData(
                new PropertyStatus
                {
                    Id = AppConstants.UnderReviewStatusId,
                    StatusName = "Under Review"
                },
                new PropertyStatus
                {
                    Id = AppConstants.ApprovedStatusId,
                    StatusName = "Approved"
                },
                new PropertyStatus
                {
                    Id = AppConstants.RejectedStatusId,
                    StatusName = "Rejected"
                }
            );

            builder.Entity<PropertyAttribute>().HasData(
                new PropertyAttribute
                {
                    Id = AppConstants.AreaAttributeId,
                    PropertyAttributeNameAr = "المساحة",
                    PropertyAttributeNameEn = "Area",
                    PropertyAttributeType = 1,
                    PropertyAttributeUnitEn = "m",
                    PropertyAttributeUnitAr = "متر",
                    IsDeleted = false
                },
                new PropertyAttribute
                {
                    Id = AppConstants.RoomsAttributeId,
                    PropertyAttributeNameAr = "عدد الغرف",
                    PropertyAttributeNameEn = "Number of Rooms",
                    PropertyAttributeType = 1,
                    PropertyAttributeUnitEn = "Room(s)",
                    PropertyAttributeUnitAr = "غرفة (غرف)",
                    IsDeleted = false
                },
                new PropertyAttribute
                {
                    Id = AppConstants.BathroomsAttributeId,
                    PropertyAttributeNameAr = "عدد الحمامات",
                    PropertyAttributeNameEn = "Number of Bathrooms",
                    PropertyAttributeType = 1,
                    PropertyAttributeUnitEn = "Bathroom(s)",
                    PropertyAttributeUnitAr = "حمام (حمامات)",
                    IsDeleted = false
                },
                new PropertyAttribute
                {
                    Id = AppConstants.ElectricityAttributeId,
                    PropertyAttributeNameAr = "هل يتوفر كهرباء؟",
                    PropertyAttributeNameEn = "Has Electricity?",
                    PropertyAttributeType = 2,
                    PropertyAttributeUnitEn = "",
                    PropertyAttributeUnitAr = "",
                    IsDeleted = false
                }
            );


            // Residential - Villa
            builder.Entity<PropertyAttributeMapping>().HasData(
                new PropertyAttributeMapping
                {
                    Id = 1,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyAttributeId = AppConstants.AreaAttributeId,
                    SortOrder = 1,
                    IsRequired = true
                },
                new PropertyAttributeMapping
                {
                    Id = 2,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyAttributeId = AppConstants.RoomsAttributeId,
                    SortOrder = 2,
                    IsRequired = false
                },
                new PropertyAttributeMapping
                {
                    Id = 3,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyAttributeId = AppConstants.BathroomsAttributeId,
                    SortOrder = 3,
                    IsRequired = true
                },
                new PropertyAttributeMapping
                {
                    Id = 4,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyAttributeId = AppConstants.ElectricityAttributeId,
                    SortOrder = 4,
                    IsRequired = false
                }
            );

            // Residential - Apart
            builder.Entity<PropertyAttributeMapping>().HasData(
                new PropertyAttributeMapping
                {
                    Id = 5,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyAttributeId = AppConstants.AreaAttributeId,
                    SortOrder = 1,
                    IsRequired = true
                },
                new PropertyAttributeMapping
                {
                    Id = 6,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyAttributeId = AppConstants.RoomsAttributeId,
                    SortOrder = 2,
                    IsRequired = false
                },
                new PropertyAttributeMapping
                {
                    Id = 7,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyAttributeId = AppConstants.BathroomsAttributeId,
                    SortOrder = 3,
                    IsRequired = true
                },
                new PropertyAttributeMapping
                {
                    Id = 8,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyAttributeId = AppConstants.ElectricityAttributeId,
                    SortOrder = 4,
                    IsRequired = false
                }
            );


            builder.Entity<PropertyFeature>().HasData(
                new PropertyFeature
                {
                    Id = AppConstants.HasGardenFeatureId,
                    PropertyFeatureNameAr = "حديقة",
                    PropertyFeatureNameEn = "Garden",
                    PropertyFeatureType = 2, // Boolean
                    PropertyFeatureUnitEn = "",
                    PropertyFeatureUnitAr = "",
                    IsDeleted = false
                },
                new PropertyFeature
                {
                    Id = AppConstants.HasSwimmingPoolFeatureId,
                    PropertyFeatureNameAr = "مسبح",
                    PropertyFeatureNameEn = "Swimming Pool",
                    PropertyFeatureType = 2, // Boolean
                    PropertyFeatureUnitEn = "",
                    PropertyFeatureUnitAr = "",
                    IsDeleted = false
                },
                new PropertyFeature
                {
                    Id = AppConstants.HasGymFeatureId,
                    PropertyFeatureNameAr = "صالة رياضية",
                    PropertyFeatureNameEn = "Gym",
                    PropertyFeatureType = 2, // Boolean
                    PropertyFeatureUnitEn = "",
                    PropertyFeatureUnitAr = "",
                    IsDeleted = false
                },
                new PropertyFeature
                {
                    Id = AppConstants.HasParkingFeatureId,
                    PropertyFeatureNameAr = "موقف سيارات",
                    PropertyFeatureNameEn = "Parking",
                    PropertyFeatureType = 2, // Boolean
                    PropertyFeatureUnitEn = "",
                    PropertyFeatureUnitAr = "",
                    IsDeleted = false
                }
            );

            // Residential - Villa
            builder.Entity<PropertyFeatureMapping>().HasData(
                new PropertyFeatureMapping
                {
                    Id = 1,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyFeatureId = AppConstants.HasGardenFeatureId,
                    SortOrder = 1,
                    IsRequired = true
                },
                new PropertyFeatureMapping
                {
                    Id = 2,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyFeatureId = AppConstants.HasSwimmingPoolFeatureId,
                    SortOrder = 2,
                    IsRequired = false
                },
                new PropertyFeatureMapping
                {
                    Id = 3,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyFeatureId = AppConstants.HasGymFeatureId,
                    SortOrder = 3,
                    IsRequired = false
                },
                new PropertyFeatureMapping
                {
                    Id = 4,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = villaTypeId,
                    PropertyFeatureId = AppConstants.HasParkingFeatureId,
                    SortOrder = 4,
                    IsRequired = false
                }
            );

            // Residential - Apartment
            builder.Entity<PropertyFeatureMapping>().HasData(
                new PropertyFeatureMapping
                {
                    Id = 5,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyFeatureId = AppConstants.HasGardenFeatureId,
                    SortOrder = 1,
                    IsRequired = false
                },
                new PropertyFeatureMapping
                {
                    Id = 6,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyFeatureId = AppConstants.HasSwimmingPoolFeatureId,
                    SortOrder = 2,
                    IsRequired = false
                },
                new PropertyFeatureMapping
                {
                    Id = 7,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyFeatureId = AppConstants.HasGymFeatureId,
                    SortOrder = 3,
                    IsRequired = false
                },
                new PropertyFeatureMapping
                {
                    Id = 8,
                    PropertyCategoryId = residentialCategoryId,
                    PropertyTypeId = apartmentTypeId,
                    PropertyFeatureId = AppConstants.HasParkingFeatureId,
                    SortOrder = 4,
                    IsRequired = false
                }
            );



            // إضافة بيانات FAL_License ✅
            builder.Entity<FAL_License>().HasData(
                new FAL_License
                {
                    LicenseId = AppConstants.FalLicenseBrokerageMarketingId,
                    LicenseNameEn = "FAL License for Brokerage and Marketing",
                    LicenseNameAr = "رخصة فال للوساطة والتسويق",
                    SortOrder = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FAL_License
                {
                    LicenseId = AppConstants.FalLicenseFacilitiesManagementId,
                    LicenseNameEn = "FAL License for Facilities Management",
                    LicenseNameAr = "رخصة فال لإدارة المرافق",
                    SortOrder = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FAL_License
                {
                    LicenseId = AppConstants.FalLicensePropertyManagementId,
                    LicenseNameEn = "FAL License for Property Management",
                    LicenseNameAr = "رخصة فال لإدارة الأملاك",
                    SortOrder = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FAL_License
                {
                    LicenseId = AppConstants.FalLicenseAuctionsId,
                    LicenseNameEn = "FAL License for Real Estate Auctions",
                    LicenseNameAr = "رخصة فال للمزادات العقارية",
                    SortOrder = 4,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FAL_License
                {
                    LicenseId = AppConstants.FalLicenseConsultingId,
                    LicenseNameEn = "FAL License for Real Estate Consulting",
                    LicenseNameAr = "رخصة فال للاستشارات العقارية",
                    SortOrder = 5,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new FAL_License
                {
                    LicenseId = AppConstants.FalLicenseAnalyticsId,
                    LicenseNameEn = "FAL License for Real Estate Analytics",
                    LicenseNameAr = "رخصة فال للتحليلات العقارية",
                    SortOrder = 6,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );

            //  توليد Id ثابت لضمان التكرار في migration
            var testUserId = "user-property-seeker-test-account";

            //  توليد معرف فريد لصيغة Aqarat ID
            var testAqaratId = "AQ00000001";

            builder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = testUserId,
                    UserName = "0532328393",
                    NormalizedUserName = "0532328393",
                    PhoneNumber = "0532328393",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypePropertySeeker,
                    FirstName = "Raed",
                    LastName = "Albarakati",
                    IsVerifiedByAbsher = true,
                    AqaratUniqueId = testAqaratId,
                    IsCommercialRegistrationVerified = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    Email = null,
                    NormalizedEmail = null,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                }
            );


            var brokerUserId = "user-broker-commercial-test-account";
            var brokerAqaratId = "AQ90000001"; // يبدأ بـ 1
            var latitudeOlaya = (double)24.7136m;
            var longitudeOlaya = (double)46.6753m;

            builder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = brokerUserId,
                    UserName = "055547981",
                    NormalizedUserName = "055547981",
                    PhoneNumber = "055547981",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    FirstName = "بيتك",
                    LastName = "للعقارات",
                    IsVerifiedByAbsher = true,
                    BusinessName = "بيتك للعقارات",
                    BusinessLogo = "image1.png",
                    ContactPhoneNumber = "055547981",
                    WhatsAppNumber = "055547981",
                    CityId = AppConstants.CityRiyadhId,
                    DistrictId = AppConstants.DistrictOlayaId,
                    Latitude = latitudeOlaya,
                    Longitude = longitudeOlaya,
                    AqaratUniqueId = brokerAqaratId,
                    CommercialRegistrationNumber = "7458521155",
                    CommercialRegistrationPhoto = "pdffortest.pdf",
                    IsCommercialRegistrationVerified = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                },
                new ApplicationUser
                {
                    Id = "user-broker-commercial-test-account-2",
                    UserName = "0555479812",
                    NormalizedUserName = "0555479812",
                    PhoneNumber = "0555479812",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    FirstName = "عاليه",
                    LastName = "للعقارات",
                    IsVerifiedByAbsher = true,
                    BusinessName = "عاليه للعقارات",
                    BusinessLogo = "image2.png",
                    ContactPhoneNumber = "0555479812",
                    WhatsAppNumber = "0555479812",
                    CityId = AppConstants.CityJeddahId,
                    DistrictId = AppConstants.DistrictSalamaId,
                    Latitude = (double)21.5m,
                    Longitude = (double)39.2m,
                    AqaratUniqueId = "AQ90000002",
                    CommercialRegistrationNumber = "7458521157",
                    CommercialRegistrationPhoto = "pdffortest2.pdf",
                    IsCommercialRegistrationVerified = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                },
                new ApplicationUser
                {
                    Id = "user-broker-commercial-test-account-3",
                    UserName = "0555479813",
                    NormalizedUserName = "0555479813",
                    PhoneNumber = "0555479813",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    FirstName = "اجياد",
                    LastName = "العقاري",
                    IsVerifiedByAbsher = true,
                    BusinessName = "أجياد العقاري",
                    BusinessLogo = "image3.png",
                    ContactPhoneNumber = "0555479813",
                    WhatsAppNumber = "0555479813",
                    CityId = AppConstants.CityDammamId,
                    DistrictId = AppConstants.DistrictDanahId,
                    Latitude = (double)21.51m,
                    Longitude = (double)39.21m,
                    AqaratUniqueId = "AQ90000003",
                    CommercialRegistrationNumber = "7458521158",
                    CommercialRegistrationPhoto = "pdffortest3.pdf",
                    IsCommercialRegistrationVerified = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                },
                new ApplicationUser
                {
                    Id = "user-broker-commercial-test-account-4",
                    UserName = "0555479814",
                    NormalizedUserName = "0555479814",
                    PhoneNumber = "0555479814",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    FirstName = "النبلاء",
                    LastName = "العقارية",
                    IsVerifiedByAbsher = true,
                    BusinessName = "النبلاء العقارية",
                    BusinessLogo = "image4.png",
                    ContactPhoneNumber = "0555479814",
                    WhatsAppNumber = "0555479814",
                    CityId = AppConstants.CityJeddahId,
                    DistrictId = AppConstants.DistrictSalamaId,
                    Latitude = (double)21.52m,
                    Longitude = (double)39.22m,
                    AqaratUniqueId = "AQ90000004",
                    CommercialRegistrationNumber = "7458521159",
                    CommercialRegistrationPhoto = "pdffortest4.pdf",
                    IsCommercialRegistrationVerified = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                },
                new ApplicationUser
                {
                    Id = "user-broker-commercial-test-account-5",
                    UserName = "0555479815",
                    NormalizedUserName = "0555479815",
                    PhoneNumber = "0555479815",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    FirstName = "كازا",
                    LastName = "العقارية",
                    IsVerifiedByAbsher = true,
                    BusinessName = "كازا العقارية",
                    BusinessLogo = "image5.jpg",
                    ContactPhoneNumber = "0555479815",
                    WhatsAppNumber = "0555479815",
                    CityId = AppConstants.CityDammamId,
                    DistrictId = AppConstants.DistrictDanahId,
                    Latitude = (double)21.53m,
                    Longitude = (double)39.23m,
                    AqaratUniqueId = "AQ90000005",
                    CommercialRegistrationNumber = "7458521160",
                    CommercialRegistrationPhoto = "pdffortest5.pdf",
                    IsCommercialRegistrationVerified = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                },
                new ApplicationUser
                {
                    Id = "user-broker-commercial-test-account-6",
                    UserName = "0555479816",
                    NormalizedUserName = "0555479816",
                    PhoneNumber = "0555479816",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerCommercial,
                    FirstName = "الشركة",
                    LastName = "العقارية",
                    IsVerifiedByAbsher = true,
                    BusinessName = "الشركة العقارية",
                    BusinessLogo = "image6.png",
                    ContactPhoneNumber = "0555479816",
                    WhatsAppNumber = "0555479816",
                    CityId = AppConstants.CityDammamId,
                    DistrictId = AppConstants.DistrictDanahId,
                    Latitude = (double)21.20m,
                    Longitude = (double)39.10m,
                    AqaratUniqueId = "AQ90000006",
                    CommercialRegistrationNumber = "7458521161",
                    CommercialRegistrationPhoto = "pdffortest6.pdf",
                    IsCommercialRegistrationVerified = true,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                },
                new ApplicationUser
                {
                    Id = "user-broker-individual-test-account-7",
                    UserName = "0555479817",
                    NormalizedUserName = "0555479817",
                    PhoneNumber = "0555479817",
                    PhoneNumberConfirmed = true,
                    IsPhoneVerified = true,
                    UserTypeId = AppConstants.UserTypeBrokerIndividual,
                    FirstName = "Broker5",
                    LastName = "Agent5",
                    IsVerifiedByAbsher = true,
                    BusinessName = "Real Estate Group 5",
                    BusinessLogo = "logophoto.png",
                    ContactPhoneNumber = "0555479817",
                    WhatsAppNumber = "0555479817",
                    CityId = AppConstants.CityDammamId,
                    DistrictId = AppConstants.DistrictDanahId,
                    Latitude = (double)21.05m,
                    Longitude = (double)39.41m,
                    AqaratUniqueId = "AQ90000007",
                    CommercialRegistrationNumber = "7458521162",
                    CommercialRegistrationPhoto = "pdffortest7.pdf",
                    IsCommercialRegistrationVerified = false,
                    IsFeatured = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = false,
                    ReferrerAqaratUniqueId = "AQ90000006",
                    SecurityStamp = Guid.NewGuid().ToString("D"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("D")
                }

            );


            builder.Entity<User_FAL_Certificate>().HasData(
                new User_FAL_Certificate
                {
                    Id = 1,
                    UserId = brokerUserId,
                    LicenseId = AppConstants.FalLicenseBrokerageMarketingId,
                    CertificateNumber = "742259596",
                    CertificatePhoto = null,
                    IsVerified = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User_FAL_Certificate
                {
                    Id = 2,
                    UserId = "user-broker-commercial-test-account-2",
                    LicenseId = AppConstants.FalLicenseBrokerageMarketingId,
                    CertificateNumber = "742259598",
                    CertificatePhoto = null,
                    IsVerified = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User_FAL_Certificate
                {
                    Id = 3,
                    UserId = "user-broker-commercial-test-account-3",
                    LicenseId = AppConstants.FalLicenseBrokerageMarketingId,
                    CertificateNumber = "742259599",
                    CertificatePhoto = null,
                    IsVerified = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User_FAL_Certificate
                {
                    Id = 4,
                    UserId = "user-broker-commercial-test-account-4",
                    LicenseId = AppConstants.FalLicenseBrokerageMarketingId,
                    CertificateNumber = "7422595910",
                    CertificatePhoto = null,
                    IsVerified = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new User_FAL_Certificate
                {
                    Id = 5,
                    UserId = "user-broker-commercial-test-account-5",
                    LicenseId = AppConstants.FalLicenseBrokerageMarketingId,
                    CertificateNumber = "7422595911",
                    CertificatePhoto = null,
                    IsVerified = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            );


            // 👇 العقارات
            builder.Entity<Property>().HasData(
                new Property
                {
                    Id = 1,
                    UserId = testUserId,
                    Purpose = 1, // Rent
                    RentType = 1,
                    RentMonthlyPrice = 3000,
                    CityId = AppConstants.CityMeccaId,
                    DistrictId = AppConstants.DistrictAziziyahId,
                    CategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.ApartmentTypeId,
                    NorthBoundaryType = 1,
                    NorthBoundaryValue = "10",
                    SouthBoundaryType = 1,
                    SouthBoundaryValue = "15",
                    EastBoundaryType = 1,
                    EastBoundaryValue = "8",
                    WestBoundaryType = 1,
                    WestBoundaryValue = "5",
                    FALLicenseNumber = "7451237890",
                    AdditionalDetails = "Nice apartment near Haram.",
                    GoogleDistrict = "Al-Aziziyah, Mecca",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Latitude = (double)21.3950m,
                    Longitude = (double)39.8584m,
                    IsFeatured = true,
                    IsActive = true,
                    PropertyStatusId = AppConstants.ApprovedStatusId,
                    ReviewStatus = Domain.Enums.ModerationStatus.Approved,
                    IsDraft = false,
                    BusinessOwnerId = brokerUserId
                },
                new Property
                {
                    Id = 2,
                    UserId = testUserId,
                    Purpose = 2, // Sale
                    SaleType = 1,
                    SalePrice = 850000,
                    PurchasePaymentType = 1,
                    CityId = AppConstants.CityRiyadhId,
                    DistrictId = AppConstants.DistrictOlayaId,
                    CategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.VillaTypeId,
                    NorthBoundaryType = 1,
                    NorthBoundaryValue = "10",
                    SouthBoundaryType = 1,
                    SouthBoundaryValue = "15",
                    EastBoundaryType = 1,
                    EastBoundaryValue = "8",
                    WestBoundaryType = 1,
                    WestBoundaryValue = "5",
                    FALLicenseNumber = "7454561230",
                    AdditionalDetails = "Luxurious villa in prime location.",
                    GoogleDistrict = "Al-Olaya, Riyadh",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Latitude = (double)24.7136m,
                    Longitude = (double)46.6753m,
                    IsFeatured = true,
                    IsActive = true,
                    PropertyStatusId = AppConstants.ApprovedStatusId,
                    ReviewStatus = Domain.Enums.ModerationStatus.Approved,
                    IsDraft = false,
                    BusinessOwnerId = brokerUserId
                },
                new Property
                {
                    Id = 3,
                    UserId = testUserId,
                    Purpose = 2, // Sale
                    SaleType = 1,
                    SalePrice = 950000,
                    PurchasePaymentType = 2,
                    CityId = AppConstants.CityJeddahId,
                    DistrictId = AppConstants.DistrictRawdahId,
                    CategoryId = AppConstants.CommercialCategoryId,
                    PropertyTypeId = AppConstants.ShopTypeId,
                    NorthBoundaryType = 1,
                    NorthBoundaryValue = "10",
                    SouthBoundaryType = 2,
                    SouthBoundaryValue = "1545",
                    EastBoundaryType = 2,
                    EastBoundaryValue = "8555",
                    WestBoundaryType = 1,
                    WestBoundaryValue = "5",
                    FALLicenseNumber = "7458745123",
                    AdditionalDetails = "Great location for business.",
                    GoogleDistrict = "Al-Rawdah, Jeddah",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Latitude = (double)21.5433m,
                    Longitude = (double)39.1728m,
                    IsFeatured = false,
                    IsActive = true,
                    PropertyStatusId = AppConstants.ApprovedStatusId,
                    ReviewStatus = Domain.Enums.ModerationStatus.Approved,
                    IsDraft = false,
                    BusinessOwnerId = brokerUserId
                },
                new Property
                {
                    Id = 4,
                    UserId = testUserId,
                    Purpose = 1, // Rent
                    RentType = 2,
                    RentYearlyPrice = 45000,
                    CityId = AppConstants.CityJeddahId,
                    DistrictId = AppConstants.DistrictRawdahId,
                    CategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.ApartmentTypeId,
                    NorthBoundaryType = 1,
                    NorthBoundaryValue = "10",
                    SouthBoundaryType = 1,
                    SouthBoundaryValue = "15",
                    EastBoundaryType = 1,
                    EastBoundaryValue = "8",
                    WestBoundaryType = 1,
                    WestBoundaryValue = "5",
                    FALLicenseNumber = "7451237890",
                    AdditionalDetails = "Nice apartment near Haram.",
                    GoogleDistrict = "Al-Rawdah, Jeddah",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Latitude = (double)21.5422m,
                    Longitude = (double)39.1702m,
                    IsFeatured = false,
                    IsActive = false,
                    PropertyStatusId = AppConstants.UnderReviewStatusId,
                    ReviewStatus = Domain.Enums.ModerationStatus.Pending,
                    IsDraft = false,
                    BusinessOwnerId = brokerUserId
                }
            );


            builder.Entity<PropertyMedia>().HasData(

                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest1.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = true,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest2.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest3.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest4.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest5.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest6.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest7.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 1,
                    FileType = 1,
                    FileName = "propertyimgtest8.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },



                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest1.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = true,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest2.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest3.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest4.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest5.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest6.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest7.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 2,
                    FileType = 1,
                    FileName = "propertyimgtest8.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },


                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest1.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = true,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest2.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest3.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest4.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest5.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest6.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest7.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 3,
                    FileType = 1,
                    FileName = "propertyimgtest8.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },


                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest1.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = true,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest2.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest3.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest4.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest5.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest6.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest7.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                },
                new PropertyMedia
                {
                    Id = Guid.NewGuid(),
                    PropertyId = 4,
                    FileType = 1,
                    FileName = "propertyimgtest8.jpg",
                    UploadedAt = DateTime.UtcNow,
                    IsMain = false,
                    SortOrder = 1
                }

            );

            builder.Entity<PropertyAttributeValue>().HasData(
                // عقار مكة (شقة)
                new PropertyAttributeValue { Id = 1, PropertyId = 1, PropertyAttributeId = AppConstants.AreaAttributeId, Value = "200", IsDeleted = false },
                new PropertyAttributeValue { Id = 2, PropertyId = 1, PropertyAttributeId = AppConstants.RoomsAttributeId, Value = "3", IsDeleted = false },
                new PropertyAttributeValue { Id = 3, PropertyId = 1, PropertyAttributeId = AppConstants.BathroomsAttributeId, Value = "2", IsDeleted = false },
                new PropertyAttributeValue { Id = 4, PropertyId = 1, PropertyAttributeId = AppConstants.ElectricityAttributeId, Value = "True", IsDeleted = false },

                // عقار الرياض (فيلا)
                new PropertyAttributeValue { Id = 5, PropertyId = 2, PropertyAttributeId = AppConstants.AreaAttributeId, Value = "350", IsDeleted = false },
                new PropertyAttributeValue { Id = 6, PropertyId = 2, PropertyAttributeId = AppConstants.RoomsAttributeId, Value = "10", IsDeleted = false },
                new PropertyAttributeValue { Id = 7, PropertyId = 2, PropertyAttributeId = AppConstants.BathroomsAttributeId, Value = "12", IsDeleted = false },
                new PropertyAttributeValue { Id = 8, PropertyId = 2, PropertyAttributeId = AppConstants.ElectricityAttributeId, Value = "True", IsDeleted = false },

                // عقار جدة (معرض)
                new PropertyAttributeValue { Id = 9, PropertyId = 3, PropertyAttributeId = AppConstants.AreaAttributeId, Value = "450", IsDeleted = false },
                new PropertyAttributeValue { Id = 10, PropertyId = 3, PropertyAttributeId = AppConstants.RoomsAttributeId, Value = "5", IsDeleted = false },
                new PropertyAttributeValue { Id = 11, PropertyId = 3, PropertyAttributeId = AppConstants.BathroomsAttributeId, Value = "4", IsDeleted = false },
                new PropertyAttributeValue { Id = 12, PropertyId = 3, PropertyAttributeId = AppConstants.ElectricityAttributeId, Value = "True", IsDeleted = false },

                new PropertyAttributeValue { Id = 13, PropertyId = 4, PropertyAttributeId = AppConstants.AreaAttributeId, Value = "150", IsDeleted = false },
                new PropertyAttributeValue { Id = 14, PropertyId = 4, PropertyAttributeId = AppConstants.RoomsAttributeId, Value = "6", IsDeleted = false },
                new PropertyAttributeValue { Id = 15, PropertyId = 4, PropertyAttributeId = AppConstants.BathroomsAttributeId, Value = "7", IsDeleted = false },
                new PropertyAttributeValue { Id = 16, PropertyId = 4, PropertyAttributeId = AppConstants.ElectricityAttributeId, Value = "True", IsDeleted = false }
            );

            builder.Entity<PropertyFeatureValue>().HasData(
                // عقار مكة (شقة - بدون مسبح)
                new PropertyFeatureValue { Id = 1, PropertyId = 1, PropertyFeatureId = AppConstants.HasGardenFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 2, PropertyId = 1, PropertyFeatureId = AppConstants.HasGymFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 3, PropertyId = 1, PropertyFeatureId = AppConstants.HasParkingFeatureId, Value = "True", IsDeleted = false },

                // عقار الرياض (فيلا - كل الميزات)
                new PropertyFeatureValue { Id = 4, PropertyId = 2, PropertyFeatureId = AppConstants.HasGardenFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 5, PropertyId = 2, PropertyFeatureId = AppConstants.HasSwimmingPoolFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 6, PropertyId = 2, PropertyFeatureId = AppConstants.HasGymFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 7, PropertyId = 2, PropertyFeatureId = AppConstants.HasParkingFeatureId, Value = "True", IsDeleted = false },

                new PropertyFeatureValue { Id = 8, PropertyId = 3, PropertyFeatureId = AppConstants.HasGardenFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 9, PropertyId = 3, PropertyFeatureId = AppConstants.HasSwimmingPoolFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 10, PropertyId = 3, PropertyFeatureId = AppConstants.HasGymFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 11, PropertyId = 3, PropertyFeatureId = AppConstants.HasParkingFeatureId, Value = "True", IsDeleted = false },

                new PropertyFeatureValue { Id = 12, PropertyId = 4, PropertyFeatureId = AppConstants.HasGardenFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 13, PropertyId = 4, PropertyFeatureId = AppConstants.HasSwimmingPoolFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 14, PropertyId = 4, PropertyFeatureId = AppConstants.HasGymFeatureId, Value = "True", IsDeleted = false },
                new PropertyFeatureValue { Id = 15, PropertyId = 4, PropertyFeatureId = AppConstants.HasParkingFeatureId, Value = "True", IsDeleted = false }

            );


            builder.Entity<Advertisement>().HasData(
                // 🔼 الإعلانات العلوية
                new Advertisement
                {
                    Id = 1,
                    UserId = "user-property-seeker-test-account",
                    Position = 1, // Top
                    ImageFileName = "TopAd1.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 2,
                    UserId = "user-property-seeker-test-account",
                    Position = 1, // Top
                    ImageFileName = "TopAd2.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 3,
                    UserId = "user-property-seeker-test-account",
                    Position = 1, // Top
                    ImageFileName = "TopAd3.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 4,
                    UserId = "user-property-seeker-test-account",
                    Position = 1, // Top
                    ImageFileName = "TopAd4.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 5,
                    UserId = "user-property-seeker-test-account",
                    Position = 1, // Top
                    ImageFileName = "TopAd5.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 6,
                    UserId = "user-property-seeker-test-account",
                    Position = 1, // Top
                    ImageFileName = "TopAd6.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },

                // 🔽 الإعلانات السفلية
                new Advertisement
                {
                    Id = 7,
                    UserId = "user-property-seeker-test-account",
                    Position = 2, // Bottom
                    ImageFileName = "BottomAd1.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 8,
                    UserId = "user-property-seeker-test-account",
                    Position = 2, // Bottom
                    ImageFileName = "BottomAd2.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 9,
                    UserId = "user-property-seeker-test-account",
                    Position = 2, // Bottom
                    ImageFileName = "BottomAd3.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 10,
                    UserId = "user-property-seeker-test-account",
                    Position = 2, // Bottom
                    ImageFileName = "BottomAd4.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 11,
                    UserId = "user-property-seeker-test-account",
                    Position = 2, // Bottom
                    ImageFileName = "BottomAd5.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = true,
                    IsDeleted = false
                },
                new Advertisement
                {
                    Id = 12,
                    UserId = "user-property-seeker-test-account",
                    Position = 2, // Bottom
                    ImageFileName = "BottomAd6.jpg",
                    ClickUrl = "https://aqarat.vip",
                    DurationInDays = 120,
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    IsVerified = false,
                    IsDeleted = false
                }

            );




            builder.Entity<PropertyRequest>().HasData(
                new PropertyRequest
                {
                    Id = 1,
                    UserId = "user-property-seeker-test-account",
                    Purpose = 2,
                    MinMonthlyRent = null,
                    MaxMonthlyRent = null,
                    MinPurchasePrice = 510000,
                    MaxPurchasePrice = 715000,
                    PurchasePaymentType = 0,
                    RequiredArea = 110,
                    PropertyCategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.VillaTypeId,
                    CityId = AppConstants.CityJeddahId,
                    IsFeatured = true,
                    AdditionalDetails = "Test request 1",
                    Status = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsClosed = false,
                    IsDeleted = false
                },
                new PropertyRequest
                {
                    Id = 2,
                    UserId = "user-property-seeker-test-account",
                    Purpose = 1,
                    MinMonthlyRent = 2700,
                    MaxMonthlyRent = 3700,
                    MinPurchasePrice = null,
                    MaxPurchasePrice = null,
                    PurchasePaymentType = 3,
                    RequiredArea = 120,
                    PropertyCategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.ApartmentTypeId,
                    CityId = AppConstants.CityJeddahId,
                    IsFeatured = true,
                    AdditionalDetails = "Test request 2",
                    Status = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsClosed = false,
                    IsDeleted = false
                },
                new PropertyRequest
                {
                    Id = 3,
                    UserId = "user-property-seeker-test-account",
                    Purpose = 2,
                    MinMonthlyRent = null,
                    MaxMonthlyRent = null,
                    MinPurchasePrice = 530000,
                    MaxPurchasePrice = 745000,
                    PurchasePaymentType = 1,
                    RequiredArea = 130,
                    PropertyCategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.VillaTypeId,
                    CityId = AppConstants.CityRiyadhId,
                    IsFeatured = true,
                    AdditionalDetails = "Test request 3",
                    Status = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsClosed = false,
                    IsDeleted = false
                },
                new PropertyRequest
                {
                    Id = 4,
                    UserId = "user-property-seeker-test-account",
                    Purpose = 1,
                    MinMonthlyRent = 2900,
                    MaxMonthlyRent = 3900,
                    MinPurchasePrice = null,
                    MaxPurchasePrice = null,
                    PurchasePaymentType = 0,
                    RequiredArea = 140,
                    PropertyCategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.ApartmentTypeId,
                    CityId = AppConstants.CityRiyadhId,
                    IsFeatured = true,
                    AdditionalDetails = "Test request 4",
                    Status = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsClosed = false,
                    IsDeleted = false
                },
                new PropertyRequest
                {
                    Id = 5,
                    UserId = "user-property-seeker-test-account",
                    Purpose = 2,
                    MinMonthlyRent = null,
                    MaxMonthlyRent = null,
                    MinPurchasePrice = 550000,
                    MaxPurchasePrice = 775000,
                    PurchasePaymentType = 3,
                    RequiredArea = 150,
                    PropertyCategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.VillaTypeId,
                    CityId = AppConstants.CityMeccaId,
                    IsFeatured = true,
                    AdditionalDetails = "Test request 5",
                    Status = 2,
                    CreatedAt = DateTime.UtcNow,
                    IsClosed = false,
                    IsDeleted = false
                },
                new PropertyRequest
                {
                    Id = 6,
                    UserId = "user-property-seeker-test-account",
                    Purpose = 1,
                    MinMonthlyRent = 3100,
                    MaxMonthlyRent = 4100,
                    MinPurchasePrice = null,
                    MaxPurchasePrice = null,
                    PurchasePaymentType = 0,
                    RequiredArea = 160,
                    PropertyCategoryId = AppConstants.ResidentialCategoryId,
                    PropertyTypeId = AppConstants.ApartmentTypeId,
                    CityId = AppConstants.CityMeccaId,
                    IsFeatured = true,
                    AdditionalDetails = "Test request 6",
                    Status = 1,
                    CreatedAt = DateTime.UtcNow,
                    IsClosed = false,
                    IsDeleted = false
                }
            );


            builder.Entity<PropertyRequestDistrict>().HasData(
                new PropertyRequestDistrict { Id = 1, RequestId = 1, DistrictId = AppConstants.DistrictRawdahId },
                new PropertyRequestDistrict { Id = 2, RequestId = 2, DistrictId = AppConstants.DistrictRawdahId },
                new PropertyRequestDistrict { Id = 3, RequestId = 3, DistrictId = AppConstants.DistrictOlayaId },
                new PropertyRequestDistrict { Id = 4, RequestId = 4, DistrictId = AppConstants.DistrictOlayaId },
                new PropertyRequestDistrict { Id = 5, RequestId = 5, DistrictId = AppConstants.DistrictAziziyahId },
                new PropertyRequestDistrict { Id = 6, RequestId = 6, DistrictId = AppConstants.DistrictAziziyahId }
            );

            builder.Entity<DistrictRatingCriterion>().HasData(
                new DistrictRatingCriterion
                {
                    Id = new Guid("b07b4a3c-b805-4027-b62c-b67892389742"),
                    NameAr = "القرب من الخدمات الأساسية",
                    NameEn = "Proximity to Basic Services",
                    SortOrder = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new DistrictRatingCriterion
                {
                    Id = new Guid("f5368bf7-04f6-45b5-9b2d-1053f86438ba"),
                    NameAr = "توفر البنية التحتية",
                    NameEn = "Infrastructure Availability",
                    SortOrder = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new DistrictRatingCriterion
                {
                    Id = new Guid("5573d398-3034-4afc-85af-5ce197cb3ad5"),
                    NameAr = "الهدوء",
                    NameEn = "Quietness",
                    SortOrder = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new DistrictRatingCriterion
                {
                    Id = new Guid("153bd5b1-91fa-4eb4-9952-311cf323aa8e"),
                    NameAr = "النظافة",
                    NameEn = "Cleanliness",
                    SortOrder = 4,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new DistrictRatingCriterion
                {
                    Id = new Guid("9f822260-3e31-4567-baa7-b1c3b2a23077"),
                    NameAr = "توافر مواقف السيارات",
                    NameEn = "Availability of Parking",
                    SortOrder = 5,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new DistrictRatingCriterion
                {
                    Id = new Guid("9eb78a1f-401c-439b-802e-e868c51dddf0"),
                    NameAr = "مدى ملاءمة أسعار الإيجار",
                    NameEn = "Affordability of Rent",
                    SortOrder = 6,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed MVP criteria as per the SQL script
            builder.Entity<DistrictRatingCriterionMVP>().HasData(
                new DistrictRatingCriterionMVP { NameAr = "نظافة الحي واهتمام البلدية", NameEn = "Neighborhood Cleanliness and Municipality Care", SortOrder = 7, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863754"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "هدوء الحي ومستوى الضوضاء", NameEn = "Neighborhood Quietness and Noise Level", SortOrder = 17, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863782"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "روح الجوار والتعاون بين السكان", NameEn = "Community Spirit and Resident Cooperation", SortOrder = 18, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863785"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "اهتمام بالبيئة (تشجير، إدارة النفايات)", NameEn = "Environmental Attention (Afforestation, Waste Management)", SortOrder = 8, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863756"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "المستوى الاقتصادي العام", NameEn = "General Economic Level", SortOrder = 19, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863788"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "الخدمات التجارية (بقالات، أسواق)", NameEn = "Commercial Services (Grocery Stores, Markets)", SortOrder = 9, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863759"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "الأسعار وقيمة الإيجار/الشراء مقارنة بالخدمات", NameEn = "Price and Rent/Purchase Value Compared to Services", SortOrder = 20, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863796"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "المطاعم والمقاهي والأنشطة الترفيهية", NameEn = "Restaurants, Cafes, and Recreational Activities", SortOrder = 10, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863762"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "وسائل النقل العامة", NameEn = "Public Transportation", SortOrder = 11, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863765"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "الخدمات الصحية (مراكز الرعاية)", NameEn = "Healthcare Services (Care Centers)", SortOrder = 12, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863769"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "كفاءة الصرف الصحي وتصريف السيول", NameEn = "Efficiency of Sanitation and Flood Drainage", SortOrder = 3, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863740"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "استمرارية الكهرباء والمياه", NameEn = "Continuity of Electricity and Water Supply", SortOrder = 2, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863737"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "الخدمات التعليمية (مدارس قريبة)", NameEn = "Educational Services (Nearby Schools)", SortOrder = 13, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863772"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "الخدمات الدينية (مساجد قابلة للوصول)", NameEn = "Religious Services (Accessible Mosques)", SortOrder = 14, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863774"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "جودة شبكة الاتصالات والإنترنت", NameEn = "Quality of Telecommunications and Internet", SortOrder = 4, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863745"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "توفر النوادي والصالات الرياضية", NameEn = "Availability of Clubs and Gyms", SortOrder = 15, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863776"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "توافر مواقف السيارات العامة", NameEn = "Availability of Public Parking", SortOrder = 5, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863748"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "توفر المساحات الخضراء", NameEn = "Availability of Green Spaces", SortOrder = 6, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863751"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "الأمان (إنارة، وجود دوريات أمنية)", NameEn = "Security (Lighting, Security Patrols)", SortOrder = 16, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863779"), UpdatedAt = null },
                new DistrictRatingCriterionMVP { NameAr = "جودة الطرق والمداخل والأرصفة", NameEn = "Quality of Roads, Entrances, and Sidewalks", SortOrder = 1, IsActive = true, CreatedAt = DateTime.Parse("2025-05-13T21:01:16.5863732"), UpdatedAt = null }
            );



        }
    }
}