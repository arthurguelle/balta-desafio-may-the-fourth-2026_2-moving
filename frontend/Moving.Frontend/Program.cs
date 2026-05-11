using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Moving.Frontend;
using Moving.Frontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5080/";
builder.Services.AddScoped(_ => new HttpClient
{
	BaseAddress = new Uri(apiBaseUrl),
	Timeout = TimeSpan.FromSeconds(8)
});
builder.Services.AddScoped<InventoryApiClient>();

await builder.Build().RunAsync();
