using Basket.Application.Baskets.Commands.AddItem;
using Basket.Application.Baskets.Commands.Checkout;
using Basket.Application.Baskets.Commands.RemoveItem;
using Basket.Application.Baskets.Queries.GetBasket;
using Basket.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Basket.API;

public static class BasketModule
{
    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/basket/").WithDescription("Basket");

        group.MapGet("{userId:guid}", async (Guid userId, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetBasketQuery(userId), ct);

            if (!result.IsSuccess)
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status404NotFound,
                    extensions: new Dictionary<string, object?> { ["exceptionType"] = result.Error.ExceptionType });
            }

            return Results.Ok(result.Payload);
        });

        group.MapPost("{userId:guid}/items", async (
            Guid userId,
            [FromBody] AddItemRequest body,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new AddItemCommand(userId, body.BookId, body.BookTitle, body.Author), ct);

            if (!result.IsSuccess)
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    extensions: new Dictionary<string, object?> { ["exceptionType"] = result.Error.ExceptionType });
            }

            return Results.Ok(result.Payload);
        });

        group.MapDelete("{userId:guid}/items/{itemId:guid}", async (
            Guid userId,
            Guid itemId,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new RemoveItemCommand(userId, itemId), ct);

            if (!result.IsSuccess)
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status404NotFound,
                    extensions: new Dictionary<string, object?> { ["exceptionType"] = result.Error.ExceptionType });
            }

            return Results.NoContent();
        });

        group.MapPost("{userId:guid}/checkout", async (Guid userId, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new CheckoutCommand(userId), ct);

            if (!result.IsSuccess)
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status404NotFound,
                    extensions: new Dictionary<string, object?> { ["exceptionType"] = result.Error.ExceptionType });
            }
            
            return Results.Accepted();
        });

        return endpoints;
    }
}
