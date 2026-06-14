using Books.Domain;
using Microsoft.EntityFrameworkCore;

namespace Books.Infrastructure.Persistence;

internal static class BooksSeeder
{

    internal static async Task SeedAsync(BooksDbContext context)
    {
        if (await context.Books.AnyAsync())
        {
            return;
        }

        var books = new List<Book>
        {
            Book.Create("Test Book 1", "Test Tester", "A test book one for the collection", Genre.Fiction),
            Book.Create("Different book", "Test Tester", "Another test record", Genre.Mystery),
            Book.Create("Some Kids book", "Some Person", "Kids can read?", Genre.Children),
            Book.Create("A book about me", "Adam", "A book about my wonderful existence...", Genre.Biography),
        };

        foreach (var b in books)
        {
            await context.Books.AddAsync(b);
            b.ClearDomainEvents();
        }

        await context.SaveChangesAsync();
    }
}