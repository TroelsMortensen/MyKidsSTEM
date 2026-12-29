using Microsoft.AspNetCore.Components;

namespace BlazorUI.Shared.Components;

public partial class Mascot
{
    [Parameter] public Mood Mood { get; set; } = Mood.Happy;
}
