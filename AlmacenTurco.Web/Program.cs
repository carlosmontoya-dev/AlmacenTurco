using AlmacenTurco.Web;
using AlmacenTurco.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Cambia 7188 por el puerto HTTPS real de tu AlmacenTurco.API
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://api-almacenturco-montoya-afhxg9ewaja8ducc.brazilsouth-01.azurewebsites.net/") });
builder.Services.AddScoped<WebApiService>();

await builder.Build().RunAsync();
