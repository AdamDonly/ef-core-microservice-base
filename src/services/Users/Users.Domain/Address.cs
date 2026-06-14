using Shared.Kernel;

namespace Users.Domain;

public sealed class Address
{
    public string Street { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string PostCode { get; private set; } = string.Empty;

    public string Country { get; private set; } = string.Empty;

    private Address() { }

    public static Address Create(string street, string city, string postCode, string country)
    {
        if (string.IsNullOrWhiteSpace(street)) throw new DomainException("Street cannot be empty.");
        if (string.IsNullOrWhiteSpace(city)) throw new DomainException("City cannot be empty.");
        if (string.IsNullOrWhiteSpace(postCode)) throw new DomainException("PostCode cannot be empty.");
        if (string.IsNullOrWhiteSpace(country)) throw new DomainException("Country cannot be empty.");

        return new Address
        {
            Street = street.Trim(),
            City = city.Trim(),
            PostCode = postCode.Trim(),
            Country = country.Trim()
        };
    }
}
