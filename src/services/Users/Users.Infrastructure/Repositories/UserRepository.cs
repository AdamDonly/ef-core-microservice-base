using Microsoft.EntityFrameworkCore;
using Users.Domain;
using Users.Domain.Repositories;
using Users.Domain.ValueObjects;
using Users.Infrastructure.Persistence;

namespace Users.Infrastructure.Repositories;

internal sealed class UserRepository(UsersDbContext dbContext) : IUserRepository
{
    public async Task<UserProfile?> GetByIdAsync(UserId id, CancellationToken cancellationToken = default) =>
        await dbContext.UserProfiles.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default) =>
        await dbContext.UserProfiles.AnyAsync(u => u.Email == email, cancellationToken);

    public async Task AddAsync(UserProfile userProfile, CancellationToken cancellationToken = default)
    {
        await dbContext.UserProfiles.AddAsync(userProfile, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        userProfile.ClearDomainEvents();
    }

    public async Task UpdateAsync(UserProfile userProfile, CancellationToken cancellationToken = default)
    {
        dbContext.UserProfiles.Update(userProfile);
        await dbContext.SaveChangesAsync(cancellationToken);
        userProfile.ClearDomainEvents();
    }
}
