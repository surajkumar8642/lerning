# Dependency Injection in C# and ASP.NET Core

This teaching project explains Dependency Injection in two stages:

1. A small C# console example with no framework magic.
2. An ASP.NET Core Web API example using the built-in .NET container.

For a complete live-coding walkthrough—from creating the solution to writing and running each piece of code—follow [live-coding-guide.md](live-coding-guide.md).

## Core idea

Dependency Injection means a class receives the objects it needs from outside instead of creating those objects itself.

Benefits:

- Lower coupling
- Easier testing
- Easy replacement of implementations
- Clearer responsibilities

## Run the examples

```bash
dotnet run --project 01-console-basics
dotnet run --project 02-aspnetcore-api
```

The API example exposes:

```text
GET /weather
```

It also exposes `/lifetimes`. Call it twice and compare the IDs:

```text
GET /lifetimes
```

Expected behavior:

- The two Transient IDs in one response are different.
- The two Scoped IDs in one response are the same, but change on the next request.
- The two Singleton IDs are the same across requests.
