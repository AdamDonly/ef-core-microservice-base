using Basket.Application.Common;
using Basket.Domain.Repositories;
using MediatR;
using Shared.Kernel;
using BasketAggregate = Basket.Domain.Aggregates.Basket;

namespace Basket.Application.Baskets.Commands.AddItem;

internal sealed class AddItemCommandHandler(IBasketRepository repository)
    : IRequestHandler<AddItemCommand, Result<BasketDto>>
{
    public async Task<Result<BasketDto>> Handle(AddItemCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var basket = await repository.GetByUserIdAsync(request.UserId, cancellationToken);

            if (basket is null)
            {
                basket = BasketAggregate.Create(request.UserId);
                basket.AddItem(request.BookId, request.BookTitle, request.Author);
                await repository.AddAsync(basket, cancellationToken);
            }
            else
            {
                basket.AddItem(request.BookId, request.BookTitle, request.Author);
                await repository.UpdateAsync(basket, cancellationToken);
            }

            return Result<BasketDto>.Ok(ToDto(basket));
        }
        catch (DomainException ex)
        {
            return Result<BasketDto>.Fail(ex);
        }
    }

    private static BasketDto ToDto(BasketAggregate basket) =>
        new(
            basket.Id.Value,
            basket.UserId,
            basket.IsCheckedOut,
            basket.Items.Select(i => new BasketItemDto(i.Id.Value, i.BookId, i.BookTitle, i.Author))
                .ToList());
}
