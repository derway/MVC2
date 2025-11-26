using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace JWT2.Controllers
{

    public class AccountController : Controller
    {
        private readonly JwtService _jwtService;

        public AccountController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View(); // 顯示登入頁面
        }

        [AllowAnonymous]
        [HttpPost("api/login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (ModelState.IsValid && request.Username == "admin" && request.Password == "123")
            {
                var token = _jwtService.GenerateToken(request.Username, "Admin");

                // 登入成功 → 在這裡寫入 Cookie
                Response.Cookies.Append("AuthToken", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                });

                return Ok(new { Success = true });
            }

            return Unauthorized(new { Success = false, Error = "帳號或密碼錯誤" });
        }

        [HttpPost("api/logout")]
        public IActionResult Logout()
        {
            // 刪除 Cookie
            Response.Cookies.Delete("AuthToken");

            // 登出後直接導向 /Home/Index
            return RedirectToAction("Index", "Home");

        }

    }
}
