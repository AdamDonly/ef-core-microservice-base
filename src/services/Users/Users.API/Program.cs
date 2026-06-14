using Users.API;
using Users.API.Common;
using Users.Infrastructure;
using Users.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Users.Application.Users.Commands.RegisterUser.RegisterUserCommand).Assembly));
builder.Services.AddUserInfrastructure(builder.Configuration);
builder.Services.AddUserApplication();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

await Users.Infrastructure.DependencyInjection.MigrateAsync(app.Services);

UsersModule.MapEndpoints(app);

app.Run();
