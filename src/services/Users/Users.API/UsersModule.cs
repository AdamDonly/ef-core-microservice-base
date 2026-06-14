using Users.Application.Users.Commands.RegisterUser;
using Users.Application.Users.Commands.UpdateProfile;
using Users.Application.Users.Queries.GetUserProfile;
using Users.API.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Users.Application.Common;

namespace Users.API;

public static class UsersModule
{
    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var users = endpoints.MapGroup("/users/").WithDescription("Users");

        users.MapPost("/register", async (RegisterUserCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);

            if (!result.IsSuccess)
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status409Conflict);
            }

            return Results.Created($"/users/{result.Payload!.Id}/profile", result.Payload);
        });

        users.MapGet("/{id:guid}/profile", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetUserProfileQuery(id), ct);

            if (!result.IsSuccess) 
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status404NotFound);
            }

            return Results.Ok(result.Payload);
        });

        users.MapPut("/{id:guid}/profile", async (
            Guid id,
            [FromBody] UpdateProfileRequest body,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(
                new UpdateProfileCommand(
                    id, 
                    body.FullName, 
                    body.Street, 
                    body.City, 
                    body.PostCode, 
                    body.Country), 
                ct);

            if (!result.IsSuccess)
            {
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status404NotFound);
            }

            return Results.Ok(result.Payload);
        });

        return endpoints;
    }
}
