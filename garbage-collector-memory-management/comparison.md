# GC, Dispose, and Memory Retention

| Topic | Meaning | Typical action |
|---|---|---|
| Garbage Collector | Reclaims unreachable managed objects | Let the runtime manage it |
| `Dispose()` | Releases external resources deterministically | Use `using` or `using var` |
| Finalizer | Last-resort cleanup hook | Avoid relying on it for normal cleanup |
| Memory retention | Objects stay reachable longer than intended | Remove references, unsubscribe events, limit caches |

## Generations

- Generation 0: new, short-lived objects
- Generation 1: objects that survived an earlier collection
- Generation 2: long-lived objects

Avoid calling `GC.Collect()` in normal application code. Use it here only to make a teaching demonstration predictable.
