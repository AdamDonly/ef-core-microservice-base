using Books.Domain.ValueObjects;
using Shared.Kernel;

namespace Books.Domain.Events;

public sealed record BookBorrowedEvent(BookId bookId, string title, string author)
    : DomainEventBase;
