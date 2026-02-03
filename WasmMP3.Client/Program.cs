using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WasmMp3.Client.Services;
using WasmMp3.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//adicionar storage
builder.Services.AddScoped<StorageService>();
//adicionar DeviceService
builder.Services.AddScoped<DeviceService>();


await builder.Build().RunAsync();
