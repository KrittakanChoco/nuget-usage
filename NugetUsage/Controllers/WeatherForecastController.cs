using Krittakan.NugetPublic;
using Microsoft.AspNetCore.Mvc;

namespace NugetUsage.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
        }

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "Get")]
        public string Get()
        {
            Product product = new Product
            {
                Id = 101,
                Name = "Laptop",
                Price = 1200.50m
            };

            return JsonHelper.ToJson(product);
        }
    }
}
