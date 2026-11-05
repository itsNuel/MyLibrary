using Microsoft.EntityFrameworkCore;
using MyLibrary.Models;

namespace MyLibrary.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
            
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Student> Students {get; set; } 
        public DbSet<Borrowing> Borrowings { get; set; }
    }
}