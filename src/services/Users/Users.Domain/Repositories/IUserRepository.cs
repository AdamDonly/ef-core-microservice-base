using Users.Domain.ValueObjects;

namespace Users.Domain.Repositories;

public interface IUserRepository
{
    Task<UserProfile?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserProfile userProfile, CancellationToken cancellationToken = default);
}
