using Basket.Domain.Events;
using Basket.Domain.ValueObjects;
using Shared.Kernel;

namespace Basket.Domain.Aggregates;

public sealed class Basket : AggregateRoot<BasketId>
{
    private readonly List<BasketItem> _items = [];

    public Guid UserId { get; private set; }

    public bool IsCheckedOut { get; private set; }

    public IReadOnlyList<BasketItem> Items => _items.AsReadOnly();

    private Basket() { }

    private Basket(BasketId id, Guid userId) : base(id)
    {
        UserId = userId;
    }

    public static Basket Create(Guid userId) =>
        new(BasketId.New(), userId);

    public void AddItem(Guid bookId, string bookTitle, string author)
    {
        if (IsCheckedOut)
        {            
            throw new DomainException("Cannot modify a checked-out basket.");
        }

        if (string.IsNullOrWhiteSpace(bookTitle))
        {
            throw new DomainException("Book title cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new DomainException("Author cannot be empty.");
        }

        if (_items.Any(i => i.BookId == bookId))
        {
            throw new DomainException("Book is already in the basket.");
        }

        _items.Add(new BasketItem(BasketItemId.New(), bookId, bookTitle, author));
    }

    public void RemoveItem(BasketItemId itemId)
    {
        if (IsCheckedOut)
            throw new DomainException("Cannot modify a checked-out basket.");

        var item = _items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException($"Item '{itemId}' not found in basket.");

        _items.Remove(item);
    }

    public void Checkout()
    {
        if (IsCheckedOut)
            throw new DomainException("Basket is already checked out.");

        if (_items.Count == 0)
            throw new DomainException("Cannot checkout an empty basket.");

        IsCheckedOut = true;
        AddDomainEvent(new BasketCheckedOutEvent(Id, UserId));
    }
}
