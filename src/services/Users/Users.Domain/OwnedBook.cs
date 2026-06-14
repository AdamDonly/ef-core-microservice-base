using Users.Domain.ValueObjects;

namespace Users.Domain;

public sealed class OwnedBook
{
    public OwnedBookId Id { get; private set; } = default!;

    public Guid BookId { get; private set; }

    public string BookTitle { get; private set; } = string.Empty;

    public string Author { get; private set; } = string.Empty;

    public DateTime OwnedAt { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    private OwnedBook() { }

    internal OwnedBook(OwnedBookId id, Guid bookId, string bookTitle, string author, DateTime ownedAt)        
    {
        Id = id;
        BookId = bookId;
        BookTitle = bookTitle;
        Author = author;
        OwnedAt = ownedAt;
        ExpiresAt = ownedAt.AddDays(30);
    }
}
