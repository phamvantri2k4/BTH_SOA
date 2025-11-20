using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Seed;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ReportingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ReportingConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await DataSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

RegisterWithServiceRegistry(app);

app.Run();

void RegisterWithServiceRegistry(WebApplication application)
{
    var registryBase = application.Configuration.GetSection("ServiceRegistry");
    var registryUrl = registryBase.GetValue<string>("Url") ?? "https://localhost:7032";
    var serviceName = registryBase.GetValue<string>("ServiceName") ?? "ReportingService";
    var preferredUrl = registryBase.GetValue<string>("PublicUrl");

    application.Lifetime.ApplicationStarted.Register(async () =>
    {
        var currentUrl = preferredUrl ?? application.Urls.FirstOrDefault() ?? "https://localhost:7105";

        using var client = new HttpClient();
        try
        {
            var payload = new { Name = serviceName, Url = currentUrl.TrimEnd('/') };
            await client.PostAsJsonAsync($"{registryUrl.TrimEnd('/')}/api/registry/register", payload);
            Console.WriteLine($"✅ {serviceName} registered to {registryUrl}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Không thể đăng ký {serviceName} lên Service Registry: {ex.Message}");
        }
    });
}
