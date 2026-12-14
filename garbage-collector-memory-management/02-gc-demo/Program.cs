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

var shortLived = new byte[1_000];
Console.WriteLine($"New object generation: {GC.GetGeneration(shortLived)}");
GC.Collect(0);
Console.WriteLine($"After Gen 0 collection: {GC.GetGeneration(shortLived)}");
GC.Collect(2);
Console.WriteLine($"After Gen 2 collection: {GC.GetGeneration(shortLived)}");
