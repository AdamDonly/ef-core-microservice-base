
using System.Data.Common;

namespace Shared.Kernel;

public abstract class AggregateRoot<RId> where RId : notnull
{
    public RId Id { get; protected set; } = default!;

    public AggregateRoot() {}

    public AggregateRoot(RId id) => Id = id; 

    public readonly List<IDomainEvent> DomainEvents = [];

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        DomainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        DomainEvents.Clear();
    }
}
