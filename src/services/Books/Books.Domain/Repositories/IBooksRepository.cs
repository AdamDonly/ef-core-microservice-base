namespace Books.Domain.Repositories;

public interface IBooksRepository
{
    Task<Book?> GetByIdAsync(Guid uid, CancellationToken ct = default);

    Task<IReadOnlyList<Book>> SearchAsync(CancellationToken ct = default);

    Task<Book> AddAsync(Book book, CancellationToken ct = default);   

    Task<IReadOnlyList<Book>> SearchAsync(
        string? title,
        string? author,
        string? genre,
        CancellationToken cancellationToken = default); 
}