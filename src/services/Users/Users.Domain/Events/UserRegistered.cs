using Shared.Kernel;
using Users.Domain.ValueObjects;

namespace Users.Domain.Events;

public sealed record UserRegistered(UserId UserId, string Email, string FullName) : DomainEventBase;
