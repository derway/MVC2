using Microsoft.AspNetCore.Mvc.Rendering;

namespace App2.Models;
public static class FakeDropdown
{
    public static readonly List<SelectListItem> OptionsA =
    [
        new SelectListItem { Value = "1", Text = "選項 1" },
        new SelectListItem { Value = "2", Text = "選項 2" },
        new SelectListItem { Value = "3", Text = "選項 3" }
    ];
    public static readonly List<SelectListItem> OptionsB =
    [
        new SelectListItem { Value = "1", Text = "選項 A" },
        new SelectListItem { Value = "2", Text = "選項 B" },
        new SelectListItem { Value = "3", Text = "選項 C" }
    ];
    public static void AddOptionA(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        bool exists = OptionsA.Any(x => x.Text == text);
        if (!exists)
        {
            var nextValue = (OptionsA.Count + 1).ToString();
            OptionsA.Add(new SelectListItem { Value = nextValue, Text = text });
        }
    }

    public static void AddOptionB(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        bool exists = OptionsB.Any(x => x.Text == text);
        if (!exists)
        {
            var nextValue = (OptionsB.Count + 1).ToString();
            OptionsB.Add(new SelectListItem { Value = nextValue, Text = text });
        }
    }



}
