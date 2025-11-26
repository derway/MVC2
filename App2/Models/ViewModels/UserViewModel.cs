
using App2.Models.Db;

namespace App2.Models.ViewModels;
public class UserViewModel
{
    public List<USER_INFO> Users { get; set; } = new();

    // 可選：加入選取狀態、搜尋條件、分頁等
    public int? SelectedUserId { get; set; }
    public string? SearchKeyword { get; set; }
}