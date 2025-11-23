using Aqarat.Web.Controllers;
using Microsoft.AspNetCore.Localization;
using Aqarat.Web.Core;
using Aqarat.Web.Helpers;
using Aqarat.Web.Services.Implementations;
using Aqarat.Web.Services.Interfaces;
using Aqarat.Web.Services.Sessions;
using AspNetCore.Localizer.Json.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Localization;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);

// 1. Read API base URL from appsettings.json (ApiSettings:BaseUrl)
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];
builder.Services
.AddLocalization();
builder.Services
.AddDistributedMemoryCache();
builder.Services
.AddSingleton<LocalizationMiddleware>();
builder.Services
.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
// 2. Enable localization and specify the resource folder
builder.Services
    .AddCustomAuthorizationPolicies();

// 3. Register centralized API services
builder.Services.AddScoped<IAppService, AppService>();
builder.Services.AddScoped<IBaseApiService, BaseApiService>();
builder.Services.AddScoped<IApiAccountService, ApiAccountService>();
builder.Services.AddScoped<IApiDashboardService, ApiDashboardService>();
builder.Services.AddScoped<IApiHomepageService, ApiHomepageService>();
builder.Services.AddScoped<IApiPropertyService, PropertyApiService>();
builder.Services.AddScoped<IApiPropertyRequestService, ApiPropertyRequestService>();
builder.Services.AddScoped<IApiAdvertisementService, ApiAdvertisementService>();
builder.Services.AddScoped<IApiPolicyService, PolicyApiService>();
builder.Services.AddScoped<IApiNafathService, ApiNafathService>();
//Sessions
builder.Services.AddSingleton<RegistrationSessionManager>();
builder.Services.AddSingleton<AuthSessionManager>();
builder.Services.AddSingleton<AddPropertySessionManager>();


builder.Services.AddHttpClient(); // used generically via IHttpClientFactory
builder.Services.AddHttpContextAccessor();

// 4. Add MVC support with view and data annotation localization
builder.Services.AddControllersWithViews()
    .AddViewLocalization();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});



builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {

        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = ctx =>
        {
            var returnUrl = ctx.Request.Path + ctx.Request.QueryString;
            var loginUrl = $"{options.LoginPath}"
                         + $"?returnUrl={Uri.EscapeDataString(returnUrl)}"
                         + $"&showLoginMessage=true";
            ctx.Response.Redirect(loginUrl);
            return Task.CompletedTask;
        };
    });

var app = builder.Build();

// 5. Configure supported cultures (Arabic and English)
var supportedCultures = new List<CultureInfo>
{
    new CultureInfo("ar-SA"),
    new CultureInfo("En-US"),
};
var options = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(CultureInfo.CurrentCulture),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};
app.UseRequestLocalization(options);
app.UseMiddleware<LocalizationMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// 8. Define default controller route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();