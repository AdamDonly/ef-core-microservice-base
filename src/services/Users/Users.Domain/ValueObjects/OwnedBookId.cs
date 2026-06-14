namespace Users.Domain.ValueObjects;

public sealed record OwnedBookId(Guid Value)
{
    public static OwnedBookId New() => new(Guid.NewGuid());

    public static OwnedBookId From(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}
