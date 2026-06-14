using Books.Application.Common;
using MediatR;
using Shared.Kernel;

namespace Books.Application.Books.Queries.SearchBooks;

public sealed record SearchBooksQuery(
    string? Title,
    string? Author,
    string? Genre) : IRequest<Result<IReadOnlyList<BookDto>>>;
