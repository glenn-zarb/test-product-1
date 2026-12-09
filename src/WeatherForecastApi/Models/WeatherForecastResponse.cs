namespace WeatherForecastApi.Models;

public sealed record WeatherForecastResponse(
    string Location,
    decimal TemperatureC,
    string Summary,
    DateTimeOffset ObservedAtUtc);
