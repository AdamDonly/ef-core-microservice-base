using Shared.Kernel;

namespace Shared.Kernel;

public abstract record DomainEventBase : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();

    public DateTime OccurredOn => DateTime.UtcNow;
}