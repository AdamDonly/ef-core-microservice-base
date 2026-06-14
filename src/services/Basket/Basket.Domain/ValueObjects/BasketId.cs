namespace Basket.Domain.ValueObjects;

public sealed record BasketId(Guid Value)
{
    public static BasketId New() => new(Guid.NewGuid());

    public static BasketId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
