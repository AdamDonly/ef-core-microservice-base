using Basket.Application.Common;
using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Queries.GetBasket;

public sealed record GetBasketQuery(Guid UserId) : IRequest<Result<BasketDto>>;
