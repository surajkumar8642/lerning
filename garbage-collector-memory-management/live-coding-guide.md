# Live Coding Guide: GC and Memory Management

## 1. Create the solution

```powershell
mkdir garbage-collector-memory-management-live
cd garbage-collector-memory-management-live
dotnet new sln -n MemoryManagementDemo
dotnet new console -n MemoryBasics
dotnet new console -n GcDemo
dotnet new console -n DisposePattern
dotnet new console -n MemoryRetention
dotnet sln add MemoryBasics\MemoryBasics.csproj
dotnet sln add GcDemo\GcDemo.csproj
dotnet sln add DisposePattern\DisposePattern.csproj
dotnet sln add MemoryRetention\MemoryRetention.csproj
dotnet build
```

Say: “We will inspect what memory looks like, then observe the garbage collector, then learn why `Dispose()` is still necessary.”

## 2. Value types and reference types

Replace `MemoryBasics/Program.cs` with:

```csharp
int firstNumber = 10;
int secondNumber = firstNumber;
secondNumber = 20;

Console.WriteLine($"firstNumber: {firstNumber}");
Console.WriteLine($"secondNumber: {secondNumber}");

var firstPerson = new Person("Aarav");
var secondPerson = firstPerson;
secondPerson.Name = "Maya";

Console.WriteLine($"firstPerson: {firstPerson.Name}");
Console.WriteLine($"secondPerson: {secondPerson.Name}");

public sealed class Person(string name)
{
    public string Name { get; set; } = name;
}
```

Run it:

```powershell
dotnet run --project MemoryBasics
```

Explain: “Integers are value types, so the value is copied. A class variable holds a reference to an object, so both variables point to the same object.”

## 3. Observe allocation and GC generations

Replace `GcDemo/Program.cs` with:

```csharp
static void PrintMemory(string label)
{
    long bytes = GC.GetTotalMemory(forceFullCollection: false);
    Console.WriteLine($"{label}: {bytes:N0} bytes");
}

PrintMemory("Before allocation");

var buffers = new List<byte[]>();
for (int i = 0; i < 1000; i++)
{
    buffers.Add(new byte[10_000]);
}

PrintMemory("After allocation");
Console.WriteLine($"Generation of first object: {GC.GetGeneration(buffers[0])}");
Console.WriteLine($"Gen 0 collections: {GC.CollectionCount(0)}");
Console.WriteLine($"Gen 1 collections: {GC.CollectionCount(1)}");
Console.WriteLine($"Gen 2 collections: {GC.CollectionCount(2)}");

buffers = null;
GC.Collect();
GC.WaitForPendingFinalizers();
GC.Collect();

PrintMemory("After collection");
```

Run it:

```powershell
dotnet run --project GcDemo
```

Explain: “The GC can reclaim objects only when they are no longer reachable. `GC.Collect()` is useful for demonstration, but application code normally lets the runtime decide when collection is appropriate.”

## 4. Explain generations

Add this section to `GcDemo/Program.cs` after the first example:

```csharp
var shortLived = new byte[1_000];
Console.WriteLine($"New object generation: {GC.GetGeneration(shortLived)}");

GC.Collect(0);
Console.WriteLine($"After Gen 0 collection: {GC.GetGeneration(shortLived)}");

GC.Collect(2);
Console.WriteLine($"After Gen 2 collection: {GC.GetGeneration(shortLived)}");
```

Explain: “New objects begin in Generation 0. Objects that survive collections can be promoted to older generations. The runtime collects short-lived objects more frequently.”

## 5. Show why `Dispose()` is different from GC

Replace `DisposePattern/Program.cs` with:

```csharp
using var file = new TemporaryResource();
file.Use();

public sealed class TemporaryResource : IDisposable
{
    private bool _disposed;

    public void Use()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Console.WriteLine("Using an external resource");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Console.WriteLine("Releasing the resource immediately");
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    ~TemporaryResource()
    {
        Console.WriteLine("Finalizer fallback");
    }
}
```

Run it:

```powershell
dotnet run --project DisposePattern
```

Explain: “GC handles managed memory. `Dispose()` releases external resources at a predictable time. `using` guarantees that `Dispose()` is called when the scope ends.”

## 6. Demonstrate memory retention

Replace `MemoryRetention/Program.cs` with:

```csharp
var cache = new List<byte[]>();

for (int i = 0; i < 100; i++)
{
    cache.Add(new byte[1_000_000]);
}

Console.WriteLine($"Cached objects: {cache.Count}");
Console.WriteLine($"Memory: {GC.GetTotalMemory(false):N0} bytes");

cache.Clear();
GC.Collect();
GC.WaitForPendingFinalizers();

Console.WriteLine($"Cached objects after Clear: {cache.Count}");
Console.WriteLine($"Memory after collection: {GC.GetTotalMemory(false):N0} bytes");
```

Run it:

```powershell
dotnet run --project MemoryRetention
```

Explain: “A memory issue is often not that GC is broken. The application may still hold references through caches, static fields, event subscriptions, timers, or long-lived services.”

## 7. Final verification

```powershell
dotnet build
dotnet run --project MemoryBasics
dotnet run --project GcDemo
dotnet run --project DisposePattern
dotnet run --project MemoryRetention
```
