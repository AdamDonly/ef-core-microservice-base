using Basket.Domain.ValueObjects;
using Shared.Kernel;

namespace Basket.Domain.Events;

public sealed record BasketCheckedOutEvent(BasketId BasketId, Guid UserId) : DomainEventBase;
