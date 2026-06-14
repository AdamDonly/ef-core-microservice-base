using MediatR;
using Shared.Kernel;
using Users.Domain.Repositories;
using Users.Domain.ValueObjects;

namespace Users.Application.Users.Commands.AddOwnedBooks;

internal sealed class AddOwnedBooksCommandHandler(IUserRepository repository)
    : IRequestHandler<AddOwnedBooksCommand, Result>
{
    public async Task<Result> Handle(AddOwnedBooksCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await repository.GetByIdAsync(UserId.From(request.UserId), cancellationToken);

            if (user is null)
            {
                throw new DomainException($"User '{request.UserId}' not found.");
            }

            foreach (var item in request.Items)
            {
                user.AddOwnedBook(item.BookId, item.BookTitle, item.Author);
            }

            await repository.UpdateAsync(user, cancellationToken);

            return Result.Ok();
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex);
        }
    }
}
