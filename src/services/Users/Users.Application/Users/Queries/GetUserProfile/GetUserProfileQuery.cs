using MediatR;
using Shared.Kernel;
using Users.Application.Common;

namespace Users.Application.Users.Queries.GetUserProfile;

public sealed record GetUserProfileQuery(Guid UserId) : IRequest<Result<UserProfileDto>>;
