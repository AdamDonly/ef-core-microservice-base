using MediatR;
using Shared.Kernel;
using Users.Application.Common;

namespace Users.Application.Users.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string FullName) : IRequest<Result<UserProfileDto>>;
