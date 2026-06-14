using Basket.API;
using Basket.Infrastructure;
using Basket.Application;
using Basket.API.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Basket.Application.Baskets.Commands.AddItem.AddItemCommand).Assembly));
builder.Services.AddBasketInfrastructure(builder.Configuration);
builder.Services.AddBasketApplication();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

await Basket.Infrastructure.DependencyInjection.MigrateAsync(app.Services);

BasketModule.MapEndpoints(app);

app.Run();
