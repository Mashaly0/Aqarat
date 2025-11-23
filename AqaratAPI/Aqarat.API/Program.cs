using Aqarat.Application.Interfaces;
using Aqarat.Application.Utilities;
using Aqarat.Domain.Entities;
using Aqarat.Infrastructure.Data;
using Aqarat.Infrastructure.Data.Seeding;
using Aqarat.Infrastructure.Extensions;
using Aqarat.Infrastructure.Implementations;
using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// 1 قاعدة البيانات
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.UseNetTopologySuite()
    );
});

// 2 IdentityCore (بلا ملفات تعريف ارتباط)
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 3;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 3 مصادقة JWT
var secretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrEmpty(secretKey))
    throw new InvalidOperationException("JWT Secret key is missing.");

var keyBytes = Encoding.UTF8.GetBytes(secretKey);
var issuers = builder.Configuration.GetSection("Jwt:Issuer").Get<string[]>() ?? Array.Empty<string>();
var audiences = builder.Configuration.GetSection("Jwt:Audience").Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateIssuer = issuers.Length > 0,
            ValidIssuers = issuers,

            ValidateAudience = audiences.Length > 0,
            ValidAudiences = audiences,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// 4 CORS للنطاقات المسموح بها
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins(
                "https://localhost:44366",
                "https://localhost:7024",
                "https://localhost:7012",
                "https://maqrat.com:2022",
                "https://www.aqarat.vip",
                "https://aqarat.vip",
                "https://www.maqrat.com",
                "https://maqrat.com",
                "https://www.api.aqarat.vip",
                //    "https://www.aqarat-re.com",
                //   "https://aqarat-re.com",
                "https://api.aqarat.vip")
              .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
              .WithHeaders("Content-Type", "Authorization", "Accept-Language", "Required-Type");
    });
});

// 5 Rate-Limiting
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
builder.Services.AddScoped<IReviewService, ReviewService>();

// 6 خدمات أساسية
builder.Services.AddControllers();
builder.Services.AddInfrastructureServices(builder.Configuration);

// 7 Swagger + JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aqarat API",
        Version = "v1",
        Description = "API documentation for Aqarat system."
    });

    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer {token}'"
    });

    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

AppUrlHelper.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());

using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var db = sp.GetRequiredService<ApplicationDbContext>();
    var connStr = sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")!;

    // (جديد) تأكد من وجود قاعدة البيانات أولاً
    //await EnsureDatabaseExistsAsync(connStr, logger);

    // 1) نفّذ سكربت المناطق/المدن/الأحياء (مرة واحدة فقط عند الحاجة)
    //await EnsureGeoTablesExistAsync(connStr, @"D:\RegionsCitiesDistricts.sql", logger);

    // 2) بعدها طبّق بقية المايجريشن
    //await db.Database.MigrateAsync();


}



// استدعاء Seeder داخل نطاق خدمة
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedSuperAdminAsync(scope.ServiceProvider);
}


// 8 Swagger في وضع التطوير فقط
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();

}
else
{
    app.UseSwagger(); //يجب إخراجه لاحقا
    app.UseSwaggerUI();  //يجب إخراجه لاحقا
    app.UseDeveloperExceptionPage();  //يجب إخراجه لاحقا

    // app.UseExceptionHandler("/error");
}

// 9 رؤوس Forwarded (لو كان خلف Proxy)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// 10 أمان النقل
app.UseHttpsRedirection();



if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseStaticFiles();
// 11 رؤوس الحماية الإضافية
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    //context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains; preload");
    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; script-src 'self'; object-src 'none';");
    context.Response.Headers.Add("Referrer-Policy", "no-referrer");
    await next();
});


app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" && context.Request.Method == "GET")
    {
        var ip = context.Connection.RemoteIpAddress?.ToString();
        var userAgent = context.Request.Headers["User-Agent"].ToString();
        var time = DateTime.UtcNow;

        Console.WriteLine($"[UNAUTHORIZED VISIT] IP: {ip}, UA: {userAgent}, Time: {time}");

        // إعادة التوجيه إلى صفحة HTML داخل wwwroot
        context.Response.Redirect("/visitor/index.html");
        return; // ← لمنع استمرار الطلب في Middleware
    }
    else
    {
        await next();
    }
});


// 12 ترتيب الـ Middleware
app.UseRouting();
app.UseCors("AllowSpecificOrigins");
app.UseIpRateLimiting();
app.UseAuthentication();
app.UseAuthorization();

// 13 نقاط النهاية
app.MapControllers();

app.Run();

static async Task EnsureDatabaseExistsAsync(string connectionString, ILogger logger)
{
    // نفك الاتصال لمعرفة اسم القاعدة والخادم
    var csb = new SqlConnectionStringBuilder(connectionString);
    var targetDb = csb.InitialCatalog;         // AqaratDB مثلاً
    if (string.IsNullOrWhiteSpace(targetDb))
        throw new InvalidOperationException("ConnectionString must include Initial Catalog / Database name.");

    // نبدّل للاتصال بقاعدة master
    var masterCsb = new SqlConnectionStringBuilder(connectionString)
    {
        InitialCatalog = "master"
    };

    await using var conn = new SqlConnection(masterCsb.ConnectionString);
    await conn.OpenAsync();

    // إنشاء القاعدة إن لم تكن موجودة
    var cmdText = $@"
IF DB_ID(@db) IS NULL
BEGIN
    DECLARE @sql nvarchar(max) = N'CREATE DATABASE [{targetDb}]';
    EXEC (@sql);
END;";
    await using var cmd = new SqlCommand(cmdText, conn);
    cmd.Parameters.AddWithValue("@db", targetDb);
    await cmd.ExecuteNonQueryAsync();

    // توثيق الاسم الفعلي
    logger.LogInformation("Ensured database exists: {Db}", targetDb);
}


static async Task EnsureGeoTablesExistAsync(string connectionString, string sqlFilePath, ILogger logger)
{
    // نتحقق هل Cities موجودة في قاعدة الاتصال الحالية
    if (await TableExistsAsync(connectionString, "dbo", "Cities"))
    {
        logger.LogInformation("Cities already exists. Skipping SQL file execution.");
        return;
    }

    // لو غير موجودة: نفّذ الملف بدُفعات GO داخل ترانزاكشن
    if (!File.Exists(sqlFilePath))
    {
        throw new FileNotFoundException($"Seed SQL file not found: {sqlFilePath}");
    }

    var sql = await File.ReadAllTextAsync(sqlFilePath);

    // (اختياري) تخلّص من USE لو يسبب تنفيذًا على قاعدة أخرى
    sql = Regex.Replace(sql, @"^\s*USE\s+\[.*?\]\s*;?\s*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);

    var batches = Regex.Split(sql, @"^\s*GO\s*;?\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

    await using var conn = new SqlConnection(connectionString);
    await conn.OpenAsync();

    // لأغراض التتبع: تأكدنا أننا على القاعدة الصحيحة
    using (var cmd = new SqlCommand("SELECT DB_NAME()", conn))
    {
        var dbName = (string)await cmd.ExecuteScalarAsync();
        logger.LogInformation("Executing geo SQL on database: {Db}", dbName);
    }

    await using var tx = conn.BeginTransaction(IsolationLevel.Serializable);
    try
    {
        foreach (var batch in batches)
        {
            var t = batch?.Trim();
            if (string.IsNullOrWhiteSpace(t)) continue;

            using var cmd = new SqlCommand(t, conn, tx) { CommandTimeout = 0 };
            await cmd.ExecuteNonQueryAsync();
        }

        await tx.CommitAsync();
        logger.LogInformation("Executed geo SQL file: {Path}", sqlFilePath);
    }
    catch (Exception ex)
    {
        await tx.RollbackAsync();
        logger.LogError(ex, "Failed executing geo SQL file: {Path}", sqlFilePath);
        throw; // مهم: نوقف التشغيل بدلاً من إكمال migrations بدون الجداول
    }

    // تحقّق بعد التنفيذ
    if (!await TableExistsAsync(connectionString, "dbo", "Cities"))
    {
        throw new InvalidOperationException("Geo SQL executed but dbo.Cities still not found. Check permissions/USE/schema.");
    }
}

static async Task<bool> TableExistsAsync(string connectionString, string schema, string table)
{
    const string q = @"
        SELECT 1
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE s.name = @schema AND t.name = @table;";
    await using var conn = new SqlConnection(connectionString);
    await conn.OpenAsync();
    using var cmd = new SqlCommand(q, conn);
    cmd.Parameters.AddWithValue("@schema", schema);
    cmd.Parameters.AddWithValue("@table", table);
    var res = await cmd.ExecuteScalarAsync();
    return res != null;
}
