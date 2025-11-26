using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WEBAPI.Models;
using WEBAPI.Helpers;

namespace WEBAPI.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] Models.LoginRequest request)
        {
            if (request.Username?.ToLower() == "admin" && request.Password == "1234")
            {
                var token = _jwtService.GenerateToken(request.Username, "Admin");
                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Data = token,
                    TraceId = TraceContext.GetTraceId(HttpContext),
                    //TraceId = HttpContext.Items["TraceId"]?.ToString() ?? Guid.NewGuid().ToString()
                });
            }

            return Unauthorized(new ApiResponse<string>
            {
                Success = false,
                Error = "帳號或密碼錯誤",
                TraceId = TraceContext.GetTraceId(HttpContext),
                //TraceId = HttpContext.Items["TraceId"]?.ToString() ?? Guid.NewGuid().ToString()

            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Hello()
        {
            var username = User.Identity?.Name;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            return Ok($"Hello {username}, your role is {role}.");
        }
    }
}
