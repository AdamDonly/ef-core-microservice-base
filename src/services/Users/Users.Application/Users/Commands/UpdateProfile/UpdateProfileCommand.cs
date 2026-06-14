using MediatR;
using Shared.Kernel;
using Users.Application.Common;

namespace Users.Application.Users.Commands.UpdateProfile;

public sealed record UpdateProfileCommand(
    Guid UserId,
    string FullName,
    string? Street,
    string? City,
    string? PostCode,
    string? Country) : IRequest<Result<UserProfileDto>>;
