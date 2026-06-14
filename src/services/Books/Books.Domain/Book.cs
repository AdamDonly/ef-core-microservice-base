using Books.Domain.Events;
using Books.Domain.ValueObjects;
using Domain.Events;
using Shared.Kernel;

namespace Books.Domain;

public sealed class Book : AggregateRoot<BookId>
{
    private readonly List<string> _reviews = [];

    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Genre Genre { get; private set; } = Genre.Other;

    public bool IsAvailable { get; private set; }

    private Book() {}

    private Book(    
        BookId bookId,        
        string title, 
        string author, 
        string description,
        Genre genre)       
            : base(bookId) 
    {                
        Title = title;
        Author = author;
        Description = description;
        Genre = genre;
        IsAvailable = true;        
    }

    public static Book Create(
        string title, 
        string author, 
        string description, 
        Genre genre)
    {
        if (string.IsNullOrWhiteSpace(title)) 
        {
            throw new ArgumentException("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Author is required.");
        }

        var book = new Book(BookId.New(), title, author, description, genre);
        book.AddDomainEvent(
            new BookAddedEvent(
                book.Id,
                book.Title, 
                book.Author));
    
        return book;
    }

    public void Borrow()
    {
        if (!IsAvailable)
        {
            throw new InvalidOperationException("Book is already borrowed.");
        }

         base.AddDomainEvent(
            new BookBorrowedEvent(
                Id, 
                Title, 
                Description));
    }

    public void Return()
    {
        if (IsAvailable)
        {
            throw new InvalidOperationException("Book is already available.");
        }

        IsAvailable = true;
    }
        
    public void AddReview(string review)
    {
        if (string.IsNullOrWhiteSpace(review))
        {
            throw new ArgumentException("Review cannot be empty.");
        }

        _reviews.Add(review);
    }
}