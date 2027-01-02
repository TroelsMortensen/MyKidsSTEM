using BlazorUI.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorUI.Pages;

public partial class Home
{
    private const string Greeting = "Hej! Hvad vil du lege?";

    [Inject] private ProgressStore Progress { get; set; } = null!;
    [Inject] private AudioService Audio { get; set; } = null!;

    private Task SayHelloAsync() => Audio.SpeakAsync(Greeting);
}
