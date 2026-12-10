using System.Globalization;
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

        return await GetForecastResponseAsync<WeatherProviderCurrentResponse>(
            requestUri,
            static response =>
            {
                var locationName = response?.Location?.Name;
                var summary = response?.Current?.Condition?.Text;
                var temperatureC = response?.Current?.TemperatureC;
                var lastUpdatedEpoch = response?.Current?.LastUpdatedEpoch;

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
            },
            cancellationToken);
    }

    public async Task<WeatherForecastResponse> GetHistoricalForecastAsync(
        string location,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var requestUri = QueryHelpers.AddQueryString(
            "v1/history.json",
            new Dictionary<string, string?>
            {
                ["q"] = location,
                ["dt"] = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["key"] = _options.ApiKey
            });

        return await GetForecastResponseAsync<WeatherProviderHistoryResponse>(
            requestUri,
            static response =>
            {
                var locationName = response?.Location?.Name;
                var forecastDay = response?.Forecast?.ForecastDays?.FirstOrDefault();
                var summary = forecastDay?.Day?.Condition?.Text;
                var averageTemperatureC = forecastDay?.Day?.AverageTemperatureC;
                var dateEpoch = forecastDay?.DateEpoch;

                if (string.IsNullOrWhiteSpace(locationName) ||
                    string.IsNullOrWhiteSpace(summary) ||
                    averageTemperatureC is null ||
                    dateEpoch is null)
                {
                    throw new WeatherProviderUnavailableException("Weather provider response was missing required fields.");
                }

                return new WeatherForecastResponse(
                    locationName,
                    averageTemperatureC.Value,
                    summary,
                    DateTimeOffset.FromUnixTimeSeconds(dateEpoch.Value));
            },
            cancellationToken);
    }

    private async Task<WeatherForecastResponse> GetForecastResponseAsync<TProviderResponse>(
        string requestUri,
        Func<TProviderResponse?, WeatherForecastResponse> mapResponse,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw new WeatherProviderUnavailableException(
                    $"Weather provider returned HTTP {(int)response.StatusCode}.");
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var providerResponse = await JsonSerializer.DeserializeAsync<TProviderResponse>(
                stream,
                SerializerOptions,
                cancellationToken);
            return mapResponse(providerResponse);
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

    private sealed record WeatherProviderHistoryResponse(
        [property: JsonPropertyName("location")] WeatherProviderLocation? Location,
        [property: JsonPropertyName("forecast")] WeatherProviderHistoryForecast? Forecast);

    private sealed record WeatherProviderHistoryForecast(
        [property: JsonPropertyName("forecastday")] IReadOnlyList<WeatherProviderForecastDay>? ForecastDays);

    private sealed record WeatherProviderForecastDay(
        [property: JsonPropertyName("date_epoch")] long? DateEpoch,
        [property: JsonPropertyName("day")] WeatherProviderHistoryDay? Day);

    private sealed record WeatherProviderHistoryDay(
        [property: JsonPropertyName("avgtemp_c")] decimal? AverageTemperatureC,
        [property: JsonPropertyName("condition")] WeatherProviderCondition? Condition);

    private sealed record WeatherProviderLocation(
        [property: JsonPropertyName("name")] string? Name);

    private sealed record WeatherProviderCurrent(
        [property: JsonPropertyName("temp_c")] decimal? TemperatureC,
        [property: JsonPropertyName("condition")] WeatherProviderCondition? Condition,
        [property: JsonPropertyName("last_updated_epoch")] long? LastUpdatedEpoch);

    private sealed record WeatherProviderCondition(
        [property: JsonPropertyName("text")] string? Text);
}
