using Books.Application.Common;
using Books.Domain.Repositories;
using MediatR;
using Shared.Kernel;

namespace Books.Application.Books.Queries.SearchBooks;

internal sealed class SearchBooksQueryHandler(IBooksRepository repository)
    : IRequestHandler<SearchBooksQuery, Result<IReadOnlyList<BookDto>>>
{
    public async Task<Result<IReadOnlyList<BookDto>>> Handle(SearchBooksQuery request, CancellationToken cancellationToken)
    {
        var books = await repository.SearchAsync(request.Title, request.Author, request.Genre, cancellationToken);

        var dtos = books.Select(b => new BookDto(
            b.Id.Value,
            b.Title,
            b.Author,
            b.Description,
            b.Genre.Value,
            b.IsAvailable)).ToList();

        return Result<IReadOnlyList<BookDto>>.Ok(dtos);
    }
}
