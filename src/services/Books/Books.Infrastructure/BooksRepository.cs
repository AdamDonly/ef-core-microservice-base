using Books.Domain;
using Books.Domain.Repositories;
using Books.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure;

internal sealed class BooksRepository(BooksDbContext dbContext)
    : IBooksRepository
{
    public async Task<IReadOnlyList<Book>> SearchAsync(
        string? title,
        string? author,
        string? genre,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title)) 
        {
            query = query.Where(b => EF.Functions.ILike(b.Title, $"%{title}%"));
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            query = query.Where(b => EF.Functions.ILike(b.Author, $"%{author}%"));
        }

        if (!string.IsNullOrWhiteSpace(genre)) {
            query = query.Where(b => b.Genre == Genre.From(genre));
        }

        return await query.ToListAsync(cancellationToken);
    }

    // will need to generic type aggregate<T> in order to be able to use BookId value type here
    public async Task<Book?> GetByIdAsync(Guid uid, CancellationToken ct = default)
        => await dbContext.Books.FirstOrDefaultAsync(b => b.Id == BookId.From(uid), ct);
        
    public async Task<IReadOnlyList<Book>> SearchAsync(CancellationToken ct = default)
        => await dbContext.Books.ToListAsync(ct);
    
    public async Task<Book> AddAsync(Book book, CancellationToken ct = default)
    {
        await dbContext.AddAsync(book, ct);
        await dbContext.SaveChangesAsync(ct);
        return book;
    }
}