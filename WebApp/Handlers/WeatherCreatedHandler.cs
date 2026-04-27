using WebApp.Events;

namespace WebApp.Handlers;

public class WeatherCreatedHandler(ILogger<WeatherCreatedHandler> logger)
{
    public async Task Handle(WeatherCreated @event)
    {
        logger.LogInformation("Received WeatherCreated event for Id {Id} and CreatedAt {CreatedAt}",
                              @event.Id, @event.CreatedAt);
        await Task.CompletedTask;
    }
}
