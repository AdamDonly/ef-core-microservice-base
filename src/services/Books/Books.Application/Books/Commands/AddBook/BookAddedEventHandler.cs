using Books.Application.Common;
using Books.Domain.Notifications;
using MediatR;

namespace Application.Books.Commands;

public sealed class BookAddedEventHandler : INotificationHandler<BookAddNotification>
{
    public Task Handle(BookAddNotification notification, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}