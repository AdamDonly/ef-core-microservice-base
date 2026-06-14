using Books.Domain.Repositories;
using Books.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Books.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBooksInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BooksDb")
            ?? throw new InvalidOperationException("Connection string 'BooksDb' is not configured.");

        services.AddDbContext<BooksDbContext>(opts => opts.UseNpgsql(connectionString));

        services.AddScoped<IBooksRepository, BooksRepository>();

        return services;
    }

    public static async Task MigrateAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BooksDbContext>();
        await db.Database.MigrateAsync();
    }

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BooksDbContext>();
        await BooksSeeder.SeedAsync(db);
    }
}
