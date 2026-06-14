namespace Contracts;

public sealed record BasketCheckedOut(
    Guid BasketId,
    Guid UserId,
    IReadOnlyList<BasketCheckedOutItem> Items,
    DateTime CheckedOutAt);