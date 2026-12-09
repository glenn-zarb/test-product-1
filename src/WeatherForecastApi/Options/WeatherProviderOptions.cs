using System.ComponentModel.DataAnnotations;

namespace WeatherForecastApi.Options;

public sealed class WeatherProviderOptions
{
    public const string SectionName = "WeatherProvider";

    [Required(AllowEmptyStrings = false)]
    public string BaseUrl { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string ApiKey { get; init; } = string.Empty;

    [Range(1, 60)]
    public int TimeoutSeconds { get; init; } = 10;
}
