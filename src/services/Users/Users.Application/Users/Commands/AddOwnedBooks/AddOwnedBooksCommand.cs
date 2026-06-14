using MediatR;
using Shared.Kernel;

namespace Users.Application.Users.Commands.AddOwnedBooks;

public sealed record AddOwnedBooksCommand(
    Guid UserId,
    IReadOnlyList<OwnedBookItem> Items) : IRequest<Result>;

public sealed record OwnedBookItem(Guid BookId, string BookTitle, string Author);
