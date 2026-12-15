Console.WriteLine("Hello, World!");


static void PrintMemory(string label)
{
    long bytes = GC.GetTotalMemory(forceFullCollection: false);
    Console.WriteLine($"{label} :{bytes} = { bytes.ToString().ToCharArray().Count()} bytes");

}

PrintMemory("Befor Call");

var buffer = new List<byte[]>();

for (int i = 0; i < 10000; i++)
{
    buffer.Add(new byte[10_000]);
}

PrintMemory("after alocation");

Console.WriteLine($"Genrateion of fast object {GC.GetGeneration(buffer[0])}");
Console.WriteLine($"Gen 0 {GC.CollectionCount(0)}");
Console.WriteLine($"Gen 1 {GC.CollectionCount(1)}");
Console.WriteLine($"Gen 2 {GC.CollectionCount(2)}");

buffer = null;
GC.Collect();
GC.WaitForPendingFinalizers();
GC.Collect();
Console.WriteLine($"Gen 0 {GC.CollectionCount(0)}");

PrintMemory("after collection ");

var shortLived = new byte[1_000];
Console.WriteLine($"New object generation: {GC.GetGeneration(shortLived)}");

GC.Collect(0);
Console.WriteLine($"After Gen 0 collection: {GC.GetGeneration(shortLived)}");

GC.Collect(2);
Console.WriteLine($"After Gen 2 collection: {GC.GetGeneration(shortLived)}");
