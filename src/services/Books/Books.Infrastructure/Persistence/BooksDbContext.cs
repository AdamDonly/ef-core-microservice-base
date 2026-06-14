using Books.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure;

internal sealed class BooksDbContext : DbContext
{
    private readonly IPublisher _publisher;

    public BooksDbContext(IPublisher publisher, DbContextOptions<BooksDbContext> options)
        : base(options)
    {
        _publisher = publisher;
    }

    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BooksDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var events = ChangeTracker.Entries<Book>()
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