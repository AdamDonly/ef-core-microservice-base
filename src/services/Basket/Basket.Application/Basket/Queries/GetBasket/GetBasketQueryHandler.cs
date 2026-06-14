using Basket.Application.Common;
using Basket.Domain.Repositories;
using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Queries.GetBasket;

internal sealed class GetBasketQueryHandler(IBasketRepository repository)
    : IRequestHandler<GetBasketQuery, Result<BasketDto>>
{
    public async Task<Result<BasketDto>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        var basket = await repository.GetByUserIdAsync(request.UserId, cancellationToken);

        if (basket is null)
        {
            return Result<BasketDto>.Fail(BasketErrors.EmptyBasket);         
        }

        return Result<BasketDto>.Ok(new BasketDto(
            basket.Id.Value,
            basket.UserId,
            basket.IsCheckedOut,
            basket.Items.Select(i => new BasketItemDto(i.Id.Value, i.BookId, i.BookTitle, i.Author)).ToList()));
    }
}
