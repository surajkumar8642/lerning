# Dependency Injection Video Script

## Opening

Today we will learn Dependency Injection in C# and ASP.NET Core. The main idea is simple: a class should receive the objects it needs instead of creating them internally.

## Console example

First, we define the `IMessageSender` interface. `NotificationService` depends on that interface, not on a concrete class. In `Program.cs`, we choose `ConsoleMessageSender` and pass it into the constructor. This is constructor injection.

## Why this helps

If the notification service creates its own sender, the two classes are tightly coupled. With injection, we can replace the console sender with an email sender or a fake test sender without changing `NotificationService`.

## ASP.NET Core example

ASP.NET Core includes a dependency injection container. We register `IWeatherService` and `WeatherService` with `AddSingleton`. When the `/weather` endpoint asks for `IWeatherService`, ASP.NET Core creates or retrieves the registered implementation and supplies it automatically.

## Lifetimes

Now we will demonstrate the three common lifetimes. `Transient` creates a new object each time it is requested. `Scoped` creates one object per HTTP request. `Singleton` keeps one object for the application lifetime.

Call the `/lifetimes` endpoint twice. The two transient IDs differ inside the same response. The two scoped IDs match in one response but change on the next request. The singleton IDs stay the same across requests.

Use Singleton carefully. It is inappropriate for request-specific or user-specific mutable state.

## Closing

Dependency Injection improves separation of concerns, testability, and flexibility. Remember the pattern: define an abstraction, implement it, register it, and inject it where it is needed.
