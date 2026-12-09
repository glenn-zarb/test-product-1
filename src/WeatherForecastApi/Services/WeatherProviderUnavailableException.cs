namespace WeatherForecastApi.Services;

public sealed class WeatherProviderUnavailableException : Exception
{
    public WeatherProviderUnavailableException(string message)
        : base(message)
    {
    }

    public WeatherProviderUnavailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
