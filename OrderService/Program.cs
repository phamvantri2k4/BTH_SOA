using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// 🔧 Khi khởi động, tự động đăng ký vào Service Registry
app.Lifetime.ApplicationStarted.Register(async () =>
{
    var registryConfig = app.Configuration.GetSection("ServiceRegistry");
    var registryUrl = registryConfig.GetValue<string>("Url") ?? "https://localhost:7032";
    var serviceName = registryConfig.GetValue<string>("ServiceName") ?? "OrderService";
    var preferredUrl = registryConfig.GetValue<string>("PublicUrl");
    var currentUrl = preferredUrl ?? app.Urls.FirstOrDefault() ?? "https://localhost:7151";

    using var client = new HttpClient();
    try
    {
        await client.PostAsJsonAsync($"{registryUrl.TrimEnd('/')}/api/registry/register", 
            new { Name = serviceName, Url = currentUrl.TrimEnd('/') });
        Console.WriteLine($"✅ {serviceName} registered to {registryUrl}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Không thể đăng ký {serviceName}: {ex.Message}");
    }
});

app.Run();
