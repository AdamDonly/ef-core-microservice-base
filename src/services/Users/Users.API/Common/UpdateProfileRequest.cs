namespace Users.API.Common;

public sealed record UpdateProfileRequest(
    string FullName,
    string? Street,
    string? City,
    string? PostCode,
    string? Country);