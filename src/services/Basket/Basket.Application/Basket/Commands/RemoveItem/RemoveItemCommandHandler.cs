using Basket.Domain.Repositories;
using Basket.Domain.ValueObjects;
using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Commands.RemoveItem;

internal sealed class RemoveItemCommandHandler(IBasketRepository repository)
    : IRequestHandler<RemoveItemCommand, Result>
{
    public async Task<Result> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var basket = await repository.GetByUserIdAsync(request.UserId, cancellationToken);

            if (basket is null)
                throw new DomainException($"No active basket found for user '{request.UserId}'.");

            basket.RemoveItem(BasketItemId.From(request.ItemId));
            await repository.UpdateAsync(basket, cancellationToken);

            return Result.Ok();
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex);
        }
    }
}
