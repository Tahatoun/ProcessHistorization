using Microsoft.AspNetCore.Mvc;
using TestBackgroundServices.AsynchronousProcesses;
using TestBackgroundServices.AsynchronousProcesses.Impl;
using TestBackgroundServices.Enums;
using TestBackgroundServices.Services;
using TestBackgroundServices.SynchronousProcesses;
using TestBackgroundServices.SynchronousProcesses.impl;

namespace TestBackgroundServices.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IProcessScheduler _processScheduler ;

        public WeatherForecastController(ILogger<WeatherForecastController> logger,IProcessScheduler processScheduler)
        {
            _logger = logger;
            _processScheduler = processScheduler;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpPost("RateLoad")]
        [SynchronousProcess(ProcessType.SynchronousRateLoad)]
        public async Task<IActionResult> RateLoad()
        {
            // Ici, ton vrai traitement métier
            Console.WriteLine("I am exuciting");
            return Ok("Process launched successfully");
        }

        [HttpPost("StockLoad")]
        [SynchronousProcess(ProcessType.SynchronousStockLoad)]
        public async Task<IActionResult> StockLoad()
        {
            // Ici, ton vrai traitement métier
            Console.WriteLine("I am exuciting");
            return Ok("Process launched successfully");
        }

        [HttpPost("AsynchronousRateLoad")]
        [AsynchronousProcess(ProcessType.AsynchrounousStockLoad)]
        public async Task AsynchronousRateLoad()
        {
            // Ici, ton vrai traitement métier
            await Task.Delay(1000);
            Console.WriteLine("I am the asynchronous exuciting");
            //return Ok("Process launched successfully");
        }

        [HttpPost("AsynchronousRateLoad2")]
        public async Task<IActionResult> AsynchronousRateLoad2([FromBody] CalculationRequest calculationRequest)
        {
            await _processScheduler.ScheduleAsync("Test", calculationRequest);
            return Ok("Process launched successfully");
        }
    }
}
