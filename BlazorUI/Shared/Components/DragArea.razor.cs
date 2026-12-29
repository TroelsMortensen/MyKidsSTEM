using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorUI.Shared.Components;

public readonly record struct DropResult(string Item, string Target);

/// <summary>
/// Makes its content draggable. Mark items with <c>data-drag</c> and targets with <c>data-drop</c>; see js/drag.js.
/// Give it a <c>@key</c> per round so no half-finished drag survives into the next one.
/// </summary>
public partial class DragArea : IAsyncDisposable
{
    private ElementReference _root;
    private IJSObjectReference? _handle;
    private DotNetObjectReference<DragArea>? _self;
    private bool _disposed;

    [Inject] private IJSRuntime Js { get; set; } = null!;

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public EventCallback<DropResult> OnDrop { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) return;
        var module = await Js.InvokeAsync<IJSObjectReference>("import", "./js/drag.js");
        if (_disposed) return;
        _self = DotNetObjectReference.Create(this);
        _handle = await module.InvokeAsync<IJSObjectReference>("attach", _root, _self);
        if (_disposed) await DetachAsync();
    }

    [JSInvokable]
    public Task HandleDrop(string item, string target) =>
        _disposed ? Task.CompletedTask : OnDrop.InvokeAsync(new DropResult(item, target));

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
