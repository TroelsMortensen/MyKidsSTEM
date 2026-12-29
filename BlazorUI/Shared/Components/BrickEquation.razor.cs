using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace BlazorUI.Shared.Components;

/// <summary>
/// A brick sum with one missing part that the child builds. Exactly one of <see cref="Left"/>,
/// <see cref="Middle"/> and <see cref="Result"/> must be null. Give it a <c>@key</c> per round.
/// </summary>
public partial class BrickEquation
{
    private const string BuildColour = "#35c46a";
    private const int MaxBricks = 10;

    private int _built;

    [Inject] private AudioService Audio { get; set; } = null!;

    [Parameter, EditorRequired] public string Operator { get; set; } = "+";
    [Parameter] public int? Left { get; set; }
    [Parameter] public int? Middle { get; set; }
    [Parameter] public int? Result { get; set; }

    /// <summary>The number of bricks to build; outlined when <see cref="Hint"/> is on.</summary>
    [Parameter, EditorRequired] public int Answer { get; set; }

    [Parameter] public bool Hint { get; set; }
    [Parameter] public string? BuildClass { get; set; }
    [Parameter] public bool Disabled { get; set; }
    [Parameter] public EventCallback<int> OnAnswer { get; set; }

    private async Task AddAsync(DropResult _)
    {
        if (Disabled || _built >= MaxBricks) return;
        _built++;
        await Audio.PlayAsync(Sound.Drop);
    }

    private async Task RemoveAsync()
    {
        if (Disabled || _built == 0) return;
        _built--;
        await Audio.PlayAsync(Sound.Pop);
    }

    private Task AnswerAsync() => Disabled ? Task.CompletedTask : OnAnswer.InvokeAsync(_built);

    private RenderFragment Part(int? value, string colour, int fadeTop) => builder =>
    {
        builder.OpenComponent<BrickPart>(0);
        builder.AddComponentParameter(1, nameof(BrickPart.Value), value ?? _built);
        builder.AddComponentParameter(2, nameof(BrickPart.Colour), value is null ? BuildColour : colour);
        builder.AddComponentParameter(3, nameof(BrickPart.FadeTop), fadeTop);
        builder.AddComponentParameter(4, nameof(BrickPart.Building), value is null);
        builder.AddComponentParameter(5, nameof(BrickPart.Outline), value is null && Hint ? Answer : 0);
        builder.AddComponentParameter(6, nameof(BrickPart.StateClass), value is null ? BuildClass : null);
        builder.AddComponentParameter(7, nameof(BrickPart.OnRemove), EventCallback.Factory.Create(this, RemoveAsync));
        builder.CloseComponent();
    };
}
