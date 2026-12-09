using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using WeatherForecastApi.Models;
using WeatherForecastApi.Options;

namespace WeatherForecastApi.Services;

public sealed class WeatherProviderClient : IWeatherProviderClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly WeatherProviderOptions _options;

    public WeatherProviderClient(HttpClient httpClient, IOptions<WeatherProviderOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<WeatherForecastResponse> GetForecastAsync(string location, CancellationToken cancellationToken)
    {
        var requestUri = QueryHelpers.AddQueryString(
            "v1/current.json",
            new Dictionary<string, string?>
            {
                ["q"] = location,
                ["key"] = _options.ApiKey
            });

        try
        {
            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new WeatherProviderUnavailableException(
                    $"Weather provider returned HTTP {(int)response.StatusCode}.");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var providerResponse = await JsonSerializer.DeserializeAsync<WeatherProviderCurrentResponse>(
                stream,
                SerializerOptions,
                cancellationToken);

            var locationName = providerResponse?.Location?.Name;
            var summary = providerResponse?.Current?.Condition?.Text;
            var temperatureC = providerResponse?.Current?.TemperatureC;
            var lastUpdatedEpoch = providerResponse?.Current?.LastUpdatedEpoch;

            if (string.IsNullOrWhiteSpace(locationName) ||
                string.IsNullOrWhiteSpace(summary) ||
                temperatureC is null ||
                lastUpdatedEpoch is null)
            {
                throw new WeatherProviderUnavailableException("Weather provider response was missing required fields.");
            }

            return new WeatherForecastResponse(
                locationName,
                temperatureC.Value,
                summary,
                DateTimeOffset.FromUnixTimeSeconds(lastUpdatedEpoch.Value));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new WeatherProviderUnavailableException("Weather provider request timed out.");
        }
        catch (HttpRequestException exception)
        {
            throw new WeatherProviderUnavailableException("Weather provider request failed.", exception);
        }
        catch (JsonException exception)
        {
            throw new WeatherProviderUnavailableException("Weather provider response could not be parsed.", exception);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            throw new WeatherProviderUnavailableException("Weather provider response timestamp was invalid.", exception);
        }
    }

    private sealed record WeatherProviderCurrentResponse(
        [property: JsonPropertyName("location")] WeatherProviderLocation? Location,
        [property: JsonPropertyName("current")] WeatherProviderCurrent? Current);

    private sealed record WeatherProviderLocation(
        [property: JsonPropertyName("name")] string? Name);

    private sealed record WeatherProviderCurrent(
        [property: JsonPropertyName("temp_c")] decimal? TemperatureC,
        [property: JsonPropertyName("condition")] WeatherProviderCondition? Condition,
        [property: JsonPropertyName("last_updated_epoch")] long? LastUpdatedEpoch);

    private sealed record WeatherProviderCondition(
        [property: JsonPropertyName("text")] string? Text);
}
