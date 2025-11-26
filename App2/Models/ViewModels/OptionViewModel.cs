using Microsoft.AspNetCore.Mvc.Rendering;

namespace App2.Models.ViewModels;

public class OptionViewModel
{
    public string SelectedOptionA { get; set; } = string.Empty;
    public string SelectedOptionB { get; set; } = string.Empty;

    public string NewOptionAValue { get; set; } = string.Empty;
    public string NewOptionAText { get; set; } = string.Empty;

    public string NewOptionBValue { get; set; } = string.Empty;
    public string NewOptionBText { get; set; } = string.Empty;

    public List<SelectListItem> OptionsA { get; set; }
    public List<SelectListItem> OptionsB { get; set; }

    public OptionViewModel()
    {
        OptionsA = FakeOptions.OptionsA
            .Select(kvp => new SelectListItem { Value = kvp.Key, Text = kvp.Value })
            .ToList();

        OptionsB = FakeOptions.OptionsB
            .Select(kvp => new SelectListItem { Value = kvp.Key, Text = kvp.Value })
            .ToList();
    }

    public string? SelectedOptionAText => FakeOptions.OptionsA.TryGetValue(SelectedOptionA, out var textA) ? textA : null;
    public string? SelectedOptionBText => FakeOptions.OptionsB.TryGetValue(SelectedOptionB, out var textB) ? textB : null;
}
