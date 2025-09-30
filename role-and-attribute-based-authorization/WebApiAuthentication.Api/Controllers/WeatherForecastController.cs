using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiAuthentication.Api.Authorization;
using WebApiAuthentication.Authorization;

namespace WebApiAuthentication.Api.Controllers;

[ApiController]
//[Authorize(Roles = "Admin")]
[Authorize(Policy = AuthorizationPolicies.MustBeGoldSubscriptionAndBeOver21)]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }

    [HttpGet("{id}")]
    //[Authorize(Policy = PolicyMetadata.MustHaveCreatedWeatherForecast)]
    [MustHaveCreatedWeatherForecast]
    public WeatherForecast Get(string id)
    {
        // The id is only important for a custom authorization policy demo scenario
        return new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        };
    }

}
