namespace Basket.Domain.ValueObjects;

public sealed record BasketItemId(Guid Value)
{
    public static BasketItemId New() => new(Guid.NewGuid());

    public static BasketItemId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
