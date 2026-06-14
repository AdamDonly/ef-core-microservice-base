using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Basket.Infrastructure.Persistence;

internal sealed class BasketDbContext : DbContext
{
    private readonly IPublisher _publisher;

    public BasketDbContext(IPublisher publisher, DbContextOptions<BasketDbContext> options)
        : base(options)
    {
        _publisher = publisher;
    }

    public DbSet<Basket.Domain.Aggregates.Basket> Baskets => Set<Basket.Domain.Aggregates.Basket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BasketDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var events = ChangeTracker.Entries<Basket.Domain.Aggregates.Basket>()
            .Select(events => events.Entity)
            .SelectMany(a =>
            {
                var events = a.DomainEvents;
                a.ClearDomainEvents();
                return events;
            })
            .ToList();

        var result = await base.SaveChangesAsync(ct);

        foreach (var @event in events)
        {
            await _publisher.Publish(@event, ct);
        }

        return result;
    }
}
