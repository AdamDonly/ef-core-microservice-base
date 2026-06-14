using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Commands.Checkout;

public sealed record CheckoutCommand(Guid UserId) : IRequest<Result>;
