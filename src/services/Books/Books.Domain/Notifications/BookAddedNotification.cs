using MediatR;

namespace Books.Domain.Notifications;

public sealed record BookAddNotification(Guid id, string title, string author) : INotification;