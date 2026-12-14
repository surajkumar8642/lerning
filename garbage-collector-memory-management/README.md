# Garbage Collector and Memory Management in C#

This project teaches .NET memory management through live, runnable examples.

## Projects

- `01-memory-basics`: value types, reference types, stack/heap explanation
- `02-gc-demo`: allocations, generations, collection counts, and explicit collection
- `03-dispose-pattern`: managed memory versus external resources and `IDisposable`
- `04-memory-retention`: common ways objects stay reachable longer than expected

## Live lesson

Follow [live-coding-guide.md](live-coding-guide.md) from an empty folder. It contains the exact `dotnet` commands, code order, run commands, and talking points.

## Important distinction

The garbage collector releases unreachable managed objects. It does not replace `Dispose()`. Files, sockets, database connections, and other external resources should be released deterministically with `IDisposable` and `using`.
