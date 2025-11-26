// Controllers/AccountController.cs
using Common;
using App2.Models.Db;
using App2.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.Logging;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace App2.Controllers;

public class AccountController : Controller
{
    private readonly MvcDbContext _context;
    private readonly ILogger<AccountController> _logger;
    private readonly IEmailService _emailService;


    public AccountController(MvcDbContext context, ILogger<AccountController> logger, IEmailService emailService)
    {
        _context = context;
        _logger = logger;
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        // 檢查 驗證碼
        string? sessionCode = HttpContext.Session.GetString("ValidateCode");
        string inputCode = model.ValidateCode.ToUpper();

        _logger.LogInformation("sessionCode: {sessionCode}", sessionCode);
        _logger.LogInformation("inputCode: {inputCode}", inputCode);
        if (inputCode != sessionCode)
        {
            ModelState.AddModelError("ValidateCode", "驗證碼錯誤");
            return View(model);
        }
        // 檢查 帳號/密碼
        string hashedPassword = ValidateHelper.ConvertToSha256(model.Password);

        var user = await _context.USER_INFOs
            .FirstOrDefaultAsync(u => u.USER_ID == model.UserId && u.PASSWORD == hashedPassword);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "帳號或密碼錯誤");
            return View(model);
        }

        // 更新 最後Login時間
        user.LAST_LOGIN = DateTime.Now;
        await _context.SaveChangesAsync();

        // 儲存 Session
        HttpContext.Session.SetString("UserId", user.USER_ID);
        HttpContext.Session.SetString("UserName", user.NAME);
        HttpContext.Session.SetString("hashedPassword", hashedPassword);
        
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [SupportedOSPlatform("windows")]
    public async Task<IActionResult> ValidateCode()
    {
        string code = ValidateHelper.CreateVerificationCode(5);
        HttpContext.Session.SetString("ValidateCode", code); // ✅ 儲存驗證碼供後續比對
        await HttpContext.Session.CommitAsync();             // ✅ 強制寫入 Session
        _logger.LogInformation("Set ValidateCode: {code}", code);

        byte[] imageBytes = ValidateHelper.GenerateValidateImage(code);
        return File(imageBytes, "image/jpeg");
    }
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }
    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        //
        try
        {
            await _emailService.SendMail(model.Email, "密碼重設", "這是一封測試信件");
            TempData["Message"] = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 已寄送密碼重設信件";
            return RedirectToAction("Login");

        }
        catch (Exception ex)
        {
            var message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 寄信失敗，請稍後再試";
            _logger.LogError(ex, message);
            TempData["Message"] = message;
            return View(model);

        }

    }
}