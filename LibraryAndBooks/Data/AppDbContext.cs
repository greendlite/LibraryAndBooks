using LibraryAndBooks.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAndBooks.API.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Library> Libraries { get; set; }
        public DbSet<Book> Books { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Связь Library c Book через FK LibraryId
            modelBuilder.Entity<Book>()
                .HasOne<Library>()      // у Book есть связь с Library по FK
                .WithMany(l => l.Books) // у Library есть коллекция Books
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Cascade); // каскадное удаление
        }

    }
}
