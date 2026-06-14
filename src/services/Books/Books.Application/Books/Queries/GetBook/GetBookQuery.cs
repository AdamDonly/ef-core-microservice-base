using Books.Application.Common;
using MediatR;
using Shared.Kernel;

namespace Application.Books.Queries.GetBook;

public sealed record GetBookQuery(Guid id) : IRequest<Result<BookDto>>;