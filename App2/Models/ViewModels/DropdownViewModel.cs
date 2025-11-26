using Microsoft.AspNetCore.Mvc.Rendering;

namespace App2.Models.ViewModels;

public class DropdownViewModel
{
    public string SelectedOptionA { get; set; } = string.Empty;
    public string SelectedOptionB { get; set; } = string.Empty;

    public List<SelectListItem> OptionsA { get; set; }
    public List<SelectListItem> OptionsB { get; set; }

    public string NewOptionA { get; set; } = string.Empty;
    public string NewOptionB { get; set; } = string.Empty;

    public DropdownViewModel()
    {
        OptionsA = FakeDropdown.OptionsA;
        OptionsB = FakeDropdown.OptionsB;
    }
    public string SelectedOptionAText =>
    OptionsA?.FirstOrDefault(x => x.Value == SelectedOptionA)?.Text ?? "(未選擇)";
    public string SelectedOptionBText =>
    OptionsB?.FirstOrDefault(x => x.Value == SelectedOptionB)?.Text ?? "(未選擇)";
}