using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ProductContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Lifetime.ApplicationStarted.Register(async () =>
{
    var registryUrl = "https://localhost:7032/api/registry/register"; // ServiceRegistry
    var serviceName = "ProductService";
    var currentUrl = app.Urls.FirstOrDefault() ?? "https://localhost:7063";

    using var client = new HttpClient();
    await client.PostAsJsonAsync(registryUrl, new { Name = serviceName, Url = $"{currentUrl}/api" });

    Console.WriteLine($"✅ {serviceName} registered to {registryUrl}");
});

app.Run();
