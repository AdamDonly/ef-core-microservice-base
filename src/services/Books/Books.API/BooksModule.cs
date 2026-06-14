using Application.Books.Queries.GetBook;
using Books.Application.Books.Commands;
using Books.Application.Books.Queries.SearchBooks;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Books.API;

public static class BooksModule
{
    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var route = "/books/";
        var group = endpoints.MapGroup(route).WithDescription("Books");

        group.MapGet("", async (string? title, string? author, string? genre, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new SearchBooksQuery(title, author, genre), ct);
            return Results.Ok(result.Payload);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetBookQuery(id), ct);

            if (!result.IsSuccess)
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status404NotFound,
                    extensions: new Dictionary<string, object?> { ["exceptionType"] = result.Error.ExceptionType });

            return Results.Ok(result.Payload);
        });

        group.MapPost("", async ([FromBody] AddBookCommand command, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);

            if (!result.IsSuccess)
                return Results.Problem(
                    detail: result.Error!.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    extensions: new Dictionary<string, object?> { ["exceptionType"] = result.Error.ExceptionType });

            return Results.Created($"{route}{result.Payload!.Id}", result.Payload);
        });

        return endpoints;
    }
}
