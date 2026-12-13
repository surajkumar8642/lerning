# Dependency Injection Comparison

## Without Dependency Injection

```csharp
public class NotificationService
{
    private readonly ConsoleMessageSender _sender = new();
}
```

This class is tightly coupled to `ConsoleMessageSender`. Replacing it or testing it is harder.

## With Dependency Injection

```csharp
public class NotificationService
{
    private readonly IMessageSender _sender;

    public NotificationService(IMessageSender sender)
    {
        _sender = sender;
    }
}
```

The class depends on the interface, and the caller supplies the implementation.

## Common ASP.NET Core lifetimes

- `AddTransient`: a new instance every time it is requested.
- `AddScoped`: one instance per HTTP request.
- `AddSingleton`: one instance for the application lifetime.

Choose the lifetime based on state and resource usage. Do not use Singleton for services that hold request-specific or user-specific state.

## Runnable lifetime demonstration

The API project registers all three services:

```csharp
builder.Services.AddTransient<ITransientService, TransientService>();
builder.Services.AddScoped<IScopedService, ScopedService>();
builder.Services.AddSingleton<ISingletonService, SingletonService>();
```

Open `/lifetimes` twice. Each service exposes a generated `InstanceId`:

- Transient IDs differ even inside one request.
- Scoped IDs match inside one request and change between requests.
- Singleton IDs remain the same between requests.
