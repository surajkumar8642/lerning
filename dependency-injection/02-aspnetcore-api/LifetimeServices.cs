namespace ApiExample;

public interface ITransientService
{
    Guid InstanceId { get; }
}

public interface IScopedService
{
    Guid InstanceId { get; }
}

public interface ISingletonService
{
    Guid InstanceId { get; }
}

public sealed class TransientService : ITransientService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed class ScopedService : IScopedService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed class SingletonService : ISingletonService
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed record LifetimeProbe(
    Guid TransientFirst,
    Guid TransientSecond,
    Guid ScopedFirst,
    Guid ScopedSecond,
    Guid SingletonFirst,
    Guid SingletonSecond);
