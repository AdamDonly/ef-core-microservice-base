using Books.API;
using Books.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Books.Application.Books.Commands.AddBookCommand).Assembly));
builder.Services.AddBooksInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await Books.Infrastructure.DependencyInjection.MigrateAsync(app.Services);
await Books.Infrastructure.DependencyInjection.SeedAsync(app.Services);

app.UseHttpsRedirection();

BooksModule.MapEndpoints(app);

app.Run();