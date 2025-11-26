using Microsoft.AspNetCore.Mvc.Rendering;

namespace App2.Models;
public static class FakeOptions
{

    public static readonly Dictionary<string, string> OptionsA = new()
    {
        { "1", "選項 1" },
        { "2", "選項 2" },
        { "3", "選項 3" }
    };

    public static readonly Dictionary<string, string> OptionsB = new()
    {
        { "1", "選項 A" },
        { "2", "選項 B" },
        { "3", "選項 C" }
    };

    public static void AddOptionA(string value, string text)
    {
        if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(text))
            return;

        // 若已存在則更新，否則新增
        OptionsA[value] = text;
    }

    public static void AddOptionB(string value, string text)
    {
        if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(text))
            return;

        // 若已存在則更新，否則新增
        OptionsB[value] = text;
    }
    public static List<SelectListItem> GetOptionsA()
    {
        return OptionsA.Select(kv => new SelectListItem
        {
            Value = kv.Key,
            Text = kv.Value
        }).ToList();
    }

    public static List<SelectListItem> GetOptionsB()
    {
        return OptionsB.Select(kv => new SelectListItem
        {
            Value = kv.Key,
            Text = kv.Value
        }).ToList();
    }
}
