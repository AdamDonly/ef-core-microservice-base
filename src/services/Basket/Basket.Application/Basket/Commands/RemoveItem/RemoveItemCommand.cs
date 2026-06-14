using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Commands.RemoveItem;

public sealed record RemoveItemCommand(Guid UserId, Guid ItemId) : IRequest<Result>;
