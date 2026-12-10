using System.Globalization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using WeatherForecastApi.Models;
using WeatherForecastApi.Options;
using WeatherForecastApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton(TimeProvider.System);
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
        "/weatherforecast/history",
        async Task<Results<Ok<WeatherForecastResponse>, BadRequest<ErrorResponse>, JsonHttpResult<ErrorResponse>>> (
            string? location,
            string? date,
            IWeatherProviderClient weatherProviderClient,
            TimeProvider timeProvider,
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
                    new ErrorResponse("invalid_date", "A valid past 'date' query value in YYYY-MM-DD format is required."));
            }

            var currentUtcDate = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
            if (parsedDate >= currentUtcDate)
            {
                return TypedResults.BadRequest(
                    new ErrorResponse("invalid_date", "A valid past 'date' query value in YYYY-MM-DD format is required."));
            }

            try
            {
                var forecast = await weatherProviderClient.GetHistoricalForecastAsync(location, parsedDate, cancellationToken);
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
    .WithName("GetHistoricalWeatherForecast");

app.Run();

public partial class Program;
