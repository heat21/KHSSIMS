
using BlazorBootstrap;
using Blazored.LocalStorage;
using DAV.Client;
using DAV.Client.Extensions;
using DAV.Client.Helpers;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Win32;
using Syncfusion.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddBlazorBootstrap();

builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddAuthorizationCore();
builder.Services.AddLocalization();

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddSyncfusionBlazor();

builder.Services.AddScoped<TokenRefreshService>();

//await builder.Build().RunAsync();
var host = builder.Build();

var tokenRefreshService = host.Services.GetRequiredService<TokenRefreshService>();
tokenRefreshService.Start();

await host.SetDefaultCulture();
await host.RunAsync();
