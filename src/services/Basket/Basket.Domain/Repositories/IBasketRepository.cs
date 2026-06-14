using Basket.Domain.ValueObjects;

namespace Basket.Domain.Repositories;

public interface IBasketRepository
{
    Task<Basket.Domain.Aggregates.Basket?> GetByIdAsync(BasketId id, CancellationToken cancellationToken = default);

    Task<Basket.Domain.Aggregates.Basket?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Basket.Domain.Aggregates.Basket basket, CancellationToken cancellationToken = default);

    Task UpdateAsync(Basket.Domain.Aggregates.Basket basket, CancellationToken cancellationToken = default);
}
