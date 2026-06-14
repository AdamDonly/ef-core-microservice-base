namespace Users.Application.Common;

public sealed record AddressDto(
    string Street,
    string City,
    string PostCode,
    string Country);