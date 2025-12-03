using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace ReportingService.Helpers
{
    public static class ServiceRegistryHelper
    {
        private static readonly HttpClient client = new();
        private static readonly string RegistryUrl = "https://localhost:7032/api/registry";

        public static async Task<string?> FindServiceUrl(string serviceName, int retries = 5, int delayMs = 500)
        {
            for (int i = 0; i < retries; i++)
            {
                try
                {
                    var response = await client.GetAsync($"{RegistryUrl}/all");
                    if (!response.IsSuccessStatusCode)
                    {
                        await Task.Delay(delayMs);
                        continue;
                    }

                    var json = await response.Content.ReadAsStringAsync();
                    var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (dict != null && dict.TryGetValue(serviceName, out var url))
                    {
                        url = url.TrimEnd('/');
                        Console.WriteLine($"✅ Tìm thấy {serviceName}: {url}");
                        return url;
                    }

                    Console.WriteLine($"⚠️ Chưa tìm thấy {serviceName} trong registry. Thử lại... ({i + 1}/{retries})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Lỗi khi truy cập Registry: {ex.Message}");
                }

                await Task.Delay(delayMs);
            }

            Console.WriteLine($"❌ Không tìm thấy service {serviceName} sau {retries} lần.");
            return null;
        }
    }
}

