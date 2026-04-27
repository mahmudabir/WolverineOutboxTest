using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.DataAccess;
using WebApp.Models;
using Wolverine;

namespace WebApp.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController(AppDbContext db, IMessageBus bus) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken = default)
    {
        var data= await db.Weathers.ToListAsync(cancellationToken: cancellationToken);
        return Ok(data);
    }
    
    [HttpPost]
    public async Task<IActionResult> Post(Weather weather)
    {
        var result = await bus.InvokeAsync<Weather>(weather);
        return Ok(result);
    }
}
