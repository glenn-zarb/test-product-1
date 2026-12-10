namespace WeatherForecastApi.Models;

public sealed record WeatherHistoryResponse(
    string Location,
    DateOnly Date,
    decimal AverageTemperatureC,
    decimal MaxWindKph,
    decimal TotalPrecipitationMm,
    string Summary);
