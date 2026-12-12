using Microsoft.EntityFrameworkCore;
using MyLibrary.Models;

namespace MyLibrary.Data
{
    // Adds a few sample books and students when the tables are empty,
    // so a new or reset database (such as on the free hosting plan) is ready for a demo.
    public static class SampleDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();

            if (!await context.Books.AnyAsync())
            {
                context.Books.AddRange(
                    new Book { Title = "Pride and Prejudice", Author = "Jane Austen", Genre = "Romance", Price = 12.99 },
                    new Book { Title = "Frankenstein", Author = "Mary Shelley", Genre = "Horror", Price = 10.50 },
                    new Book { Title = "The Adventures of Sherlock Holmes", Author = "Arthur Conan Doyle", Genre = "Mystery", Price = 14.25 },
                    new Book { Title = "Moby-Dick", Author = "Herman Melville", Genre = "Adventure", Price = 16.00 },
                    new Book { Title = "The Time Machine", Author = "H. G. Wells", Genre = "Science Fiction", Price = 9.75 });
            }

            if (!await context.Students.AnyAsync())
            {
                context.Students.AddRange(
                    new Student { FirstName = "Ava", LastName = "Thompson", Email = "ava.thompson@example.com" },
                    new Student { FirstName = "Liam", LastName = "Chen", Email = "liam.chen@example.com" },
                    new Student { FirstName = "Sofia", LastName = "Martinez", Email = "sofia.martinez@example.com" },
                    new Student { FirstName = "Noah", LastName = "Okafor", Email = "noah.okafor@example.com" });
            }

            await context.SaveChangesAsync();
        }
    }
}