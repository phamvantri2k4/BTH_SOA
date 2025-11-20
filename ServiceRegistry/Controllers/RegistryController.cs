    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class RegistryController : ControllerBase
    {
        private static readonly Dictionary<string, string> _services = new();

        [HttpPost("register")]
        public IActionResult Register([FromBody] ServiceInfo info)
        {
            _services[info.Name] = info.Url;
            Console.WriteLine($"✅ Registered: {info.Name} → {info.Url}");
            return Ok();
        }

        [HttpGet("all")]
        public IActionResult GetAll() => Ok(_services);

        [HttpGet("find/{serviceName}")]
        public IActionResult Find(string serviceName)
        {
            if (_services.TryGetValue(serviceName, out var url))
                return Ok(new { url });

            return NotFound(new { message = $"❌ Không tìm thấy {serviceName} trong Service Registry!" });
        }

        public class ServiceInfo
        {
            public string Name { get; set; } = string.Empty;
            public string Url { get; set; } = string.Empty;
        }
    }
