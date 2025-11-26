using Microsoft.AspNetCore.Mvc;

namespace App2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiTestController : Controller
{
    /* 
     * https://localhost:7000/api/apitest/GetUsers
    - 使用 [ApiController] 與 [Route("api/[controller]/[HttpGet_action]")] 建立 RESTful API。
    - 回傳 JSON 陣列，供前端 fetch 使用。
    */
    [HttpGet("GetUsers")]
    public IActionResult GetUsers()
    {
        var users = new List<object>
        {
            new { Id = 1, Name = "Alice", Email = "alice@example.com" },
            new { Id = 2, Name = "Bob", Email = "bob@example.com" },
            new { Id = 3, Name = "Charlie", Email = "charlie@example.com" }
        };

        return Ok(users);
    }
    /*
     * https://localhost:7000/api/apitest
    - 使用 [ApiController] 與 [Route("api/[controller]")] 建立 RESTful API。
    - 回傳 JSON 陣列，供前端 fetch 使用。
    */
    [HttpGet]
    public IActionResult Default()
    {
        var users = new List<object>
        {
            new { Id = 1, Name = "Alice", Email = "alice@example.com" },
            new { Id = 2, Name = "Bob", Email = "bob@example.com" },
            new { Id = 3, Name = "Charlie", Email = "charlie@example.com" }
        };

        return Ok(users);
    }

}