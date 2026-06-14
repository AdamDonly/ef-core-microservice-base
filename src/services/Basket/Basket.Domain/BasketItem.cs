using Basket.Domain.ValueObjects;

namespace Basket.Domain;

public sealed class BasketItem 
{
    public BasketItemId Id { get; private set; } = default!;

    public Guid BookId { get; private set; }

    public string BookTitle { get; private set; } = string.Empty;

    public string Author { get; private set; } = string.Empty;

    private BasketItem() { }

    internal BasketItem(BasketItemId id, Guid bookId, string bookTitle, string author)        
    {
        Id = id;
        BookId = bookId;
        BookTitle = bookTitle;
        Author = author;
    }
}
