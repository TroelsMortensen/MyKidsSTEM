using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorUI;
using BlazorUI.Shared.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<ProgressStore>();
builder.Services.AddSingleton<AudioService>();

var host = builder.Build();

// Load saved progress first, so the very first render already shows the right stars.
var progress = host.Services.GetRequiredService<ProgressStore>();
await progress.LoadAsync();
await host.Services.GetRequiredService<AudioService>().InitializeAsync(progress.Muted);

await host.RunAsync();
