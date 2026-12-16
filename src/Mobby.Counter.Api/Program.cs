using System.Globalization;

using Mobby.Counter.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<OpenMeteoClient>(client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/");
    client.Timeout = TimeSpan.FromSeconds(5);
});
var app = builder.Build();

app.MapGet("/weather/current", async (HttpRequest request, OpenMeteoClient provider, CancellationToken ct) =>
{
    Dictionary<string, string[]> errors = [];
    double ReadCoordinate(string name, int limit)
    {
        if (!double.TryParse(request.Query[name], NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value) || Math.Abs(value) > limit)
        {
            errors[name] = [$"Provide a number between {-limit} and {limit} inclusive."];
        }

        return value;
    }

    double latitude = ReadCoordinate("latitude", 90);
    double longitude = ReadCoordinate("longitude", 180);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    CurrentWeather? weather = await provider.GetCurrentAsync(latitude, longitude, ct);
    return weather is null
        ? Results.Problem(title: "Current weather is unavailable", statusCode: StatusCodes.Status502BadGateway)
        : Results.Ok(weather);
});

app.Run();

public partial class Program;
