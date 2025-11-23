using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Aqarat.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactPhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MessageType = table.Column<byte>(type: "tinyint", nullable: false),
                    MessageBody = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DistrictRatingCriteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictRatingCriteria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DistrictRatingCriteriaMVP",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictRatingCriteriaMVP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FAL_Licenses",
                columns: table => new
                {
                    LicenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LicenseNameEn = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LicenseNameAr = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FAL_Licenses", x => x.LicenseId);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentGatewayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyCategoryNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyCategoryNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyFeatures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyFeatureNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyFeatureNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyFeatureType = table.Column<byte>(type: "tinyint", nullable: false),
                    PropertyFeatureUnitEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyFeatureUnitAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyFeatureOptionsEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyFeatureOptionsAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyFeatureDescriptionsEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyFeatureDescriptionsAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PropertyStatuses",
                columns: table => new
                {
                    Id = table.Column<byte>(type: "tinyint", nullable: false),
                    StatusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReviewLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResourceType = table.Column<int>(type: "int", nullable: false),
                    ResourceId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Decision = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ReviewerUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SavedCards",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TokenId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Funding = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastFour = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirationMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirationYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CardholderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedCards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StaticContents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContentAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaticContents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTypes",
                columns: table => new
                {
                    UserTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.UserTypeId);
                });

            migrationBuilder.CreateTable(
                name: "WebhookLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemoteEventId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebhookId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RawPayload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResponseMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponseCode = table.Column<int>(type: "int", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProcessingTimeMs = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebhookLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebhookRegistrations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecretToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Events = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Provider = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemoteWebhookId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebhookRegistrations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyTypeNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyTypeNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyTypes_PropertyCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "PropertyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsPhoneVerified = table.Column<bool>(type: "bit", nullable: false),
                    UserTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    nationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    transId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    random = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVerifiedByAbsher = table.Column<bool>(type: "bit", nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessLogo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WhatsAppNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,6)", nullable: true),
                    Location = table.Column<Point>(type: "geography", nullable: true),
                    CommercialRegistrationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CommercialRegistrationPhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsCommercialRegistrationVerified = table.Column<bool>(type: "bit", nullable: false),
                    AqaratUniqueId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReferrerAqaratUniqueId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OtpCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtpExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    LastReviewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastReviewedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    BlockReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlockedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_UserTypes_UserTypeId",
                        column: x => x.UserTypeId,
                        principalTable: "UserTypes",
                        principalColumn: "UserTypeId");
                });

            migrationBuilder.CreateTable(
                name: "PropertyAttributes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyAttributeNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyAttributeNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyAttributeType = table.Column<byte>(type: "tinyint", nullable: false),
                    PropertyAttributeUnitEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyAttributeUnitAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PropertyAttributeOptionsEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyAttributeOptionsAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyAttributeDescriptionsEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyAttributeDescriptionsAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAttributes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAttributes_PropertyTypes_PropertyTypeId",
                        column: x => x.PropertyTypeId,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PropertyFeatureMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyFeatureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PropertyFeatureId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeatureMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyFeatureMappings_PropertyCategories_PropertyCategoryId",
                        column: x => x.PropertyCategoryId,
                        principalTable: "PropertyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyFeatureMappings_PropertyFeatures_PropertyFeatureId",
                        column: x => x.PropertyFeatureId,
                        principalTable: "PropertyFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyFeatureMappings_PropertyFeatures_PropertyFeatureId1",
                        column: x => x.PropertyFeatureId1,
                        principalTable: "PropertyFeatures",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PropertyFeatureMappings_PropertyTypes_PropertyTypeId",
                        column: x => x.PropertyTypeId,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Advertisements",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Position = table.Column<byte>(type: "tinyint", nullable: false),
                    ImageFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClickUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    LastReviewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastReviewedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advertisements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Advertisements_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DistrictRatings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CriterionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DistrictRatingCriterionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DistrictRatingCriterionMVPId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictRatings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DistrictRatings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DistrictRatings_DistrictRatingCriteriaMVP_DistrictRatingCriterionMVPId",
                        column: x => x.DistrictRatingCriterionMVPId,
                        principalTable: "DistrictRatingCriteriaMVP",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DistrictRatings_DistrictRatingCriteria_CriterionId",
                        column: x => x.CriterionId,
                        principalTable: "DistrictRatingCriteria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DistrictRatings_DistrictRatingCriteria_DistrictRatingCriterionId",
                        column: x => x.DistrictRatingCriterionId,
                        principalTable: "DistrictRatingCriteria",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DistrictRatings_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DistrictRatingsMVP",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CriterionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Stars = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistrictRatingsMVP", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DistrictRatingsMVP_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DistrictRatingsMVP_DistrictRatingCriteriaMVP_CriterionId",
                        column: x => x.CriterionId,
                        principalTable: "DistrictRatingCriteriaMVP",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DistrictRatingsMVP_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Properties",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Purpose = table.Column<byte>(type: "tinyint", nullable: true),
                    RentType = table.Column<byte>(type: "tinyint", nullable: true),
                    SaleType = table.Column<byte>(type: "tinyint", nullable: true),
                    RentMonthlyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RentYearlyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PurchasePaymentType = table.Column<byte>(type: "tinyint", nullable: true),
                    AuctionStartPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AuctionMaxPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AuctionStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AuctionDurationDays = table.Column<int>(type: "int", nullable: true),
                    IsNegotiable = table.Column<bool>(type: "bit", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    DistrictId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NorthBoundaryType = table.Column<byte>(type: "tinyint", nullable: true),
                    NorthBoundaryValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SouthBoundaryType = table.Column<byte>(type: "tinyint", nullable: true),
                    SouthBoundaryValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EastBoundaryType = table.Column<byte>(type: "tinyint", nullable: true),
                    EastBoundaryValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WestBoundaryType = table.Column<byte>(type: "tinyint", nullable: true),
                    WestBoundaryValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    FALLicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdditionalDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GoogleDistrict = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyStatusId = table.Column<byte>(type: "tinyint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,6)", nullable: true),
                    Location = table.Column<Point>(type: "geography", nullable: true),
                    IsDraft = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ViewsCount = table.Column<int>(type: "int", nullable: true),
                    BusinessOwnerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    LastReviewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastReviewedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropertyStatusId1 = table.Column<byte>(type: "tinyint", nullable: true),
                    PropertyTypeId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Properties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Properties_AspNetUsers_BusinessOwnerId",
                        column: x => x.BusinessOwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Properties_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Properties_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Properties_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Properties_PropertyCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "PropertyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Properties_PropertyStatuses_PropertyStatusId",
                        column: x => x.PropertyStatusId,
                        principalTable: "PropertyStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Properties_PropertyStatuses_PropertyStatusId1",
                        column: x => x.PropertyStatusId1,
                        principalTable: "PropertyStatuses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Properties_PropertyTypes_PropertyTypeId",
                        column: x => x.PropertyTypeId,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Properties_PropertyTypes_PropertyTypeId1",
                        column: x => x.PropertyTypeId1,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PropertyRequests",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Purpose = table.Column<byte>(type: "tinyint", nullable: false),
                    MinMonthlyRent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxMonthlyRent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinYearlyRent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxYearlyRent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxPurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PurchasePaymentType = table.Column<byte>(type: "tinyint", nullable: false),
                    RequiredArea = table.Column<int>(type: "int", nullable: true),
                    PropertyCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    AdditionalDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WhatsAppNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    LastReviewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastReviewedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyRequests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyRequests_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyRequests_PropertyCategories_PropertyCategoryId",
                        column: x => x.PropertyCategoryId,
                        principalTable: "PropertyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyRequests_PropertyTypes_PropertyTypeId",
                        column: x => x.PropertyTypeId,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "User_FAL_Certificates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    LicenseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CertificateNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CertificatePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User_FAL_Certificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_FAL_Certificates_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_User_FAL_Certificates_FAL_Licenses_LicenseId",
                        column: x => x.LicenseId,
                        principalTable: "FAL_Licenses",
                        principalColumn: "LicenseId");
                });

            migrationBuilder.CreateTable(
                name: "PropertyAttributeMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyAttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PropertyAttributeId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAttributeMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAttributeMappings_PropertyAttributes_PropertyAttributeId",
                        column: x => x.PropertyAttributeId,
                        principalTable: "PropertyAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyAttributeMappings_PropertyAttributes_PropertyAttributeId1",
                        column: x => x.PropertyAttributeId1,
                        principalTable: "PropertyAttributes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PropertyAttributeMappings_PropertyCategories_PropertyCategoryId",
                        column: x => x.PropertyCategoryId,
                        principalTable: "PropertyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyAttributeMappings_PropertyTypes_PropertyTypeId",
                        column: x => x.PropertyTypeId,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyAttributeValues",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyAttributeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyAttributeValues_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyAttributeValues_PropertyAttributes_PropertyAttributeId",
                        column: x => x.PropertyAttributeId,
                        principalTable: "PropertyAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyFeatureValues",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    PropertyFeatureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PropertyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyFeatureValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyFeatureValues_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyFeatureValues_PropertyFeatures_PropertyFeatureId",
                        column: x => x.PropertyFeatureId,
                        principalTable: "PropertyFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyFeatureValues_PropertyTypes_PropertyTypeId",
                        column: x => x.PropertyTypeId,
                        principalTable: "PropertyTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PropertyMedia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    FileType = table.Column<byte>(type: "tinyint", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsMain = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyMedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyMedia_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyViews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ViewTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyViews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyViews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyViews_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContactLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PropertyId = table.Column<long>(type: "bigint", nullable: true),
                    PropertyRequestId = table.Column<long>(type: "bigint", nullable: true),
                    BusinessOwnerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ContactMethod = table.Column<byte>(type: "tinyint", nullable: false),
                    ContactPlatform = table.Column<byte>(type: "tinyint", nullable: false),
                    SourceType = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactLogs_AspNetUsers_BusinessOwnerId",
                        column: x => x.BusinessOwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContactLogs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContactLogs_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContactLogs_PropertyRequests_PropertyRequestId",
                        column: x => x.PropertyRequestId,
                        principalTable: "PropertyRequests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PropertyRequestDistricts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<long>(type: "bigint", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyRequestDistricts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyRequestDistricts_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyRequestDistricts_PropertyRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "PropertyRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyRequestResponses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<long>(type: "bigint", nullable: false),
                    AgentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProposedPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyRequestResponses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PropertyRequestResponses_AspNetUsers_AgentId",
                        column: x => x.AgentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyRequestResponses_PropertyRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "PropertyRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "90000000-0000-0000-0000-000000000001", null, "Superadmin", "SUPERADMIN" },
                    { "90000000-0000-0000-0000-000000000002", null, "Admin", "ADMIN" },
                    { "90000000-0000-0000-0000-000000000003", null, "Moderator", "MODERATOR" },
                    { "90000000-0000-0000-0000-000000000004", null, "BrokerCommercial", "BROKERCOMMERCIAL" },
                    { "90000000-0000-0000-0000-000000000005", null, "BrokerIndividual", "BROKERINDIVIDUAL" },
                    { "90000000-0000-0000-0000-000000000006", null, "PropertyOwner", "PROPERTYOWNER" },
                    { "90000000-0000-0000-0000-000000000007", null, "PropertySeeker", "PROPERTYSEEKER" }
                });

            migrationBuilder.InsertData(
                table: "DistrictRatingCriteria",
                columns: new[] { "Id", "CreatedAt", "IsActive", "NameAr", "NameEn", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("153bd5b1-91fa-4eb4-9952-311cf323aa8e"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1977), true, "النظافة", "Cleanliness", 4, null },
                    { new Guid("5573d398-3034-4afc-85af-5ce197cb3ad5"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1971), true, "الهدوء", "Quietness", 3, null },
                    { new Guid("9eb78a1f-401c-439b-802e-e868c51dddf0"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1983), true, "مدى ملاءمة أسعار الإيجار", "Affordability of Rent", 6, null },
                    { new Guid("9f822260-3e31-4567-baa7-b1c3b2a23077"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1980), true, "توافر مواقف السيارات", "Availability of Parking", 5, null },
                    { new Guid("b07b4a3c-b805-4027-b62c-b67892389742"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1962), true, "القرب من الخدمات الأساسية", "Proximity to Basic Services", 1, null },
                    { new Guid("f5368bf7-04f6-45b5-9b2d-1053f86438ba"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1965), true, "توفر البنية التحتية", "Infrastructure Availability", 2, null }
                });

            migrationBuilder.InsertData(
                table: "DistrictRatingCriteriaMVP",
                columns: new[] { "Id", "CreatedAt", "IsActive", "NameAr", "NameEn", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("0022f964-f8a3-4eea-8870-b906ee444f4e"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3762), true, "المطاعم والمقاهي والأنشطة الترفيهية", "Restaurants, Cafes, and Recreational Activities", 10, null },
                    { new Guid("0d717f38-2ba5-4f03-9c94-3b37712d41f5"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3754), true, "نظافة الحي واهتمام البلدية", "Neighborhood Cleanliness and Municipality Care", 7, null },
                    { new Guid("0e072fe4-cc3c-47a0-baaf-7ad1e5b9c295"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3765), true, "وسائل النقل العامة", "Public Transportation", 11, null },
                    { new Guid("11bc6aa5-6da7-47da-b6df-25684b79c92b"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3772), true, "الخدمات التعليمية (مدارس قريبة)", "Educational Services (Nearby Schools)", 13, null },
                    { new Guid("2af5b0c9-6934-4e7b-9782-452d73e6898d"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3748), true, "توافر مواقف السيارات العامة", "Availability of Public Parking", 5, null },
                    { new Guid("3bfa4234-bb53-4dc9-b987-7843bc3145d2"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3740), true, "كفاءة الصرف الصحي وتصريف السيول", "Efficiency of Sanitation and Flood Drainage", 3, null },
                    { new Guid("4b18a7d4-05a3-4cc5-802d-7e73c7fd2109"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3732), true, "جودة الطرق والمداخل والأرصفة", "Quality of Roads, Entrances, and Sidewalks", 1, null },
                    { new Guid("4ef12f63-3597-448b-9ef8-2c87d58dd77b"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3745), true, "جودة شبكة الاتصالات والإنترنت", "Quality of Telecommunications and Internet", 4, null },
                    { new Guid("535ac4a3-68f2-4b47-817e-cfdc14ba3692"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3737), true, "استمرارية الكهرباء والمياه", "Continuity of Electricity and Water Supply", 2, null },
                    { new Guid("75ec33c8-a848-4549-a69c-7668511bf4fb"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3769), true, "الخدمات الصحية (مراكز الرعاية)", "Healthcare Services (Care Centers)", 12, null },
                    { new Guid("82dde700-6c2d-43c0-afa7-b98f5f75efe6"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3785), true, "روح الجوار والتعاون بين السكان", "Community Spirit and Resident Cooperation", 18, null },
                    { new Guid("8c25e813-aa90-4f27-938a-cf098d057d83"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3788), true, "المستوى الاقتصادي العام", "General Economic Level", 19, null },
                    { new Guid("9e5d444b-a389-4825-858b-d935a231eee1"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3751), true, "توفر المساحات الخضراء", "Availability of Green Spaces", 6, null },
                    { new Guid("b47bf189-680f-42c0-8f72-3e32096d6edd"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3776), true, "توفر النوادي والصالات الرياضية", "Availability of Clubs and Gyms", 15, null },
                    { new Guid("cd4ae215-7f7d-4e74-b837-f5364299a6a1"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3759), true, "الخدمات التجارية (بقالات، أسواق)", "Commercial Services (Grocery Stores, Markets)", 9, null },
                    { new Guid("cdaa385d-9b14-4408-a6e1-71ef41d9e243"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3779), true, "الأمان (إنارة، وجود دوريات أمنية)", "Security (Lighting, Security Patrols)", 16, null },
                    { new Guid("d55f76d8-e70a-4a5d-be9f-47a5456be4cd"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3774), true, "الخدمات الدينية (مساجد قابلة للوصول)", "Religious Services (Accessible Mosques)", 14, null },
                    { new Guid("dbe3f0f4-8ba5-4de5-acc6-9a56c11bda43"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3796), true, "الأسعار وقيمة الإيجار/الشراء مقارنة بالخدمات", "Price and Rent/Purchase Value Compared to Services", 20, null },
                    { new Guid("e2a0080f-779e-4b98-89fc-f871a3a3374d"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3782), true, "هدوء الحي ومستوى الضوضاء", "Neighborhood Quietness and Noise Level", 17, null },
                    { new Guid("ec476356-45ee-4190-a9ab-c047c1ce4f61"), new DateTime(2025, 5, 13, 21, 1, 16, 586, DateTimeKind.Unspecified).AddTicks(3756), true, "اهتمام بالبيئة (تشجير، إدارة النفايات)", "Environmental Attention (Afforestation, Waste Management)", 8, null }
                });

            migrationBuilder.InsertData(
                table: "FAL_Licenses",
                columns: new[] { "LicenseId", "CreatedAt", "LicenseNameAr", "LicenseNameEn", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("80000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(930), "رخصة فال للوساطة والتسويق", "FAL License for Brokerage and Marketing", 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(932) },
                    { new Guid("80000000-0000-0000-0000-000000000002"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(938), "رخصة فال لإدارة المرافق", "FAL License for Facilities Management", 2, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(939) },
                    { new Guid("80000000-0000-0000-0000-000000000003"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(942), "رخصة فال لإدارة الأملاك", "FAL License for Property Management", 3, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(943) },
                    { new Guid("80000000-0000-0000-0000-000000000004"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(946), "رخصة فال للمزادات العقارية", "FAL License for Real Estate Auctions", 4, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(946) },
                    { new Guid("80000000-0000-0000-0000-000000000005"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(949), "رخصة فال للاستشارات العقارية", "FAL License for Real Estate Consulting", 5, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(950) },
                    { new Guid("80000000-0000-0000-0000-000000000006"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(952), "رخصة فال للتحليلات العقارية", "FAL License for Real Estate Analytics", 6, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(953) }
                });

            migrationBuilder.InsertData(
                table: "PropertyAttributes",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "PropertyAttributeDescriptionsAr", "PropertyAttributeDescriptionsEn", "PropertyAttributeNameAr", "PropertyAttributeNameEn", "PropertyAttributeOptionsAr", "PropertyAttributeOptionsEn", "PropertyAttributeType", "PropertyAttributeUnitAr", "PropertyAttributeUnitEn", "PropertyTypeId", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "المساحة", "Area", null, null, (byte)1, "متر", "m", null, 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("30000000-0000-0000-0000-000000000002"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "عدد الغرف", "Number of Rooms", null, null, (byte)1, "غرفة (غرف)", "Room(s)", null, 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("30000000-0000-0000-0000-000000000003"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "عدد الحمامات", "Number of Bathrooms", null, null, (byte)1, "حمام (حمامات)", "Bathroom(s)", null, 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("30000000-0000-0000-0000-000000000004"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "هل يتوفر كهرباء؟", "Has Electricity?", null, null, (byte)2, "", "", null, 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "PropertyCategories",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "PropertyCategoryNameAr", "PropertyCategoryNameEn", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(565), null, false, "سكني", "Residential", 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(567) },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(570), null, false, "تجاري", "Commercial", 2, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(570) }
                });

            migrationBuilder.InsertData(
                table: "PropertyFeatures",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "PropertyFeatureDescriptionsAr", "PropertyFeatureDescriptionsEn", "PropertyFeatureNameAr", "PropertyFeatureNameEn", "PropertyFeatureOptionsAr", "PropertyFeatureOptionsEn", "PropertyFeatureType", "PropertyFeatureUnitAr", "PropertyFeatureUnitEn", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "حديقة", "Garden", null, null, (byte)2, "", "", 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("40000000-0000-0000-0000-000000000002"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "مسبح", "Swimming Pool", null, null, (byte)2, "", "", 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("40000000-0000-0000-0000-000000000003"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "صالة رياضية", "Gym", null, null, (byte)2, "", "", 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("40000000-0000-0000-0000-000000000004"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, null, null, "موقف سيارات", "Parking", null, null, (byte)2, "", "", 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "PropertyStatuses",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "StatusName", "UpdatedAt" },
                values: new object[,]
                {
                    { (byte)0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(678), null, false, "Under Review", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(678) },
                    { (byte)1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(679), null, false, "Approved", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(680) },
                    { (byte)2, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(680), null, false, "Rejected", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(681) }
                });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "Category", "CreatedAt", "DataType", "Description", "IsActive", "Key", "UpdatedAt", "Value" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(648), "int", "The cost of an advertisement per day in SAR", true, "AdPricePerDay", null, "50" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(650), "decimal", "Percentage of profit taken by the system per transaction", true, "SystemProfitPercentage", null, "5" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(653), "int", "Price charged by the system for each property request (in SAR).", true, "PropertyRequestPrice", null, "20" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(654), "bool", "Indicates whether the system is currently under maintenance.", true, "IsUnderMaintenance", null, "false" }
                });

            migrationBuilder.InsertData(
                table: "UserTypes",
                columns: new[] { "UserTypeId", "CreatedAt", "TypeName", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4434), "Property Seeker", new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4435) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4438), "Property Owner", new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4438) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4442), "Broker - Commercial", new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4442) },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4444), "Broker - Individual", new DateTime(2025, 9, 28, 18, 6, 7, 762, DateTimeKind.Utc).AddTicks(4444) }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AqaratUniqueId", "BlockReason", "BlockedAt", "BusinessLogo", "BusinessName", "CityId", "CommercialRegistrationNumber", "CommercialRegistrationPhoto", "ConcurrencyStamp", "ContactPhoneNumber", "CreatedAt", "DeletedAt", "DistrictId", "Email", "EmailConfirmed", "FirstName", "IsBlocked", "IsCommercialRegistrationVerified", "IsDeleted", "IsFeatured", "IsPhoneVerified", "IsVerifiedByAbsher", "LastName", "LastReviewReason", "LastReviewedAt", "LastReviewedByUserId", "Latitude", "Location", "LockoutEnabled", "LockoutEnd", "Longitude", "NormalizedEmail", "NormalizedUserName", "OtpCode", "OtpExpiryTime", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ReferrerAqaratUniqueId", "RefreshToken", "RefreshTokenExpiryTime", "ReviewStatus", "SecurityStamp", "TwoFactorEnabled", "UpdatedAt", "UserName", "UserTypeId", "WhatsAppNumber", "nationalId", "random", "transId" },
                values: new object[,]
                {
                    { "user-broker-commercial-test-account", 0, "AQ90000001", null, null, "image1.png", "بيتك للعقارات", 3, "7458521155", "pdffortest.pdf", "98f44e62-3499-417c-ac82-9c942ac4271e", "055547981", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1051), null, 75, null, false, "بيتك", false, true, false, true, true, true, "للعقارات", null, null, null, 24.7136m, null, false, null, 46.6753m, null, "055547981", null, null, null, "055547981", true, null, null, null, 0, "2ced12c7-e8e7-41dc-b081-2162d559e96a", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1051), "055547981", new Guid("33333333-3333-3333-3333-333333333333"), "055547981", null, null, null },
                    { "user-broker-commercial-test-account-2", 0, "AQ90000002", null, null, "image2.png", "عاليه للعقارات", 18, "7458521157", "pdffortest2.pdf", "35cfc147-0bcd-4fb6-bf7a-7ce1df1b59e2", "0555479812", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1083), null, 932, null, false, "عاليه", false, true, false, true, true, true, "للعقارات", null, null, null, 21.5m, null, false, null, 39.2m, null, "0555479812", null, null, null, "0555479812", true, null, null, null, 0, "cf77abd3-5a25-48ea-aa20-2772654f715a", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1084), "0555479812", new Guid("33333333-3333-3333-3333-333333333333"), "0555479812", null, null, null },
                    { "user-broker-commercial-test-account-3", 0, "AQ90000003", null, null, "image3.png", "أجياد العقاري", 13, "7458521158", "pdffortest3.pdf", "385b1070-5823-4f31-825f-6ef7bf8e1c76", "0555479813", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1099), null, 1998, null, false, "اجياد", false, true, false, true, true, true, "العقاري", null, null, null, 21.51m, null, false, null, 39.21m, null, "0555479813", null, null, null, "0555479813", true, null, null, null, 0, "4a0e53a3-ea73-47eb-a564-78f3f5991438", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1099), "0555479813", new Guid("33333333-3333-3333-3333-333333333333"), "0555479813", null, null, null },
                    { "user-broker-commercial-test-account-4", 0, "AQ90000004", null, null, "image4.png", "النبلاء العقارية", 18, "7458521159", "pdffortest4.pdf", "8c996e6b-38ab-4153-8ae3-b1b422325f9c", "0555479814", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1116), null, 932, null, false, "النبلاء", false, true, false, true, true, true, "العقارية", null, null, null, 21.52m, null, false, null, 39.22m, null, "0555479814", null, null, null, "0555479814", true, null, null, null, 0, "fd72b99c-1efe-4d09-9f62-0e65adac2fd7", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1116), "0555479814", new Guid("33333333-3333-3333-3333-333333333333"), "0555479814", null, null, null },
                    { "user-broker-commercial-test-account-5", 0, "AQ90000005", null, null, "image5.jpg", "كازا العقارية", 13, "7458521160", "pdffortest5.pdf", "15b11d38-60f9-4969-9528-6e6c60533282", "0555479815", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1133), null, 1998, null, false, "كازا", false, true, false, true, true, true, "العقارية", null, null, null, 21.53m, null, false, null, 39.23m, null, "0555479815", null, null, null, "0555479815", true, null, null, null, 0, "3600914f-daba-42c6-ab24-fea07c33f36a", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1134), "0555479815", new Guid("33333333-3333-3333-3333-333333333333"), "0555479815", null, null, null },
                    { "user-broker-commercial-test-account-6", 0, "AQ90000006", null, null, "image6.png", "الشركة العقارية", 13, "7458521161", "pdffortest6.pdf", "67a12f69-28b6-46aa-a458-f4f4b06baf00", "0555479816", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1238), null, 1998, null, false, "الشركة", false, true, false, true, true, true, "العقارية", null, null, null, 21.2m, null, false, null, 39.1m, null, "0555479816", null, null, null, "0555479816", true, null, null, null, 0, "79b238e5-8825-41d1-bad3-6784606342a2", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1238), "0555479816", new Guid("33333333-3333-3333-3333-333333333333"), "0555479816", null, null, null },
                    { "user-broker-individual-test-account-7", 0, "AQ90000007", null, null, "logophoto.png", "Real Estate Group 5", 13, "7458521162", "pdffortest7.pdf", "b2880a7a-ea6b-496e-b31e-b67bab75b185", "0555479817", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1259), null, 1998, null, false, "Broker5", false, false, false, true, true, true, "Agent5", null, null, null, 21.05m, null, false, null, 39.41m, null, "0555479817", null, null, null, "0555479817", true, "AQ90000006", null, null, 0, "2a320e0a-04a5-4bc0-bf54-dd2eec184335", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1259), "0555479817", new Guid("44444444-4444-4444-4444-444444444444"), "0555479817", null, null, null },
                    { "user-property-seeker-test-account", 0, "AQ00000001", null, null, null, null, null, null, null, "1b9a05ee-68da-423a-947a-e0d462fdf5b4", null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1001), null, null, null, false, "Raed", false, false, false, false, true, true, "Albarakati", null, null, null, null, null, false, null, null, null, "0532328393", null, null, null, "0532328393", true, null, null, null, 0, "47f1489a-ca85-4acf-9df4-26d6dbcc0f19", false, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1003), "0532328393", new Guid("11111111-1111-1111-1111-111111111111"), null, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "PropertyTypes",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "DeletedAt", "IsDeleted", "PropertyTypeNameAr", "PropertyTypeNameEn", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(598), null, false, "فيلا", "Villa", 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(598) },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(600), null, false, "شقة", "Apartment", 2, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(601) },
                    { new Guid("20000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(602), null, false, "معرض", "Shop", 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(602) },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(604), null, false, "أرض", "Land", 2, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(604) }
                });

            migrationBuilder.InsertData(
                table: "Advertisements",
                columns: new[] { "Id", "ClickUrl", "CreatedAt", "DurationInDays", "ImageFileName", "IsActive", "IsDeleted", "IsVerified", "LastReviewReason", "LastReviewedAt", "LastReviewedByUserId", "Position", "ReviewStatus", "StartDate", "UserId" },
                values: new object[,]
                {
                    { 1L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1718), 120, "TopAd1.jpg", true, false, true, null, null, null, (byte)1, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1717), "user-property-seeker-test-account" },
                    { 2L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1721), 120, "TopAd2.jpg", true, false, true, null, null, null, (byte)1, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1721), "user-property-seeker-test-account" },
                    { 3L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1723), 120, "TopAd3.jpg", true, false, true, null, null, null, (byte)1, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1723), "user-property-seeker-test-account" },
                    { 4L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1725), 120, "TopAd4.jpg", true, false, true, null, null, null, (byte)1, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1725), "user-property-seeker-test-account" },
                    { 5L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1727), 120, "TopAd5.jpg", true, false, true, null, null, null, (byte)1, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1727), "user-property-seeker-test-account" },
                    { 6L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1729), 120, "TopAd6.jpg", true, false, true, null, null, null, (byte)1, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1729), "user-property-seeker-test-account" },
                    { 7L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1731), 120, "BottomAd1.jpg", true, false, true, null, null, null, (byte)2, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1731), "user-property-seeker-test-account" },
                    { 8L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1734), 120, "BottomAd2.jpg", true, false, true, null, null, null, (byte)2, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1733), "user-property-seeker-test-account" },
                    { 9L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1735), 120, "BottomAd3.jpg", true, false, true, null, null, null, (byte)2, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1735), "user-property-seeker-test-account" },
                    { 10L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1737), 120, "BottomAd4.jpg", true, false, true, null, null, null, (byte)2, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1737), "user-property-seeker-test-account" },
                    { 11L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1739), 120, "BottomAd5.jpg", true, false, true, null, null, null, (byte)2, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1739), "user-property-seeker-test-account" },
                    { 12L, "https://aqarat.vip", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1741), 120, "BottomAd6.jpg", true, false, false, null, null, null, (byte)2, 0, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1741), "user-property-seeker-test-account" }
                });

            migrationBuilder.InsertData(
                table: "Properties",
                columns: new[] { "Id", "AdditionalDetails", "AuctionDurationDays", "AuctionMaxPrice", "AuctionStartDate", "AuctionStartPrice", "BusinessOwnerId", "CategoryId", "CityId", "CreatedAt", "DeletedAt", "DistrictId", "EastBoundaryType", "EastBoundaryValue", "FALLicenseNumber", "GoogleDistrict", "IsActive", "IsDeleted", "IsDraft", "IsFeatured", "IsNegotiable", "LastReviewReason", "LastReviewedAt", "LastReviewedByUserId", "Latitude", "Location", "Longitude", "NorthBoundaryType", "NorthBoundaryValue", "PropertyStatusId", "PropertyStatusId1", "PropertyTypeId", "PropertyTypeId1", "PurchasePaymentType", "Purpose", "RentMonthlyPrice", "RentType", "RentYearlyPrice", "ReviewStatus", "SalePrice", "SaleType", "SouthBoundaryType", "SouthBoundaryValue", "UpdatedAt", "UserId", "ViewsCount", "WestBoundaryType", "WestBoundaryValue" },
                values: new object[,]
                {
                    { 1L, "Nice apartment near Haram.", null, null, null, null, "user-broker-commercial-test-account", new Guid("10000000-0000-0000-0000-000000000001"), 6, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1376), null, 851, (byte)1, "8", "7451237890", "Al-Aziziyah, Mecca", true, false, false, true, false, null, null, null, 21.395m, null, 39.8584m, (byte)1, "10", (byte)1, null, new Guid("20000000-0000-0000-0000-000000000002"), null, null, (byte)1, 3000m, (byte)1, null, 1, null, null, (byte)1, "15", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1376), "user-property-seeker-test-account", null, (byte)1, "5" },
                    { 2L, "Luxurious villa in prime location.", null, null, null, null, "user-broker-commercial-test-account", new Guid("10000000-0000-0000-0000-000000000001"), 3, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1385), null, 75, (byte)1, "8", "7454561230", "Al-Olaya, Riyadh", true, false, false, true, false, null, null, null, 24.7136m, null, 46.6753m, (byte)1, "10", (byte)1, null, new Guid("20000000-0000-0000-0000-000000000001"), null, (byte)1, (byte)2, null, null, null, 1, 850000m, (byte)1, (byte)1, "15", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1385), "user-property-seeker-test-account", null, (byte)1, "5" },
                    { 3L, "Great location for business.", null, null, null, null, "user-broker-commercial-test-account", new Guid("10000000-0000-0000-0000-000000000002"), 18, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1392), null, 961, (byte)2, "8555", "7458745123", "Al-Rawdah, Jeddah", true, false, false, false, false, null, null, null, 21.5433m, null, 39.1728m, (byte)1, "10", (byte)1, null, new Guid("20000000-0000-0000-0000-000000000003"), null, (byte)2, (byte)2, null, null, null, 1, 950000m, (byte)1, (byte)2, "1545", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1392), "user-property-seeker-test-account", null, (byte)1, "5" },
                    { 4L, "Nice apartment near Haram.", null, null, null, null, "user-broker-commercial-test-account", new Guid("10000000-0000-0000-0000-000000000001"), 18, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1402), null, 961, (byte)1, "8", "7451237890", "Al-Rawdah, Jeddah", false, false, false, false, false, null, null, null, 21.5422m, null, 39.1702m, (byte)1, "10", (byte)0, null, new Guid("20000000-0000-0000-0000-000000000002"), null, null, (byte)1, null, (byte)2, 45000m, 0, null, null, (byte)1, "15", new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1402), "user-property-seeker-test-account", null, (byte)1, "5" }
                });

            migrationBuilder.InsertData(
                table: "PropertyAttributeMappings",
                columns: new[] { "Id", "DeletedAt", "IsDeleted", "IsRequired", "PropertyAttributeId", "PropertyAttributeId1", "PropertyCategoryId", "PropertyTypeId", "SortOrder" },
                values: new object[,]
                {
                    { 1, null, false, true, new Guid("30000000-0000-0000-0000-000000000001"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), 1 },
                    { 2, null, false, false, new Guid("30000000-0000-0000-0000-000000000002"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), 2 },
                    { 3, null, false, true, new Guid("30000000-0000-0000-0000-000000000003"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), 3 },
                    { 4, null, false, false, new Guid("30000000-0000-0000-0000-000000000004"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), 4 },
                    { 5, null, false, true, new Guid("30000000-0000-0000-0000-000000000001"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), 1 },
                    { 6, null, false, false, new Guid("30000000-0000-0000-0000-000000000002"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), 2 },
                    { 7, null, false, true, new Guid("30000000-0000-0000-0000-000000000003"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), 3 },
                    { 8, null, false, false, new Guid("30000000-0000-0000-0000-000000000004"), null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), 4 }
                });

            migrationBuilder.InsertData(
                table: "PropertyFeatureMappings",
                columns: new[] { "Id", "DeletedAt", "IsDeleted", "IsRequired", "PropertyCategoryId", "PropertyFeatureId", "PropertyFeatureId1", "PropertyTypeId", "SortOrder" },
                values: new object[,]
                {
                    { 1, null, false, true, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000001"), null, new Guid("20000000-0000-0000-0000-000000000001"), 1 },
                    { 2, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000002"), null, new Guid("20000000-0000-0000-0000-000000000001"), 2 },
                    { 3, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000003"), null, new Guid("20000000-0000-0000-0000-000000000001"), 3 },
                    { 4, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000004"), null, new Guid("20000000-0000-0000-0000-000000000001"), 4 },
                    { 5, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000001"), null, new Guid("20000000-0000-0000-0000-000000000002"), 1 },
                    { 6, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000002"), null, new Guid("20000000-0000-0000-0000-000000000002"), 2 },
                    { 7, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000003"), null, new Guid("20000000-0000-0000-0000-000000000002"), 3 },
                    { 8, null, false, false, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000004"), null, new Guid("20000000-0000-0000-0000-000000000002"), 4 }
                });

            migrationBuilder.InsertData(
                table: "PropertyRequests",
                columns: new[] { "Id", "AdditionalDetails", "CityId", "ContactPhoneNumber", "CreatedAt", "DeletedAt", "IsClosed", "IsDeleted", "IsFeatured", "LastReviewReason", "LastReviewedAt", "LastReviewedByUserId", "MaxMonthlyRent", "MaxPurchasePrice", "MaxYearlyRent", "MinMonthlyRent", "MinPurchasePrice", "MinYearlyRent", "PropertyCategoryId", "PropertyTypeId", "PurchasePaymentType", "Purpose", "RequiredArea", "ReviewStatus", "Status", "UpdatedAt", "UserId", "WhatsAppNumber" },
                values: new object[,]
                {
                    { 1L, "Test request 1", 18, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1856), null, false, false, true, null, null, null, null, 715000m, null, null, 510000m, null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), (byte)0, (byte)2, 110, 0, (byte)1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1813), "user-property-seeker-test-account", null },
                    { 2L, "Test request 2", 18, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1862), null, false, false, true, null, null, null, 3700m, null, null, 2700m, null, null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), (byte)3, (byte)1, 120, 0, (byte)1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1858), "user-property-seeker-test-account", null },
                    { 3L, "Test request 3", 3, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1867), null, false, false, true, null, null, null, null, 745000m, null, null, 530000m, null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), (byte)1, (byte)2, 130, 0, (byte)1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1863), "user-property-seeker-test-account", null },
                    { 4L, "Test request 4", 3, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1871), null, false, false, true, null, null, null, 3900m, null, null, 2900m, null, null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), (byte)0, (byte)1, 140, 0, (byte)1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1868), "user-property-seeker-test-account", null },
                    { 5L, "Test request 5", 6, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1874), null, false, false, true, null, null, null, null, 775000m, null, null, 550000m, null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000001"), (byte)3, (byte)2, 150, 0, (byte)2, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1872), "user-property-seeker-test-account", null },
                    { 6L, "Test request 6", 6, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1879), null, false, false, true, null, null, null, 4100m, null, null, 3100m, null, null, new Guid("10000000-0000-0000-0000-000000000001"), new Guid("20000000-0000-0000-0000-000000000002"), (byte)0, (byte)1, 160, 0, (byte)1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1876), "user-property-seeker-test-account", null }
                });

            migrationBuilder.InsertData(
                table: "User_FAL_Certificates",
                columns: new[] { "Id", "CertificateNumber", "CertificatePhoto", "CreatedAt", "DeletedAt", "IsDeleted", "IsVerified", "LicenseId", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1L, "742259596", null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1319), null, false, true, new Guid("80000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1320), "user-broker-commercial-test-account" },
                    { 2L, "742259598", null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1326), null, false, true, new Guid("80000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1326), "user-broker-commercial-test-account-2" },
                    { 3L, "742259599", null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1329), null, false, true, new Guid("80000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1330), "user-broker-commercial-test-account-3" },
                    { 4L, "7422595910", null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1332), null, false, true, new Guid("80000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1333), "user-broker-commercial-test-account-4" },
                    { 5L, "7422595911", null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1335), null, false, true, new Guid("80000000-0000-0000-0000-000000000001"), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1336), "user-broker-commercial-test-account-5" }
                });

            migrationBuilder.InsertData(
                table: "PropertyAttributeValues",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "PropertyAttributeId", "PropertyId", "UpdatedAt", "Value" },
                values: new object[,]
                {
                    { 1L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1607), null, false, new Guid("30000000-0000-0000-0000-000000000001"), 1L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1607), "200" },
                    { 2L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1608), null, false, new Guid("30000000-0000-0000-0000-000000000002"), 1L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1609), "3" },
                    { 3L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1610), null, false, new Guid("30000000-0000-0000-0000-000000000003"), 1L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1610), "2" },
                    { 4L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1611), null, false, new Guid("30000000-0000-0000-0000-000000000004"), 1L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1611), "True" },
                    { 5L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1612), null, false, new Guid("30000000-0000-0000-0000-000000000001"), 2L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1613), "350" },
                    { 6L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1614), null, false, new Guid("30000000-0000-0000-0000-000000000002"), 2L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1614), "10" },
                    { 7L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1615), null, false, new Guid("30000000-0000-0000-0000-000000000003"), 2L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1615), "12" },
                    { 8L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1616), null, false, new Guid("30000000-0000-0000-0000-000000000004"), 2L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1616), "True" },
                    { 9L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1617), null, false, new Guid("30000000-0000-0000-0000-000000000001"), 3L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1618), "450" },
                    { 10L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1619), null, false, new Guid("30000000-0000-0000-0000-000000000002"), 3L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1619), "5" },
                    { 11L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1620), null, false, new Guid("30000000-0000-0000-0000-000000000003"), 3L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1620), "4" },
                    { 12L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1621), null, false, new Guid("30000000-0000-0000-0000-000000000004"), 3L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1621), "True" },
                    { 13L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1622), null, false, new Guid("30000000-0000-0000-0000-000000000001"), 4L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1623), "150" },
                    { 14L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1624), null, false, new Guid("30000000-0000-0000-0000-000000000002"), 4L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1624), "6" },
                    { 15L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1625), null, false, new Guid("30000000-0000-0000-0000-000000000003"), 4L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1625), "7" },
                    { 16L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1626), null, false, new Guid("30000000-0000-0000-0000-000000000004"), 4L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1626), "True" }
                });

            migrationBuilder.InsertData(
                table: "PropertyFeatureValues",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "IsDeleted", "PropertyFeatureId", "PropertyId", "PropertyTypeId", "UpdatedAt", "Value" },
                values: new object[,]
                {
                    { 1L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1660), null, false, new Guid("40000000-0000-0000-0000-000000000001"), 1L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1660), "True" },
                    { 2L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1662), null, false, new Guid("40000000-0000-0000-0000-000000000003"), 1L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1662), "True" },
                    { 3L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1663), null, false, new Guid("40000000-0000-0000-0000-000000000004"), 1L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1664), "True" },
                    { 4L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1665), null, false, new Guid("40000000-0000-0000-0000-000000000001"), 2L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1665), "True" },
                    { 5L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1666), null, false, new Guid("40000000-0000-0000-0000-000000000002"), 2L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1667), "True" },
                    { 6L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1668), null, false, new Guid("40000000-0000-0000-0000-000000000003"), 2L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1668), "True" },
                    { 7L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1669), null, false, new Guid("40000000-0000-0000-0000-000000000004"), 2L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1669), "True" },
                    { 8L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1670), null, false, new Guid("40000000-0000-0000-0000-000000000001"), 3L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1670), "True" },
                    { 9L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1671), null, false, new Guid("40000000-0000-0000-0000-000000000002"), 3L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1671), "True" },
                    { 10L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1672), null, false, new Guid("40000000-0000-0000-0000-000000000003"), 3L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1672), "True" },
                    { 11L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1673), null, false, new Guid("40000000-0000-0000-0000-000000000004"), 3L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1674), "True" },
                    { 12L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1675), null, false, new Guid("40000000-0000-0000-0000-000000000001"), 4L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1675), "True" },
                    { 13L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1676), null, false, new Guid("40000000-0000-0000-0000-000000000002"), 4L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1676), "True" },
                    { 14L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1677), null, false, new Guid("40000000-0000-0000-0000-000000000003"), 4L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1678), "True" },
                    { 15L, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1679), null, false, new Guid("40000000-0000-0000-0000-000000000004"), 4L, null, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1679), "True" }
                });

            migrationBuilder.InsertData(
                table: "PropertyMedia",
                columns: new[] { "Id", "DeletedAt", "FileName", "FileType", "IsDeleted", "IsMain", "PropertyId", "SortOrder", "UpdatedAt", "UploadedAt" },
                values: new object[,]
                {
                    { new Guid("0a0245c7-8726-417b-b271-27687524f406"), null, "propertyimgtest2.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1486), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1488) },
                    { new Guid("0d437205-e086-4c21-8130-b3f5ef17ac79"), null, "propertyimgtest2.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1437), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1438) },
                    { new Guid("0fe9fbe0-035d-4e79-b776-e0a59857321f"), null, "propertyimgtest3.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1549), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1550) },
                    { new Guid("16f090f0-2508-4223-99f9-e63877467330"), null, "propertyimgtest5.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1447), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1449) },
                    { new Guid("18c27c66-7bad-42a1-82ac-399d75ead226"), null, "propertyimgtest6.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1559), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1560) },
                    { new Guid("1e5f7145-7a71-4f2c-8edc-c0c87eb050cf"), null, "propertyimgtest7.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1479), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1480) },
                    { new Guid("2a195f20-f3e4-4a0a-9736-92ccc0bd2e5b"), null, "propertyimgtest4.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1442), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1446) },
                    { new Guid("30994c2c-1805-4566-b69a-f317d493d322"), null, "propertyimgtest4.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1469), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1472) },
                    { new Guid("3b67a6a8-1b52-46a2-83f6-02b1805e4c20"), null, "propertyimgtest5.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1495), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1497) },
                    { new Guid("3d333721-6777-4c42-8825-efaa92b38804"), null, "propertyimgtest5.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1473), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1475) },
                    { new Guid("3dcccf70-5b34-4ccd-85ad-434586156f8f"), null, "propertyimgtest7.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1500), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1501) },
                    { new Guid("4a433641-3d7a-4449-9dd6-587015be8de7"), null, "propertyimgtest8.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1481), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1483) },
                    { new Guid("509fc572-a9c2-4a9d-bb5b-567973e8f68a"), null, "propertyimgtest5.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1556), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1557) },
                    { new Guid("587fd332-5334-4cb4-ab33-f1e8d9f471f4"), null, "propertyimgtest8.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1564), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1565) },
                    { new Guid("588df244-1a8d-440f-a74d-7b20279b82c0"), null, "propertyimgtest6.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1450), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1454) },
                    { new Guid("5f1633ec-d11e-4b66-805c-f2f0197f12aa"), null, "propertyimgtest8.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1458), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1459) },
                    { new Guid("6043e795-1762-449a-8f89-efee585afa72"), null, "propertyimgtest1.jpg", (byte)1, false, true, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1431), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1435) },
                    { new Guid("71b19380-9cae-4f58-8e7d-43bb0d3c2979"), null, "propertyimgtest6.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1476), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1478) },
                    { new Guid("77d5d20f-6591-48f1-b067-cb30da6c9413"), null, "propertyimgtest4.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1491), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1494) },
                    { new Guid("927be7b7-b938-49f3-984b-c967d442d81f"), null, "propertyimgtest3.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1466), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1467) },
                    { new Guid("9586edfd-a0c6-47f4-b7f4-1a15c7a2868f"), null, "propertyimgtest2.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1546), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1548) },
                    { new Guid("96d75567-a6e7-4337-90f8-845eeb7a5759"), null, "propertyimgtest2.jpg", (byte)1, false, false, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1463), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1464) },
                    { new Guid("b349a058-4651-4ced-9104-94773dda9cd7"), null, "propertyimgtest7.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1455), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1457) },
                    { new Guid("b68d2fea-f8d7-4e0f-9e4a-fce1314f9e20"), null, "propertyimgtest6.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1498), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1499) },
                    { new Guid("c498cef9-6c33-4e83-898b-5f3bc9afd1be"), null, "propertyimgtest1.jpg", (byte)1, false, true, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1505), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1506) },
                    { new Guid("c7157ced-d44e-47a0-a12a-6be2ae1b9c14"), null, "propertyimgtest3.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1489), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1490) },
                    { new Guid("cc62c22f-051f-412b-b286-276edbd9c93c"), null, "propertyimgtest1.jpg", (byte)1, false, true, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1484), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1485) },
                    { new Guid("d23cb219-e87d-4261-b0a4-55e69dab3e82"), null, "propertyimgtest8.jpg", (byte)1, false, false, 3L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1502), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1504) },
                    { new Guid("dc78d351-89a6-44c5-b4bd-89e01aed2202"), null, "propertyimgtest4.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1552), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1555) },
                    { new Guid("e4597d6f-0102-432c-9f5b-29743e3d27f7"), null, "propertyimgtest1.jpg", (byte)1, false, true, 2L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1460), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1462) },
                    { new Guid("e9ca7278-ecfb-4fa0-99ff-c7956c694f7f"), null, "propertyimgtest7.jpg", (byte)1, false, false, 4L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1561), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1562) },
                    { new Guid("eb8e3f25-790f-4236-b7a1-286bfc1df8a7"), null, "propertyimgtest3.jpg", (byte)1, false, false, 1L, 1, new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1439), new DateTime(2025, 9, 28, 18, 6, 7, 771, DateTimeKind.Utc).AddTicks(1441) }
                });

            migrationBuilder.InsertData(
                table: "PropertyRequestDistricts",
                columns: new[] { "Id", "DistrictId", "RequestId" },
                values: new object[,]
                {
                    { 1L, 961, 1L },
                    { 2L, 961, 2L },
                    { 3L, 75, 3L },
                    { 4L, 75, 4L },
                    { 5L, 851, 5L },
                    { 6L, 851, 6L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Advertisements_UserId",
                table: "Advertisements",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_AqaratUniqueId",
                table: "AspNetUsers",
                column: "AqaratUniqueId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CityId",
                table: "AspNetUsers",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CommercialRegistrationNumber",
                table: "AspNetUsers",
                column: "CommercialRegistrationNumber",
                unique: true,
                filter: "[CommercialRegistrationNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DistrictId",
                table: "AspNetUsers",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_PhoneNumber",
                table: "AspNetUsers",
                column: "PhoneNumber",
                unique: true,
                filter: "[PhoneNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserTypeId",
                table: "AspNetUsers",
                column: "UserTypeId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ContactLogs_BusinessOwnerId",
                table: "ContactLogs",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactLogs_PropertyId",
                table: "ContactLogs",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactLogs_PropertyRequestId",
                table: "ContactLogs",
                column: "PropertyRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactLogs_UserId",
                table: "ContactLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatings_CriterionId",
                table: "DistrictRatings",
                column: "CriterionId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatings_DistrictId_UserId_CriterionId",
                table: "DistrictRatings",
                columns: new[] { "DistrictId", "UserId", "CriterionId" });

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatings_DistrictRatingCriterionId",
                table: "DistrictRatings",
                column: "DistrictRatingCriterionId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatings_DistrictRatingCriterionMVPId",
                table: "DistrictRatings",
                column: "DistrictRatingCriterionMVPId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatings_UserId",
                table: "DistrictRatings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatingsMVP_CriterionId",
                table: "DistrictRatingsMVP",
                column: "CriterionId");

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatingsMVP_DistrictId_UserId_CriterionId",
                table: "DistrictRatingsMVP",
                columns: new[] { "DistrictId", "UserId", "CriterionId" });

            migrationBuilder.CreateIndex(
                name: "IX_DistrictRatingsMVP_UserId",
                table: "DistrictRatingsMVP",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_PropertyId",
                table: "Favorites",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId_PropertyId",
                table: "Favorites",
                columns: new[] { "UserId", "PropertyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentGatewayId",
                table: "Payments",
                column: "PaymentGatewayId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Properties_BusinessOwnerId",
                table: "Properties",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_CategoryId",
                table: "Properties",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_CityId",
                table: "Properties",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_DistrictId",
                table: "Properties",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_PropertyStatusId",
                table: "Properties",
                column: "PropertyStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_PropertyStatusId1",
                table: "Properties",
                column: "PropertyStatusId1");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_PropertyTypeId",
                table: "Properties",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_PropertyTypeId1",
                table: "Properties",
                column: "PropertyTypeId1");

            migrationBuilder.CreateIndex(
                name: "IX_Properties_UserId",
                table: "Properties",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributeMappings_PropertyAttributeId",
                table: "PropertyAttributeMappings",
                column: "PropertyAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributeMappings_PropertyAttributeId1",
                table: "PropertyAttributeMappings",
                column: "PropertyAttributeId1");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributeMappings_PropertyCategoryId",
                table: "PropertyAttributeMappings",
                column: "PropertyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributeMappings_PropertyTypeId",
                table: "PropertyAttributeMappings",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributes_PropertyTypeId",
                table: "PropertyAttributes",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributeValues_PropertyAttributeId",
                table: "PropertyAttributeValues",
                column: "PropertyAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyAttributeValues_PropertyId",
                table: "PropertyAttributeValues",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureMappings_PropertyCategoryId",
                table: "PropertyFeatureMappings",
                column: "PropertyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureMappings_PropertyFeatureId",
                table: "PropertyFeatureMappings",
                column: "PropertyFeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureMappings_PropertyFeatureId1",
                table: "PropertyFeatureMappings",
                column: "PropertyFeatureId1");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureMappings_PropertyTypeId",
                table: "PropertyFeatureMappings",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureValues_PropertyFeatureId",
                table: "PropertyFeatureValues",
                column: "PropertyFeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureValues_PropertyId",
                table: "PropertyFeatureValues",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyFeatureValues_PropertyTypeId",
                table: "PropertyFeatureValues",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyMedia_PropertyId",
                table: "PropertyMedia",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequestDistricts_DistrictId",
                table: "PropertyRequestDistricts",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequestDistricts_RequestId",
                table: "PropertyRequestDistricts",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequestResponses_AgentId",
                table: "PropertyRequestResponses",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequestResponses_RequestId",
                table: "PropertyRequestResponses",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequests_CityId",
                table: "PropertyRequests",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequests_PropertyCategoryId",
                table: "PropertyRequests",
                column: "PropertyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequests_PropertyTypeId",
                table: "PropertyRequests",
                column: "PropertyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyRequests_UserId",
                table: "PropertyRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyTypes_CategoryId",
                table: "PropertyTypes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyViews_PropertyId",
                table: "PropertyViews",
                column: "PropertyId");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyViews_UserId",
                table: "PropertyViews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewLogs_ResourceType_ResourceId_CreatedAt",
                table: "ReviewLogs",
                columns: new[] { "ResourceType", "ResourceId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ReviewLogs_ReviewerUserId",
                table: "ReviewLogs",
                column: "ReviewerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_User_FAL_Certificates_LicenseId",
                table: "User_FAL_Certificates",
                column: "LicenseId");

            migrationBuilder.CreateIndex(
                name: "IX_User_FAL_Certificates_UserId",
                table: "User_FAL_Certificates",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Advertisements");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ContactLogs");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "DistrictRatings");

            migrationBuilder.DropTable(
                name: "DistrictRatingsMVP");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "PropertyAttributeMappings");

            migrationBuilder.DropTable(
                name: "PropertyAttributeValues");

            migrationBuilder.DropTable(
                name: "PropertyFeatureMappings");

            migrationBuilder.DropTable(
                name: "PropertyFeatureValues");

            migrationBuilder.DropTable(
                name: "PropertyMedia");

            migrationBuilder.DropTable(
                name: "PropertyRequestDistricts");

            migrationBuilder.DropTable(
                name: "PropertyRequestResponses");

            migrationBuilder.DropTable(
                name: "PropertyViews");

            migrationBuilder.DropTable(
                name: "ReviewLogs");

            migrationBuilder.DropTable(
                name: "SavedCards");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "StaticContents");

            migrationBuilder.DropTable(
                name: "User_FAL_Certificates");

            migrationBuilder.DropTable(
                name: "WebhookLogs");

            migrationBuilder.DropTable(
                name: "WebhookRegistrations");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "DistrictRatingCriteria");

            migrationBuilder.DropTable(
                name: "DistrictRatingCriteriaMVP");

            migrationBuilder.DropTable(
                name: "PropertyAttributes");

            migrationBuilder.DropTable(
                name: "PropertyFeatures");

            migrationBuilder.DropTable(
                name: "PropertyRequests");

            migrationBuilder.DropTable(
                name: "Properties");

            migrationBuilder.DropTable(
                name: "FAL_Licenses");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "PropertyStatuses");

            migrationBuilder.DropTable(
                name: "PropertyTypes");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.DropTable(
                name: "PropertyCategories");
        }
    }
}
