using WebApp.DataAccess;
using WebApp.Events;
using WebApp.Models;
using Wolverine;

namespace WebApp.Handlers;

public class WeatherCreateHandler(AppDbContext db, IMessageBus bus)
{
    public async Task<Weather> Handle(Weather weather)
    {
        await db.Weathers.AddAsync(weather);
        // await db.SaveChangesAsync();
        await bus.PublishAsync(new WeatherCreated(weather.Id, DateTime.Now));
        return weather;
    }
}
