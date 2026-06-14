namespace Basket.Application.Common;

public sealed record BasketDto(
    Guid Id,
    Guid UserId,
    bool IsCheckedOut,
    IReadOnlyList<BasketItemDto> Items);


