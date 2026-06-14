using Books.Application.Common;
using MediatR;
using Shared.Kernel;

namespace Books.Application.Books.Commands;

public sealed record AddBookCommand(
    string Title,
    string Author,
    string Description,
    string Genre)
    : IRequest<Result<BookDto>>;