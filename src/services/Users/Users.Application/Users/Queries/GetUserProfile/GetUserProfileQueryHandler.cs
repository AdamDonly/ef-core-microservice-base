using MediatR;
using Shared.Kernel;
using Users.Application.Common;
using Users.Domain.Repositories;
using Users.Domain.ValueObjects;

namespace Users.Application.Users.Queries.GetUserProfile;

internal sealed class GetUserProfileQueryHandler(IUserRepository repository)
    : IRequestHandler<GetUserProfileQuery, Result<UserProfileDto>>
{
    public async Task<Result<UserProfileDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await repository.GetByIdAsync(UserId.From(request.UserId), cancellationToken);

        if (profile is null)
            return Result<UserProfileDto>.Fail($"User '{request.UserId}' not found.");

        return Result<UserProfileDto>.Ok(new UserProfileDto(
            profile.Id.Value,
            profile.Email.Value,
            profile.FullName,
            profile.Address is null ? null : new AddressDto(
                profile.Address.Street,
                profile.Address.City,
                profile.Address.PostCode,
                profile.Address.Country)));
    }
}
