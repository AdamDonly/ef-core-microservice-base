using Shared.Kernel;

namespace Basket.Application.Common;

public sealed record BasketErrors
{
    public readonly static Error EmptyBasket = new (
        "Basket is empty.", 
        default, 
        nameof(EmptyBasket));
}