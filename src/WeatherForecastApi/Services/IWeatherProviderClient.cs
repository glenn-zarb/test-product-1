using WeatherForecastApi.Models;

namespace WeatherForecastApi.Services;

public interface IWeatherProviderClient
{
    Task<WeatherForecastResponse> GetForecastAsync(string location, CancellationToken cancellationToken);

    Task<WeatherForecastResponse> GetHistoricalForecastAsync(
        string location,
        DateOnly date,
        CancellationToken cancellationToken);
}
