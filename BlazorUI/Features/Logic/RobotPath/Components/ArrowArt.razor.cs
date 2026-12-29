using Microsoft.AspNetCore.Components;

namespace BlazorUI.Features.Logic.RobotPath.Components;

public partial class ArrowArt
{
    /// <summary>Clockwise from pointing up.</summary>
    [Parameter] public int Degrees { get; set; }
}
