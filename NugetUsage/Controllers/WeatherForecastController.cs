using Krittakan.NugetPrivate;
using Microsoft.AspNetCore.Mvc;

namespace NugetUsage.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "Get")]
        public string Get()
        {
            return HumanizeHelper.HumanizeNumber(123456789);
        }
    }
}
