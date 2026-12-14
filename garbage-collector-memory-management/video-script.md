# Garbage Collector and Memory Management Video Script

## Opening

Today we will learn how .NET manages memory. We will cover the garbage collector, object reachability, generations, `Dispose()`, finalizers, and common memory-retention problems.

## Value types and reference types

First, we compare an integer with a class object. Copying an integer copies its value. Assigning a class variable copies the reference, so two variables can point to the same object.

## What the GC does

The garbage collector finds managed objects that are no longer reachable and reclaims their memory. It works automatically, so developers normally do not manually free ordinary managed objects.

## Generations

New objects start in Generation 0. Objects that survive collection can move to older generations. This is efficient because most objects become unused quickly.

## Why `Dispose()` still matters

The GC manages managed memory, but a file, socket, database connection, or operating-system handle is an external resource. `IDisposable` and `using` release those resources at a predictable time.

## Memory retention

GC cannot collect an object while something still references it. Large caches, static fields, event subscriptions, timers, and long-lived services can accidentally keep objects alive.

## Closing

The key rule is: let GC manage ordinary managed memory, use `Dispose()` for external resources, and remove references when data should no longer be retained.
