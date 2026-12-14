using var resource = new TemporaryResource();
resource.Use();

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
