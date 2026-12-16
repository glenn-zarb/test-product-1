using System.Net;
using System.Text;
using System.Text.Json;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;

namespace Mobby.Counter.Api.Tests;

public sealed class CurrentWeatherTests
{
    private const string Estimate = """
        {"current":{"temperature_2m":18.5,"time":1797411600},"current_units":{"temperature_2m":"\u00b0C"}}
        """;

    [Theory]
    [InlineData("35.9", "14.5")]
    [InlineData("-90", "180")]
    [InlineData("90", "-180")]
    public async Task ReturnsCurrentEstimateForRequestedCoordinates(string latitude, string longitude)
    {
        using WeatherFactory factory = new();
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync($"/weather/current?latitude={latitude}&longitude={longitude}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using JsonDocument json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(18.5, json.RootElement.GetProperty("temperatureCelsius").GetDouble());
        Assert.Equal("Open-Meteo", json.RootElement.GetProperty("source").GetString());
        Assert.Equal("2026-12-16T09:00:00Z", json.RootElement.GetProperty("dataTimeUtc").GetString());

        var (method, uri) = Assert.Single(factory.Requests);
        Assert.Equal(HttpMethod.Get, method);
        Assert.Equal("https://api.open-meteo.com/v1/forecast", uri.GetLeftPart(UriPartial.Path));
        var query = QueryHelpers.ParseQuery(uri.Query);
        Assert.Equal(latitude, query["latitude"].ToString());
        Assert.Equal(longitude, query["longitude"].ToString());
        Assert.Equal("temperature_2m", query["current"].ToString());
        Assert.Equal("celsius", query["temperature_unit"].ToString());
        Assert.Equal("GMT", query["timezone"].ToString());
        Assert.Equal("unixtime", query["timeformat"].ToString());
    }

    [Theory]
    [InlineData("longitude=0", "latitude")]
    [InlineData("latitude=0", "longitude")]
    [InlineData("latitude=&longitude=0", "latitude")]
    [InlineData("latitude=0&longitude=%20", "longitude")]
    [InlineData("latitude=abc&longitude=0", "latitude")]
    [InlineData("latitude=0&longitude=1,5", "longitude")]
    [InlineData("latitude=NaN&longitude=0", "latitude")]
    [InlineData("latitude=0&longitude=Infinity", "longitude")]
    [InlineData("latitude=-90.001&longitude=0", "latitude")]
    [InlineData("latitude=90.001&longitude=0", "latitude")]
    [InlineData("latitude=0&longitude=-180.001", "longitude")]
    [InlineData("latitude=0&longitude=180.001", "longitude")]
    public async Task InvalidCoordinatesSkipProvider(string query, string parameter)
    {
        using WeatherFactory factory = new();
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync("/weather/current?" + query);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using JsonDocument json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.NotEmpty(json.RootElement.GetProperty("errors").GetProperty(parameter).EnumerateArray());
        Assert.Empty(factory.Requests);
    }

    [Theory]
    [InlineData("timeout")]
    [InlineData("connection")]
    [InlineData("status")]
    public async Task ProviderFailureReturnsUnavailable(string failure)
    {
        using WeatherFactory factory = new(async ct =>
        {
            if (failure == "timeout")
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            }

            return failure == "status" ? new HttpResponseMessage(HttpStatusCode.TooManyRequests)
                : throw new HttpRequestException("Connection refused");
        });
        await AssertUnavailableAsync(factory);
    }

    [Fact]
    public async Task CallerCancellationReachesProvider()
    {
        TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource cancelled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using WeatherFactory factory = new(async ct =>
        {
            started.SetResult();
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                cancelled.SetResult();
                throw;
            }
            return JsonResponse(Estimate);
        });
        using HttpClient client = factory.CreateClient();
        using CancellationTokenSource caller = new();
        var lookup = client.GetAsync("/weather/current?latitude=0&longitude=0", caller.Token);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(3));
        caller.Cancel();
        await cancelled.Task.WaitAsync(TimeSpan.FromSeconds(2));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => lookup);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("""{"current":{"time":1},"current_units":{"temperature_2m":"\u00b0C"}}""")]
    [InlineData("""{"current":{"time":1,"temperature_2m":"18.5"},"current_units":{"temperature_2m":"\u00b0C"}}""")]
    [InlineData("""{"current":{"time":1,"temperature_2m":1e999},"current_units":{"temperature_2m":"\u00b0C"}}""")]
    [InlineData("""{"current":{"time":1,"temperature_2m":18.5},"current_units":{"temperature_2m":"\u00b0F"}}""")]
    [InlineData("""{"current":{"temperature_2m":18.5},"current_units":{"temperature_2m":"\u00b0C"}}""")]
    [InlineData("""{"current":{"time":"today","temperature_2m":18.5},"current_units":{"temperature_2m":"\u00b0C"}}""")]
    [InlineData("""{"current":{"time":9223372036854775807,"temperature_2m":18.5},"current_units":{"temperature_2m":"\u00b0C"}}""")]
    public async Task UnusablePayloadReturnsUnavailable(string json)
    {
        using WeatherFactory factory = new(_ => Task.FromResult(JsonResponse(json)));
        await AssertUnavailableAsync(factory);
    }

    private static async Task AssertUnavailableAsync(WeatherFactory factory)
    {
        using HttpClient client = factory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(10);
        using HttpResponseMessage response = await client.GetAsync("/weather/current?latitude=0&longitude=0");
        Assert.Single(factory.Requests);
        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using JsonDocument json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Current weather is unavailable", json.RootElement.GetProperty("title").GetString());
        Assert.Equal(502, json.RootElement.GetProperty("status").GetInt32());
        Assert.False(json.RootElement.TryGetProperty("temperatureCelsius", out _));
        Assert.False(json.RootElement.TryGetProperty("dataTimeUtc", out _));
    }

    private static HttpResponseMessage JsonResponse(string json) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };

    private sealed class WeatherFactory(Func<CancellationToken, Task<HttpResponseMessage>>? respond = null)
        : WebApplicationFactory<Program>
    {
        public List<(HttpMethod, Uri)> Requests { get; } = [];

        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.ConfigureServices(services => services.ConfigureHttpClientDefaults(client =>
                client.ConfigurePrimaryHttpMessageHandler(() => new RecordingHandler(this))));

        private sealed class RecordingHandler(WeatherFactory factory) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                factory.Requests.Add((request.Method, request.RequestUri!));
                return factory.RespondAsync(ct);
            }
        }

        private Task<HttpResponseMessage> RespondAsync(CancellationToken ct) =>
            respond is null ? Task.FromResult(JsonResponse(Estimate)) : respond(ct);
    }
}
