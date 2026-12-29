using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorUI.Shared.Components;

public enum DrawPhase { Start, Move, End }

/// <summary>A point in the surface's viewBox units.</summary>
public readonly record struct DrawPoint(double X, double Y)
{
    /// <summary>Evenly spaced points from here to there, so a fast finger cannot skip anything.</summary>
    public IEnumerable<DrawPoint> StepsTo(DrawPoint end, double spacing)
    {
        var steps = int.Max(1, (int)double.Ceiling(DistanceTo(end) / spacing));
        for (var i = 1; i <= steps; i++)
            yield return new DrawPoint(X + (end.X - X) * i / steps, Y + (end.Y - Y) * i / steps);
    }

    public double DistanceTo(DrawPoint other) => double.Hypot(X - other.X, Y - other.Y);

    /// <summary>"x,y" for SVG. Always with decimal points: a Danish browser would otherwise write commas.</summary>
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{X:0.##},{Y:0.##}");
}

public readonly record struct DrawEvent(DrawPoint Point, DrawPhase Phase);

/// <summary>An SVG that reports a finger moving over it; see js/draw.js. Its content is ordinary SVG.</summary>
public partial class DrawSurface : IAsyncDisposable
{
    private ElementReference _root;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<DrawSurface>? _self;
    private bool _disposed;

    [Inject] private IJSRuntime Js { get; set; } = null!;

    [Parameter, EditorRequired] public int Width { get; set; }
    [Parameter, EditorRequired] public int Height { get; set; }
    [Parameter] public string? Class { get; set; }
    [Parameter] public string? Label { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public EventCallback<DrawEvent> OnDraw { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        var module = await Js.InvokeAsync<IJSObjectReference>("import", "./js/draw.js");
        if (_disposed) return;
        _self = DotNetObjectReference.Create(this);
        _handle = await module.InvokeAsync<IJSObjectReference>("attach", _root, _self);
        if (_disposed) await DetachAsync();
    }

    [JSInvokable]
    public Task HandlePoint(double x, double y, string phase) => _disposed
        ? Task.CompletedTask
        : OnDraw.InvokeAsync(new DrawEvent(new DrawPoint(x, y), Enum.Parse<DrawPhase>(phase, ignoreCase: true)));

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        await DetachAsync();
        GC.SuppressFinalize(this);
    }

    private async Task DetachAsync()
    {
        if (_handle is { } handle)
        {
            _handle = null;
            await handle.InvokeVoidAsync("detach");
            await handle.DisposeAsync();
        }

        _self?.Dispose();
        _self = null;
    }
}
