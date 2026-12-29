using BlazorUI.Features.Logic.TrafficJam.Models;
using BlazorUI.Shared.Components;
using BlazorUI.Shared.Services;

namespace BlazorUI.Features.Logic.TrafficJam;

/// <summary>Slide the cars out of the way for the fire engine. No move is wrong, so the hint comes after many moves instead.</summary>
public partial class TrafficJamPage
{
    private const int Square = 100;
    private const int Exit = 70;
    private const int TapDistance = 12;
    private const int MovesBeforeHint = 8;

    private static readonly string[] Colours = ["#ffc91f", "#45b94f", "#3f8fe8", "#b07cf0", "#ff9436"];

    private CarPark _park = null!;
    private Car? _held;
    private Car? _next; // the hint
    private DrawPoint _grabbed;
    private int _slide; // how far the held car has been pulled
    private (int Back, int Forward) _room;
    private int _moves;
    private bool _leaving;
    private int _play;

    protected override string GameId => "logic/traffic-jam";

    public override int TotalRounds => CarPark.Count;

    protected override void SetupRound()
    {
        _play++;
        _park = new CarPark(Round);
        _held = _next = null;
        _slide = _moves = 0;
        _leaving = false;
        Prompt = "Brandbilen skal ud! Skub de andre biler væk.";
    }

    private (int X, int Y) Position(Car car)
    {
        var slide = car == _held ? _slide : _leaving && car == _park.Engine ? 3 * Square : 0;
        return (car.Column * Square + (car.Horizontal ? slide : 0), car.Row * Square + (car.Horizontal ? 0 : slide));
    }

    private string Colour(Car car) => car == _park.Engine ? "#e8434f" : Colours[(car.Id - 'A') % Colours.Length];

    private string CarClass(Car car) => car == _held ? "car held" : car == _next && !Locked ? "car next" : _leaving ? "car leaving" : "car";

    private async Task DriveAsync(DrawEvent draw)
    {
        if (Locked || _leaving) return;
        switch (draw.Phase)
        {
            case DrawPhase.Start:
                _held = _park.CarAt((int)double.Floor(draw.Point.Y / Square), (int)double.Floor(draw.Point.X / Square));
                _grabbed = draw.Point;
                _slide = 0;
                if (_held is not null) _room = _park.Room(_held);
                break;

            case DrawPhase.Move when _held is not null:
                var pulled = _held.Horizontal ? draw.Point.X - _grabbed.X : draw.Point.Y - _grabbed.Y;
                _slide = int.Clamp((int)double.Round(pulled), -_room.Back * Square, _room.Forward * Square);
                break;

            case DrawPhase.End when _held is not null:
                await ParkAsync(_held);
                break;
        }
    }

    private async Task ParkAsync(Car car)
    {
        // A tap drives as far as the car can go, so that dragging is not needed.
        var squares = int.Abs(_slide) >= TapDistance ? (int)double.Round(_slide / (double)Square)
            : _room.Forward > 0 ? _room.Forward : -_room.Back;
        _held = null;
        _slide = 0;
        if (squares == 0) return;

        car.At += squares;
        _moves++;
        _next = _moves >= MovesBeforeHint ? _park.NextCar() : null;
        await Audio.PlayAsync(Sound.Drop);
        if (!_park.IsOut) return;

        _leaving = true;
        StateHasChanged();
        await PauseAsync(500);
        if (!Lifetime.IsCancellationRequested) await CorrectAsync("Dyt, dyt! Brandbilen kom ud!");
    }
}
