using System.Net;
using System.Net.Http.Json;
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
    [Theory]
    [InlineData("/weatherhistory?date=2026-12-01")]
    [InlineData("/weatherhistory?location=&date=2026-12-01")]
    public async Task GetWeatherHistory_LocationMissingOrEmpty_ReturnsBadRequest(string requestPath)
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync(requestPath);
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_location", payload.Code);
    }

    [Theory]
    [InlineData("/weatherhistory?location=Berlin")]
    [InlineData("/weatherhistory?location=Berlin&date=12-01-2026")]
    public async Task GetWeatherHistory_DateMissingOrInvalid_ReturnsBadRequest(string requestPath)
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync(requestPath);
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_date", payload.Code);
    }

    [Fact]
    public async Task GetWeatherHistory_ProviderReturnsData_ReturnsOkWithMappedPayload()
    {
        using var factory = CreateFactory((request, _) =>
        {
            Assert.Equal("/v1/history.json", request.RequestUri?.AbsolutePath);
            Assert.Contains("q=Berlin", request.RequestUri?.Query, StringComparison.Ordinal);
            Assert.Contains("dt=2026-12-01", request.RequestUri?.Query, StringComparison.Ordinal);

            const string providerPayload = """
                                           {
                                             "location": { "name": "Berlin" },
                                             "forecast": {
                                               "forecastday": [
                                                 {
                                                   "date": "2026-12-01",
                                                   "day": {
                                                     "avgtemp_c": 10.3,
                                                     "maxwind_kph": 21.2,
                                                     "totalprecip_mm": 4.1,
                                                     "condition": { "text": "Light rain" }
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
        var response = await client.GetAsync("/weatherhistory?location=Berlin&date=2026-12-01");
        var payload = await response.Content.ReadFromJsonAsync<WeatherHistoryResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("Berlin", payload.Location);
        Assert.Equal(new DateOnly(2026, 12, 1), payload.Date);
        Assert.Equal(10.3m, payload.AverageTemperatureC);
        Assert.Equal(21.2m, payload.MaxWindKph);
        Assert.Equal(4.1m, payload.TotalPrecipitationMm);
        Assert.Equal("Light rain", payload.Summary);
    }

    [Fact]
    public async Task GetWeatherHistory_UpstreamTimeout_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) => throw new TaskCanceledException("Simulated timeout."));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherhistory?location=Berlin&date=2026-12-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetWeatherHistory_UpstreamNetworkFailure_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) => throw new HttpRequestException("Simulated network failure."));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherhistory?location=Berlin&date=2026-12-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetWeatherHistory_UpstreamNonSuccessStatus_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherhistory?location=Berlin&date=2026-12-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetWeatherHistory_UpstreamParseFailure_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{not valid json")
            }));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherhistory?location=Berlin&date=2026-12-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

    [Fact]
    public async Task GetWeatherHistory_UpstreamMissingFields_ReturnsServiceUnavailable()
    {
        using var factory = CreateFactory((_, _) =>
        {
            const string providerPayload = """
                                           {
                                             "location": { "name": "Berlin" },
                                             "forecast": { "forecastday": [] }
                                           }
                                           """;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(providerPayload)
            });
        });
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/weatherhistory?location=Berlin&date=2026-12-01");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("weather_data_unavailable", payload.Code);
    }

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
    public async Task GetRandom_AllQueryParametersOmitted_ReturnsSingleValueInDefaultRange()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/random");
        var payload = await response.Content.ReadFromJsonAsync<RandomNumbersResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Single(payload.Values);
        Assert.InRange(payload.Values[0], 0, 100);
    }

    [Fact]
    public async Task GetRandom_CountOmitted_ReturnsSingleValueWithinProvidedRange()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/random?min=5&max=9");
        var payload = await response.Content.ReadFromJsonAsync<RandomNumbersResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Single(payload.Values);
        Assert.InRange(payload.Values[0], 5, 9);
    }

    [Fact]
    public async Task GetRandom_ExplicitBoundsAndCount_ReturnsRequestedCountWithinRange()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/random?min=5&max=9&count=3");
        var payload = await response.Content.ReadFromJsonAsync<RandomNumbersResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal(3, payload.Values.Length);
        Assert.All(payload.Values, value => Assert.InRange(value, 5, 9));
    }

    [Fact]
    public async Task GetRandom_MinGreaterThanMax_ReturnsBadRequestWithInvalidRange()
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/random?min=10&max=5");
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_range", payload.Code);
    }

    [Theory]
    [InlineData("/random?count=0")]
    [InlineData("/random?count=101")]
    public async Task GetRandom_InvalidCount_ReturnsBadRequestWithInvalidCount(string requestPath)
    {
        using var factory = CreateFactory((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        using var client = factory.CreateClient();

        var response = await client.GetAsync(requestPath);
        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal("invalid_count", payload.Code);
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
