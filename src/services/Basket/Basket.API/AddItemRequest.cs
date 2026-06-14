namespace Basket.API;

public sealed record AddItemRequest(Guid BookId, string BookTitle, string Author);