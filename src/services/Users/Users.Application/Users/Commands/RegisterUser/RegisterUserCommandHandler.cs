using MediatR;
using Shared.Kernel;
using Users.Application.Common;
using Users.Domain;
using Users.Domain.Repositories;
using Users.Domain.ValueObjects;

namespace Users.Application.Users.Commands.RegisterUser;

internal sealed class RegisterUserCommandHandler(
    IUserRepository repository)
    : IRequestHandler<RegisterUserCommand, Result<UserProfileDto>>
{
    public async Task<Result<UserProfileDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var email = Email.From(request.Email);

        if (await repository.ExistsByEmailAsync(email, cancellationToken))
        {
            return Result<UserProfileDto>.Fail(UsersErrors.EmailTaken);
        }

        var profile = UserProfile.Create(request.Email, request.FullName);

        await repository.AddAsync(profile, cancellationToken);

        return Result<UserProfileDto>.Ok(ToDto(profile));
    }

    private static UserProfileDto ToDto(UserProfile profile) =>
        new(
            profile.Id.Value,
            profile.Email.Value,
            profile.FullName,
            profile.Address is null ? null : new AddressDto(
                profile.Address.Street,
                profile.Address.City,
                profile.Address.PostCode,
                profile.Address.Country));
}
