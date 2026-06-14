using MediatR;
using Shared.Kernel;
using Users.Application.Common;
using Users.Domain;
using Users.Domain.Repositories;
using Users.Domain.ValueObjects;

namespace Users.Application.Users.Commands.UpdateProfile;

internal sealed class UpdateProfileCommandHandler(IUserRepository repository)
    : IRequestHandler<UpdateProfileCommand, Result<UserProfileDto>>
{
    public async Task<Result<UserProfileDto>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var id = UserId.From(request.UserId);
            var profile = await repository.GetByIdAsync(id, cancellationToken);

            if (profile is null)
                throw new DomainException($"User '{request.UserId}' not found.");

            Address? address = null;
            if (!string.IsNullOrWhiteSpace(request.Street))
                address = Address.Create(request.Street!, request.City!, request.PostCode!, request.Country!);

            profile.UpdateProfile(request.FullName, address);

            await repository.UpdateAsync(profile, cancellationToken);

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
        catch (DomainException ex)
        {
            return Result<UserProfileDto>.Fail(ex);
        }
    }
}
