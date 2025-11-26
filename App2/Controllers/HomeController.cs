using App2.Models;
using App2.Models.Db;
using App2.Models.ViewModels;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Diagnostics;

namespace App2.Controllers;

public class HomeController : Controller
{

    private readonly ILogger<HomeController> _logger;
    private readonly IConfiguration _config;
    private readonly MvcDbContext _db;
    private readonly GlobalCache _globalcache;
    private readonly string _conn;

    public HomeController(ILogger<HomeController> logger, IConfiguration config, GlobalCache globalcache, MvcDbContext db)
    {
        _db = db;
        _globalcache = globalcache;
        _logger = logger;
        _config = config;
        _conn = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public IActionResult indexJS() {  return View(); }
    public IActionResult apiHelper() {  return View(); }
    public IActionResult ApiTest_getUsers() {  return View(); }
    public IActionResult ApiTest() {  return View(); }

    [HttpGet]
    public IActionResult Option()
    {
        var model = new OptionViewModel();
        return View(model);
    }

    [HttpPost]
    public IActionResult Option(OptionViewModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.NewOptionAValue) && !string.IsNullOrWhiteSpace(model.NewOptionAText))
        {
            FakeOptions.AddOptionA(model.NewOptionAValue, model.NewOptionAText);
        }

        if (!string.IsNullOrWhiteSpace(model.NewOptionBValue) && !string.IsNullOrWhiteSpace(model.NewOptionBText))
        {
            FakeOptions.AddOptionB(model.NewOptionBValue, model.NewOptionBText);
        }

        // 如果 ModelState 存在
        // if (ModelState.IsValid)

        // ✅ 清除 ModelState，讓 Razor 使用更新後的值 (model)
        ModelState.Clear();

        // 清空新增欄位
        model.NewOptionAValue = string.Empty;
        model.NewOptionAText = string.Empty;
        model.NewOptionBValue = string.Empty;
        model.NewOptionBText = string.Empty;

        // 重新載入選項
        model.OptionsA = FakeOptions.GetOptionsA();
        model.OptionsB = FakeOptions.GetOptionsB();

        TempData["time"] = DateTime.Now;


        return View("Option", model);
    }


    [HttpGet]
    public IActionResult Dropdown()
    {
        var model = new DropdownViewModel();
        return View(model);
    }

    [HttpPost]
    public IActionResult Dropdown(DropdownViewModel model)
    {

        if (!string.IsNullOrWhiteSpace(model.NewOptionA))
        {
            FakeDropdown.AddOptionA(model.NewOptionA);
        }

        if (!string.IsNullOrWhiteSpace(model.NewOptionB))
        {
            FakeDropdown.AddOptionB(model.NewOptionB);
        }

        // ✅ 清除 ModelState，讓 Razor 使用更新後的值 (model)
        ModelState.Clear();

        // 清空新增欄位
        model.NewOptionA = string.Empty;
        model.NewOptionB = string.Empty;

        // 重新載入選項
        model.OptionsA = FakeDropdown.OptionsA;
        model.OptionsB = FakeDropdown.OptionsB;

        return View(model);
    }



    [HttpPost]
    public IActionResult UpdateCache()
    {
        TempData["Updated"] = $"Updated ({DateTime.Now:yyyy-MM-dd HH:mm:ss})";
        _logger.LogInformation("UpdateCache");
        _globalcache.Load_All(_db);

        return RedirectToAction("Cache", "Home");
    }

    [HttpPost]
    public IActionResult UpdateCache_AJAX()
    {
        TempData["Updated"] = $"Updated ({DateTime.Now:yyyy-MM-dd HH:mm:ss})";
        _logger.LogInformation("UpdateCache_AJAX");
        _globalcache.Load_All(_db);

        return Json(new
        {
            success = true,
            message = "快取已更新",
            updatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });
    }

    [HttpGet]
    public IActionResult Cache()
    {
        ViewData["Updated"] = TempData["Updated"];
        return View(_globalcache);
    }

    public IActionResult Partial_fetch()
    {
        var depts = _db.DEPARTMENTs.AsNoTracking().ToList();
        return PartialView("DepartmentDropdown", depts);
    }
    public IActionResult Partial()
    {

        return View(_globalcache);
    }

    public IActionResult GetReport()
    {
        using var conn = new SqlConnection(_conn); // 每次使用時建立連線
        using var multi = conn.QueryMultiple("EXEC GetReport_Total");

        // 取得 PIVOT 結果資料
        var rows = multi.Read<dynamic>()
            .Select(r => (IDictionary<string, object>)r)
            .ToList();

        ViewBag.Report = rows;

        return View("GetReport");
    }

    public IActionResult UserRawSql()
    {
        string sql = "SELECT * FROM USER_INFO ORDER BY USER_ID";

        var users = _db.USER_INFOs
            .FromSqlRaw(sql)
            .AsNoTracking()
            .ToList();

        var vm = new UserViewModel
        {
            Users = users
        };

        return View("Users", vm);
    }

    public IActionResult UserAdoNet()
    {
        var users = new List<USER_INFO>();
        string sql = "SELECT * FROM USER_INFO ORDER BY USER_ID";
        using var conn = new SqlConnection(_conn); // 每次使用時建立連線
        using var cmd = new SqlCommand(sql, conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new USER_INFO
            {   // 因為 SqlDataReader 是 forward-only、read-only 的資料流（stream），它不會自動將資料對應到物件屬性。
                // 需要手動加入欄位，使用正確的型別轉換方法
                USER_ID = reader.GetString(reader.GetOrdinal("USER_ID")),
                NAME = reader.GetString(reader.GetOrdinal("NAME")),
                EMAIL = reader.GetString(reader.GetOrdinal("EMAIL")),
                STATUS = reader.GetInt32(reader.GetOrdinal("STATUS")),
            });
        }

        var vm = new UserViewModel
        {
            Users = users
        };

        return View("Users", vm);
    }
    public IActionResult UserDapper()
    {
        using var conn = new SqlConnection(_conn); // 每次使用時建立連線
        string sql = "SELECT * FROM USER_INFO ORDER BY USER_ID";
        var users = conn.Query<USER_INFO>(sql).ToList();
        var vm = new UserViewModel
        {
            // 使用 IL Emit 快速 mapping, 速度接近 ADO.NET
            Users = users
        };

        return View("Users", vm);
    }


    public IActionResult Users_LINQ()
    {
        var users = _db.USER_INFOs
            .AsNoTracking()
            .OrderBy(u => u.USER_ID) // 假設有 USER_ID 欄位
            .ToList();

        var vm = new UserViewModel
        {
            Users = users
        };

        return View("Users", vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        var userName = HttpContext.Session.GetString("UserName");
        var hashedPassword = HttpContext.Session.GetString("hashedPassword");

        ViewData["UserId"] = userId;
        ViewData["UserName"] = userName;
        ViewData["hashedPassword"] = hashedPassword;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
