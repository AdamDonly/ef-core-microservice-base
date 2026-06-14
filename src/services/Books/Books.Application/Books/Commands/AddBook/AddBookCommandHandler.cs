using Books.Application.Common;
using Books.Domain;
using Books.Domain.Repositories;
using MediatR;
using Shared.Kernel;

namespace Books.Application.Books.Commands;

internal sealed class AddBookCommandHandler(IBooksRepository repository)
    : IRequestHandler<AddBookCommand, Result<BookDto>>
{
    public async Task<Result<BookDto>> Handle(AddBookCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var genre = Genre.From(request.Genre);
            var book = Book.Create(request.Title, request.Author, request.Description, genre);

            await repository.AddAsync(book, cancellationToken);

            return Result<BookDto>.Ok(new BookDto(
                book.Id.Value,
                book.Title,
                book.Author,
                book.Description,
                book.Genre.Value,
                book.IsAvailable));
        }
        catch (DomainException ex)
        {
            return Result<BookDto>.Fail(ex);
        }
    }
}
