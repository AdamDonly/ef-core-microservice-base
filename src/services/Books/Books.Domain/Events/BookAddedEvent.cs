using Books.Domain.ValueObjects;
using Shared.Kernel;

namespace Domain.Events;

public sealed record BookAddedEvent(BookId bookId, string title, string author)
    : DomainEventBase;
