using ApiExample;

var builder = WebApplication.CreateBuilder(args);

// Register the abstraction and its implementation.
builder.Services.AddSingleton<IWeatherService, WeatherService>();

// Register all three common service lifetimes.
builder.Services.AddTransient<ITransientService, TransientService>();
builder.Services.AddScoped<IScopedService, ScopedService>();
builder.Services.AddSingleton<ISingletonService, SingletonService>();

var app = builder.Build();

app.MapGet("/weather", (IWeatherService weatherService) =>
    Results.Ok(weatherService.GetForecast()));

app.MapGet("/lifetimes", (IServiceProvider services) =>
{
    // Transient: each request from the container is a new instance.
    var transientFirst = services.GetRequiredService<ITransientService>().InstanceId;
    var transientSecond = services.GetRequiredService<ITransientService>().InstanceId;

    // Scoped: both requests share the same instance during this HTTP request.
    var scopedFirst = services.GetRequiredService<IScopedService>().InstanceId;
    var scopedSecond = services.GetRequiredService<IScopedService>().InstanceId;

    // Singleton: both requests share the application-wide instance.
    var singletonFirst = services.GetRequiredService<ISingletonService>().InstanceId;
    var singletonSecond = services.GetRequiredService<ISingletonService>().InstanceId;

    return Results.Ok(new LifetimeProbe(
        transientFirst,
        transientSecond,
        scopedFirst,
        scopedSecond,
        singletonFirst,
        singletonSecond));
});

app.Run();
