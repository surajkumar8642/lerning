namespace ApiExample;

public interface IWeatherService
{
    WeatherForecast GetForecast();
}

public sealed class WeatherService : IWeatherService
{
    public WeatherForecast GetForecast()
    {
        return new WeatherForecast("Sunny", 25);
    }
}

public sealed record WeatherForecast(string Summary, int TemperatureCelsius);
