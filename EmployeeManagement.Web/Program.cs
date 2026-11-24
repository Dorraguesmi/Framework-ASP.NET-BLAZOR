using EmployeeManagement.Web;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Services HttpClient vers l'API (port de ton projet web api)
builder.Services.AddHttpClient<IEmployeeService, EmployeeService>(client =>
{
  client.BaseAddress = new Uri("http://localhost:5150/");
});
builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(client =>
{
  client.BaseAddress = new Uri("http://localhost:5150/");
});

await builder.Build().RunAsync();