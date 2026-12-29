using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorUI.Shared.Models;
using Microsoft.JSInterop;

namespace BlazorUI.Shared.Services;

/// <summary>Stars, stickers and the sound setting, kept in this browser's local storage only.</summary>
public sealed class ProgressStore(IJSRuntime js)
{
    public const int MaxStars = 3;
    private const string StorageKey = "mykidsstem.progress.v1";

    private ProgressData _data = new();

    public int StickerCount => int.Clamp(_data.Stickers, 0, StickerBook.All.Count);

    public bool Muted => _data.Muted;

    public int StarsFor(string gameId) => int.Clamp(_data.Stars.GetValueOrDefault(gameId), 0, MaxStars);

    public async Task LoadAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (json is null) return;
            _data = JsonSerializer.Deserialize(json, ProgressJson.Default.ProgressData) ?? new ProgressData();
            _data.Stars ??= [];
        }
        catch (Exception e) when (e is JsonException or JSException)
        {
            // Unreadable or blocked storage: start fresh rather than refuse to start.
            _data = new ProgressData();
        }
    }

    /// <summary>Records a finished game and returns the sticker it unlocked, or null when the book is full.</summary>
    public async Task<string?> RecordFinishAsync(string gameId)
    {
        _data.Stars[gameId] = int.Min(StarsFor(gameId) + 1, MaxStars);

        string? sticker = null;
        if (StickerCount < StickerBook.All.Count)
        {
            sticker = StickerBook.All[StickerCount];
            _data.Stickers = StickerCount + 1;
        }

        await SaveAsync();
        return sticker;
    }

    public async Task SetMutedAsync(bool muted)
    {
        _data.Muted = muted;
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_data, ProgressJson.Default.ProgressData);
            await js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
        }
        catch (JSException)
        {
            // Storage blocked or full: progress lasts until the page is closed.
        }
    }
}

public sealed class ProgressData
{
    public Dictionary<string, int> Stars { get; set; } = [];
    public int Stickers { get; set; }
    public bool Muted { get; set; }
}

// Source-generated so it survives trimming in the published build.
[JsonSerializable(typeof(ProgressData))]
internal sealed partial class ProgressJson : JsonSerializerContext;
