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
