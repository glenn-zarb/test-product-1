using System.Net;
using System.Net.Http.Json;
using System.Web;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using WeatherForecastApi.Models;
using WeatherForecastApi.Options;
using WeatherForecastApi.Services;

namespace WeatherForecastApi.Tests;

public sealed class WeatherForecastEndpointTests
{
    [Fact]
    public async Task GetWeatherForecast_ProviderReturnsData_ReturnsOkWithMappedPayload()
    {
        using var factory = CreateFactory((_, _) =>
        {
            const string providerPayload = """
                                           {
                                             "location": { "name": "Berlin" },
                                             "current": {
                                               "temp_c": 22.5,
                                               "condition": { "text": "Sunny" },
                                               "last_updated_epoch": 1765290900
                                             }
                                           }
                                           """;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(providerPayload)
            });
        });

        using var client = factory.CreateClient();
        var response = await client.GetAsync("/weatherforecast?location=Berlin");
        var payload = await response.Content.ReadFromJsonAsync<WeatherForecastResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("Berlin", payload.Location);
        Assert.Equal(22.5m, payload.TemperatureC);
        Assert.Equal("Sunny", payload.Summary);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1765290900), payload.ObservedAtUtc);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_ProviderReturnsData_ReturnsOkWithMappedPayload()
    {
        using var factory = CreateFactory((_, _) =>
        {
            const string providerPayload = """
                                           {
                                             "location": { "name": "Berlin" },
                                             "forecast": {
                                               "forecastday": [
                                                 {
                                                   "date_epoch": 1704067200,
                                                   "day": {
                                                     "avgtemp_c": 6.4,
                                                     "condition": { "text": "Overcast" }
                                                   }
                                                 }
                                               ]
                                             }
                                           }
                                           """;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(providerPayload)
            });
        });

        using var client = factory.CreateClient();
        var response = await client.GetAsync("/weatherforecast/history?location=Berlin&date=2024-01-01");
        var payload = await response.Content.ReadFromJsonAsync<WeatherForecastResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("Berlin", payload.Location);
        Assert.Equal(6.4m, payload.TemperatureC);
        Assert.Equal("Overcast", payload.Summary);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1704067200), payload.ObservedAtUtc);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_MissingLocation_ReturnsBadRequest()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast/history?date=2024-01-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_location", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_MissingDate_ReturnsBadRequest()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast/history?location=Berlin");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_date", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_InvalidDateFormat_ReturnsBadRequest()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast/history?location=Berlin&date=01-01-2024");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_date", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_FutureDate_ReturnsBadRequest()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var futureDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(1)).ToString("yyyy-MM-dd");
        var response = await client.GetAsync($"/weatherforecast/history?location=Berlin&date={futureDate}");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_date", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_UsesHistoryPathAndQueryParameters()
    {
        Uri? requestUri = null;
        using var factory = CreateFactory((request, _) =>
        {
            requestUri = request.RequestUri;

            const string providerPayload = """
                                           {
                                             "location": { "name": "Berlin" },
                                             "forecast": {
                                               "forecastday": [
                                                 {
                                                   "date_epoch": 1704067200,
                                                   "day": {
                                                     "avgtemp_c": 6.4,
                                                     "condition": { "text": "Overcast" }
                                                   }
                                                 }
                                               ]
                                             }
                                           }
                                           """;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(providerPayload)
            });
        });

        using var client = factory.CreateClient();
        var response = await client.GetAsync("/weatherforecast/history?location=Berlin&date=2024-01-01");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(requestUri);
        Assert.Equal("/v1/history.json", requestUri!.AbsolutePath);

        var query = HttpUtility.ParseQueryString(requestUri.Query);
        Assert.Equal("Berlin", query["q"]);
        Assert.Equal("2024-01-01", query["dt"]);
        Assert.Equal("test-api-key", query["key"]);
    }

    [Fact]
    public async Task GetWeatherForecast_UpstreamTimeout_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) => throw new TaskCanceledException("Simulated timeout."));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast?location=Berlin");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetWeatherForecast_UpstreamNetworkFailure_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) => throw new HttpRequestException("Simulated network failure."));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast?location=Berlin");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetWeatherForecast_UpstreamNonSuccessStatus_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast?location=Berlin");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_UpstreamTimeout_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) => throw new TaskCanceledException("Simulated timeout."));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast/history?location=Berlin&date=2024-01-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_UpstreamNetworkFailure_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) => throw new HttpRequestException("Simulated network failure."));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast/history?location=Berlin&date=2024-01-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetHistoricalWeatherForecast_UpstreamNonSuccessStatus_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherforecast/history?location=Berlin&date=2024-01-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public void CreateClient_MissingWeatherProviderSettings_FailsStartup()
    {
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.Sources.Clear();
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Logging:LogLevel:Default"] = "Information"
                        });
                });
            });

        var exception = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

        Assert.Contains("WeatherProvider", exception.ToString(), StringComparison.Ordinal);
    }

    private static WebApplicationFactory<Program> CreateFactory(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, config) =>
                {
                    config.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["WeatherProvider:BaseUrl"] = "https://api.weather-provider.test/",
                            ["WeatherProvider:ApiKey"] = "test-api-key",
                            ["WeatherProvider:TimeoutSeconds"] = "5"
                        });
                });

                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<IWeatherProviderClient>();
                    services.AddScoped<IWeatherProviderClient>(serviceProvider =>
                    {
                        var options = serviceProvider.GetRequiredService<IOptions<WeatherProviderOptions>>();
                        var httpClient = new HttpClient(new DelegateHttpMessageHandler(handler))
                        {
                            BaseAddress = new Uri(options.Value.BaseUrl, UriKind.Absolute),
                            Timeout = TimeSpan.FromSeconds(options.Value.TimeoutSeconds)
                        };

                        return new WeatherProviderClient(httpClient, options);
                    });
                });
            });
    }

    private sealed class DelegateHttpMessageHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            handler(request, cancellationToken);
    }
}
