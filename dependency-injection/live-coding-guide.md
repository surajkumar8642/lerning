# Live Coding Guide: Dependency Injection from Zero

Use this file as the step-by-step recording plan. Start in a new empty folder so viewers can follow every command.

## 1. Create the solution

```powershell
mkdir dependency-injection-live
cd dependency-injection-live
dotnet new sln -n DependencyInjectionDemo
dotnet new console -n ConsoleBasics
dotnet new web -n ApiExample
dotnet sln add ConsoleBasics\ConsoleBasics.csproj
dotnet sln add ApiExample\ApiExample.csproj
dotnet build
```

Say: “We are creating one solution with a console project for the fundamentals and a web project for ASP.NET Core’s built-in container.”

## 2. Run the empty console project

```powershell
dotnet run --project ConsoleBasics
```

Replace `ConsoleBasics/Program.cs` with:

```csharp
Console.WriteLine("Dependency Injection demo");
```

Run it again:

```powershell
dotnet run --project ConsoleBasics
```

## 3. Show the tightly coupled version

Replace `ConsoleBasics/Program.cs` with:

```csharp
var notificationService = new NotificationService();
notificationService.Notify("Hello without DI");

public sealed class NotificationService
{
    private readonly ConsoleMessageSender _sender = new();

    public void Notify(string message) => _sender.Send(message);
}

public sealed class ConsoleMessageSender
{
    public void Send(string message) => Console.WriteLine($"Message: {message}");
}
```

Say: “This works, but `NotificationService` creates its own dependency. The classes are tightly coupled.”

## 4. Refactor to Dependency Injection

Replace `ConsoleBasics/Program.cs` with:

```csharp
IMessageSender sender = new ConsoleMessageSender();
var notificationService = new NotificationService(sender);
notificationService.Notify("Hello with DI");

public interface IMessageSender
{
    void Send(string message);
}

public sealed class ConsoleMessageSender : IMessageSender
{
    public void Send(string message) => Console.WriteLine($"Message: {message}");
}

public sealed class NotificationService
{
    private readonly IMessageSender _sender;

    public NotificationService(IMessageSender sender) => _sender = sender;

    public void Notify(string message) => _sender.Send(message);
}
```

Run it:

```powershell
dotnet run --project ConsoleBasics
```

Explain: “The consumer depends on an interface. The dependency is supplied through the constructor. This is constructor injection.”

## 5. Create the ASP.NET Core example

Replace `ApiExample/Program.cs` with:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IWeatherService, WeatherService>();

var app = builder.Build();

app.MapGet("/weather", (IWeatherService weatherService) =>
    Results.Ok(weatherService.GetForecast()));

app.Run();

public interface IWeatherService
{
    WeatherForecast GetForecast();
}

public sealed class WeatherService : IWeatherService
{
    public WeatherForecast GetForecast() => new("Sunny", 25);
}

public sealed record WeatherForecast(string Summary, int TemperatureCelsius);
```

Run the API:

```powershell
dotnet run --project ApiExample --urls http://localhost:5000
```

In a second terminal, call the endpoint:

```powershell
curl http://localhost:5000/weather
```

Explain: “ASP.NET Core sees `IWeatherService` in the endpoint and supplies the registered `WeatherService` automatically.”

## 6. Add all three service lifetimes

Add this registration before `builder.Build()`:

```csharp
builder.Services.AddTransient<ITransientService, TransientService>();
builder.Services.AddScoped<IScopedService, ScopedService>();
builder.Services.AddSingleton<ISingletonService, SingletonService>();
```

Add this endpoint before `app.Run()`:

```csharp
app.MapGet("/lifetimes", (IServiceProvider services) =>
{
    var transientFirst = services.GetRequiredService<ITransientService>().InstanceId;
    var transientSecond = services.GetRequiredService<ITransientService>().InstanceId;
    var scopedFirst = services.GetRequiredService<IScopedService>().InstanceId;
    var scopedSecond = services.GetRequiredService<IScopedService>().InstanceId;
    var singletonFirst = services.GetRequiredService<ISingletonService>().InstanceId;
    var singletonSecond = services.GetRequiredService<ISingletonService>().InstanceId;

    return Results.Ok(new
    {
        transientFirst,
        transientSecond,
        scopedFirst,
        scopedSecond,
        singletonFirst,
        singletonSecond
    });
});
```

Add these types at the bottom of `Program.cs`:

```csharp
public interface ITransientService { Guid InstanceId { get; } }
public interface IScopedService { Guid InstanceId { get; } }
public interface ISingletonService { Guid InstanceId { get; } }

public sealed class TransientService : ITransientService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed class ScopedService : IScopedService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed class SingletonService : ISingletonService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}
```

Call the endpoint twice:

```powershell
curl http://localhost:5000/lifetimes
curl http://localhost:5000/lifetimes
```

Explain the output:

- Transient IDs are different each time they are requested.
- Scoped IDs match within one HTTP request and change on the next request.
- Singleton IDs remain the same across requests.

## 7. Final verification

```powershell
dotnet build
dotnet run --project ConsoleBasics
```

Then run the API and test `/weather` and `/lifetimes`.
