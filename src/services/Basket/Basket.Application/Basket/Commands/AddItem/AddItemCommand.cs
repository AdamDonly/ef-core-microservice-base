using Basket.Application.Common;
using MediatR;
using Shared.Kernel;

namespace Basket.Application.Baskets.Commands.AddItem;

public sealed record AddItemCommand(Guid UserId, Guid BookId, string BookTitle, string Author) : IRequest<Result<BasketDto>>;
