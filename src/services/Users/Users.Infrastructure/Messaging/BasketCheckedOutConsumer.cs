using Contracts;
using MassTransit;
using MediatR;
using Users.Application.Users.Commands.AddOwnedBooks;

namespace Users.Infrastructure.Messaging;

public sealed class BasketCheckedOutConsumer(IMediator mediator) : IConsumer<BasketCheckedOut>
{
    public async Task Consume(ConsumeContext<BasketCheckedOut> context)
    {
        var message = context.Message;

        var command = new AddOwnedBooksCommand(
            message.UserId,
            message.Items.Select(i => new OwnedBookItem(i.BookId, i.BookTitle, i.Author)).ToList());

        await mediator.Send(command, context.CancellationToken);
    }
}
