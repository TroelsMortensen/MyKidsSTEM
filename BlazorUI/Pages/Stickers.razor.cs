using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Pages;

public partial class Stickers
{
    [Inject] private ProgressStore Progress { get; set; } = null!;
}
