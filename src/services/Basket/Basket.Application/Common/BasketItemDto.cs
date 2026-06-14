namespace Basket.Application.Common;

public sealed record BasketItemDto(Guid Id, Guid BookId, string BookTitle, string Author);