using Books.Application.Common;
using Books.Domain.Repositories;
using MediatR;
using Shared.Kernel;

namespace Application.Books.Queries.GetBook;

internal sealed class GetBookQueryHandler(IBooksRepository repository)
    : IRequestHandler<GetBookQuery, Result<BookDto>>
{
    public async Task<Result<BookDto>> Handle(GetBookQuery request, CancellationToken token)
    {
        var book = await repository.GetByIdAsync(request.id, token);

        if (book is null)
            return Result<BookDto>.Fail($"Book '{request.id}' not found.");

        return Result<BookDto>.Ok(new BookDto(
            book.Id.Value,
            book.Title,
            book.Author,
            book.Description,
            book.Genre.Value,
            book.IsAvailable));
    }
}
