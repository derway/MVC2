using App2.Models;
using App2.Models.Db;
using Microsoft.EntityFrameworkCore;

namespace App2.Models;

public class GlobalCache
{
    public int Version { get; private set; } = 0; 
    public DateTime LastUpdated { get; private set; }
    public List<Db.DEPARTMENT> DEPARTMENTs { get; private set; } = [];
    public List<Db.CATEGORY> CATEGORYs { get; private set; } = [];
    public List<Db.INVENTORY_METHOD> INVENTORY_METHODs { get; private set; } = [];
    public List<Db.STORE_CURRENT_TYPE> STORE_CURRENT_TYPEs { get; private set; } = [];
    public List<Db.STORE_LOCATION_TYPE> STORE_LOCATION_TYPEs { get; private set; } = [];
    private void TraceLog(string message)
    {
        Console.WriteLine($"[GlobalCache] {message}");
        // 可改為注入 ILogger 或寫入 log 檔
    }

    //public void Cache_All(GlobalCache globalCache)
    //{
    //    Cache_Departments(globalCache.DEPARTMENTs);
    //    Cache_Categories(globalCache.CATEGORYs);
    //}
    //public void Cache_Departments(IEnumerable<Db.DEPARTMENT> depts)
    //{
    //    DEPARTMENTs = [.. depts];
    //}
    //public void Cache_Categories(IEnumerable<Db.CATEGORY> categories)
    //{
    //    CATEGORYs = [.. categories];
    //}
    public void Load_All(Db.MvcDbContext _db)
    {
        var depts = _db.DEPARTMENTs
            .AsNoTracking()
            .OrderBy(d => d.ORDERNO)
            .ToList();
        var cats = _db.CATEGORies
            .AsNoTracking()
            .OrderBy(c => c.ORDERNO)
            .ToList();
        var invs = _db.INVENTORY_METHODs
            .AsNoTracking()
            .OrderBy(c => c.ORDERNO)
            .ToList();
        var sto_curr = _db.STORE_CURRENT_TYPEs
            .AsNoTracking()
            .OrderBy(c => c.ORDERNO)
            .ToList();
        var sto_loca = _db.STORE_LOCATION_TYPEs
            .AsNoTracking()
            .OrderBy(c => c.ORDERNO)
            .ToList();

        DEPARTMENTs = [.. depts];
        CATEGORYs = [.. cats];
        INVENTORY_METHODs = [.. invs];
        STORE_CURRENT_TYPEs = [.. sto_curr];
        STORE_LOCATION_TYPEs = [.. sto_loca];
    }
}
