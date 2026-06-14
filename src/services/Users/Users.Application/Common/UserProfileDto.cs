namespace Users.Application.Common;

public sealed record UserProfileDto(
    Guid Id,
    string Email,
    string FullName,
    AddressDto? Address);


