using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using App2.Models.Db;

namespace App2.Controllers;

public class TableViewerController : Controller
{
    private readonly MvcDbContext _db;

    public TableViewerController(MvcDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Get_Table(string? selectedTable)
    {
        // 所有 DbSet 名稱（資料表）
        var tableNames = _db.Model.GetEntityTypes()
            .Select(t => t.GetTableName())
            .Distinct()
            .OrderBy(n => n)
            .ToList();

        // 若有選擇資料表，動態查詢資料
        List<Dictionary<string, object>>? tableData = null;
        if (!string.IsNullOrEmpty(selectedTable))
        {
            var sql = $"SELECT * FROM [{selectedTable}]";
            using var cmd = _db.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = sql;
            _db.Database.OpenConnection();

            using var reader = cmd.ExecuteReader();
            tableData = new List<Dictionary<string, object>>();

            while (reader.Read())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }
                tableData.Add(row);
            }
        }

        ViewData["TableNames"] = tableNames;
        ViewData["SelectedTable"] = selectedTable;
        ViewData["TableData"] = tableData;

        return View();
    }
}