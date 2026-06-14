using Shared.Kernel;

namespace Users.Domain.ValueObjects;

public sealed class Email //: ValueObject
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Email cannot be empty.");

        if (!value.Contains('@'))
            throw new DomainException($"'{value}' is not a valid email address.");

        return new Email(value.Trim().ToLowerInvariant());
    }

    // protected override IEnumerable<object?> GetEqualityComponents()
    // {
    //     yield return Value;
    // }

    public override string ToString() => Value;
}
