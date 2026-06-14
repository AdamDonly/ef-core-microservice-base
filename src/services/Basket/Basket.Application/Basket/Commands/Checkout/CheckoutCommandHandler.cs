using Basket.Domain.Repositories;
using Contracts;
using MassTransit;
using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Commands.Checkout;

internal sealed class CheckoutCommandHandler(
    IBasketRepository repository,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<CheckoutCommand, Result>
{
    public async Task<Result> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var basket = await repository.GetByUserIdAsync(request.UserId, cancellationToken);

            if (basket is null)
                throw new DomainException($"No active basket found for user '{request.UserId}'.");

            basket.Checkout();
            await repository.UpdateAsync(basket, cancellationToken);

            var message = new BasketCheckedOut(
                basket.Id.Value,
                basket.UserId,
                [.. basket.Items.Select(i => new BasketCheckedOutItem(i.BookId, i.BookTitle, i.Author))],
                DateTime.UtcNow);

            await publishEndpoint.Publish(message, cancellationToken);

            return Result.Ok();
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex);
        }
    }
}
