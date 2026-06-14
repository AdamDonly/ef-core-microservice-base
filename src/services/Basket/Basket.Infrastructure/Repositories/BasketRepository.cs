using Basket.Domain.Repositories;
using Basket.Domain.ValueObjects;
using Basket.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Basket.Infrastructure.Repositories;

internal sealed class BasketRepository(BasketDbContext dbContext) : IBasketRepository
{
    public async Task<Basket.Domain.Aggregates.Basket?> GetByIdAsync(BasketId id, CancellationToken cancellationToken = default) =>
        await dbContext.Baskets
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<Basket.Domain.Aggregates.Basket?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Baskets
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.UserId == userId && !b.IsCheckedOut, cancellationToken);

    public async Task AddAsync(Basket.Domain.Aggregates.Basket basket, CancellationToken cancellationToken = default)
    {
        await dbContext.Baskets.AddAsync(basket, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        basket.ClearDomainEvents();
    }

    public async Task UpdateAsync(Basket.Domain.Aggregates.Basket basket, CancellationToken cancellationToken = default)
    {
        dbContext.Baskets.Update(basket);
        await dbContext.SaveChangesAsync(cancellationToken);
        basket.ClearDomainEvents();
    }
}
