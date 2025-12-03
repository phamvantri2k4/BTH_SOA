using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ProductWebApp.Helpers
{
    public static class RegistryHelper
    {
        private static readonly HttpClient client = new();

        public static async Task<string?> FindUrl(string serviceName, string? registryBaseUrl = null, int retries = 5, int delayMs = 500)
        {
            var registryUrl = registryBaseUrl ?? "https://localhost:7032";
            registryUrl = $"{registryUrl.TrimEnd('/')}/api/registry/all";

            for (int i = 0; i < retries; i++)
            {
                try
                {
                    var json = await client.GetStringAsync(registryUrl);
                    var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                    if (dict != null && dict.TryGetValue(serviceName, out var url))
                    {
                        url = url.TrimEnd('/');
                        Console.WriteLine($"✅ Tìm thấy {serviceName}: {url}");
                        return url;
                    }

                    Console.WriteLine($"⚠️ Chưa tìm thấy {serviceName} trong registry. Thử lại...");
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
