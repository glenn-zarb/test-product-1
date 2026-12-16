using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mobby.Counter.Api;

internal sealed record CurrentWeather(double TemperatureCelsius, string Source, DateTime DataTimeUtc);

internal sealed class OpenMeteoClient(HttpClient http, ILogger<OpenMeteoClient> logger)
{
    public async Task<CurrentWeather?> GetCurrentAsync(double latitude, double longitude, CancellationToken ct)
    {
        try
        {
            return await FetchAsync(latitude, longitude, ct);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning("Open-Meteo request timed out.");
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidDataException or ArgumentOutOfRangeException)
        {
            logger.LogWarning(ex, "Open-Meteo current weather lookup failed.");
        }

        return null;
    }

    private async Task<CurrentWeather> FetchAsync(double latitude, double longitude, CancellationToken ct)
    {
        string path = FormattableString.Invariant($"v1/forecast?latitude={latitude:R}&longitude={longitude:R}&current=temperature_2m&temperature_unit=celsius&timezone=GMT&timeformat=unixtime");
        using HttpResponseMessage response = await http.GetAsync(path, ct);
        response.EnsureSuccessStatusCode();
        using Stream body = await response.Content.ReadAsStreamAsync(ct);
        Forecast? forecast = await JsonSerializer.DeserializeAsync<Forecast>(body, cancellationToken: ct);
        if (forecast?.Units?.Temperature != "\u00b0C" || forecast.Current?.Temperature is not double temperature
            || !double.IsFinite(temperature) || forecast.Current.Time is not long time)
        {
            throw new InvalidDataException("Missing or invalid current temperature, unit or data time.");
        }

        return new CurrentWeather(temperature, "Open-Meteo", DateTimeOffset.FromUnixTimeSeconds(time).UtcDateTime);
    }

    private sealed record Forecast([property: JsonPropertyName("current")] Conditions? Current,
        [property: JsonPropertyName("current_units")] Units? Units);
    private sealed record Conditions([property: JsonPropertyName("time")] long? Time,
        [property: JsonPropertyName("temperature_2m")] double? Temperature);
    private sealed record Units([property: JsonPropertyName("temperature_2m")] string? Temperature);
}
