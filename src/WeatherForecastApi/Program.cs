using System.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using WeatherForecastApi.Models;
using WeatherForecastApi.Options;
using WeatherForecastApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services
    .AddOptions<WeatherProviderOptions>()
    .Bind(builder.Configuration.GetSection(WeatherProviderOptions.SectionName))
    .ValidateDataAnnotations()
    .Validate(
        static options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _),
        "WeatherProvider:BaseUrl must be an absolute URI.")
    .ValidateOnStart();
builder.Services.AddHttpClient<IWeatherProviderClient, WeatherProviderClient>((serviceProvider, client) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<WeatherProviderOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet(
        "/weatherhistory",
        async Task<Results<Ok<WeatherHistoryResponse>, BadRequest<ErrorResponse>, JsonHttpResult<ErrorResponse>>> (
            string? location,
            string? date,
            IWeatherProviderClient weatherProviderClient,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_location", "A non-empty 'location' query value is required."));
            }

            if (!DateOnly.TryParseExact(
                    date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedDate))
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_date", "A valid 'date' query value in yyyy-MM-dd format is required."));
            }

            try
            {
                var history = await weatherProviderClient.GetHistoryAsync(location, parsedDate, cancellationToken);
                return TypedResults.Ok(history);
            }
            catch (WeatherProviderUnavailableException)
            {
                return TypedResults.Json(
                    new ErrorResponse(
                        "weather_data_unavailable",
                        "Live historical weather data is temporarily unavailable."),
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        })
    .WithName("GetWeatherHistory");

app.MapGet(
        "/weatherforecast",
        async Task<Results<Ok<WeatherForecastResponse>, BadRequest<ErrorResponse>, JsonHttpResult<ErrorResponse>>> (
            string? location,
            IWeatherProviderClient weatherProviderClient,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(location))
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_location", "A non-empty 'location' query value is required."));
            }

            try
            {
                var forecast = await weatherProviderClient.GetForecastAsync(location, cancellationToken);
                return TypedResults.Ok(forecast);
            }
            catch (WeatherProviderUnavailableException)
            {
                return TypedResults.Json(
                    new ErrorResponse(
                        "weather_data_unavailable",
                        "Live weather forecast data is temporarily unavailable."),
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        })
    .WithName("GetWeatherForecast");

app.MapGet(
        "/random",
        Results<Ok<RandomNumbersResponse>, BadRequest<ErrorResponse>> (int? min, int? max, int? count) =>
        {
            var minimum = min ?? 0;
            var maximum = max ?? 100;
            var requestedCount = count ?? 1;

            if (minimum > maximum)
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_range", "'min' must be less than or equal to 'max'."));
            }

            if (requestedCount < 1)
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_count", "'count' must be greater than or equal to 1."));
            }

            if (requestedCount > 100)
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_count", "'count' must be less than or equal to 100."));
            }

            var values = new int[requestedCount];
            for (var index = 0; index < requestedCount; index++)
            {
                values[index] = (int)Random.Shared.NextInt64(minimum, (long)maximum + 1);
            }

            return TypedResults.Ok(new RandomNumbersResponse(values));
        })
    .WithName("GetRandomNumbers");

app.Run();

public partial class Program;
