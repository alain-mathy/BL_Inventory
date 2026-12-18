using BL_Inventory.Client.Security;
using BL_Inventory.Client.Services;
using BL_Inventory.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, PersistentClientAuthenticationStateProvider>();

builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<IAddressService, ClientAddressService>();

builder.Services.AddScoped<IAuthService, ClientAuthService>();
builder.Services.AddScoped<IUserService, ClientUserService>();
builder.Services.AddScoped<IAssetService, ClientAssetService>();
builder.Services.AddScoped<IMaintenanceService, ClientMaintenanceService>();

await builder.Build().RunAsync();
