using App2.Models;
using App2.Models.Db;
using Common;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Serilog;
using Serilog.Events;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 搭配 ILogger
builder.Logging.AddSimpleConsole(options =>
{
    options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
    options.IncludeScopes = false;
});

// Serilog.AspNetCore
var level = LogEventLevel.Debug;
//var level = LogEventLevel.Information;
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Is(level)
    .WriteTo.Console(outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("/temp/Logs/MVC2_App2-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

// 使用 Serilog 作為 Logging Provider , 會取代 builder.Logging.AddSimpleConsole
//builder.Host.UseSerilog();

// GlobalCache
builder.Services.AddSingleton<GlobalCache>();

// AddDbContext
builder.Services.AddDbContext<MvcDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 設定 session cookie 行為、安全、逾時時間
builder.Services.AddSession(options =>
{
    //
    options.IdleTimeout = TimeSpan.FromMinutes(3); // 逾時時間
    options.Cookie.HttpOnly = true;                 // 防止 JS 存取
    options.Cookie.IsEssential = true;              // GDPR 必要 Cookie
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // http 或 https
});

// 讓非 Controller 類別（如 Service、Middleware）也能存取 HttpContext , HttpContext.Session
builder.Services.AddHttpContextAccessor();

// 註冊身份驗證服務
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Authorize/Login";
        options.LogoutPath = "/Authorize/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(1);
        options.SlidingExpiration = true;
    });

// keys
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"C:\temp\keys"))
    .SetApplicationName("App2"); // 多機部署時必須一致

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".AspNet.SharedAuth"; // 所有 App 使用相同 Cookie 名稱
    options.Cookie.Path = "/";
    options.Cookie.Domain = ".yourdomain.com";  // 所有 App 使用相同網域
#if DEBUG
    options.Cookie.SecurePolicy = CookieSecurePolicy.None; // 允許http
#else
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
#endif
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// EmailService
builder.Services.AddScoped<IEmailService, EmailService>();



var app = builder.Build();


// 載入全域變數
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MvcDbContext>();
    var cache = scope.ServiceProvider.GetRequiredService<GlobalCache>();
    cache.Load_All(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 5. Session（需在 Routing 後、Authorization 前）
app.UseSession();

app.UseAuthentication(); //必須在 UseAuthorization 之前
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
