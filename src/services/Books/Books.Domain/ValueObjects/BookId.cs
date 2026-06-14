namespace Books.Domain.ValueObjects;

public sealed record BookId(Guid Value)
{
    public static BookId New() => new(Guid.NewGuid());

    public static BookId From(Guid Value) => new(Value);
}