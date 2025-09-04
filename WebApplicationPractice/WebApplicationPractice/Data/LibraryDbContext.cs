using Microsoft.EntityFrameworkCore;
using LibraryManagementActivity.Models;


namespace LibraryManagementActivity.Data
{
    public class LibraryDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
            .HasMany(b => b.BorrowedBy)
            .WithMany(u => u.BorrowedBooks)
            .UsingEntity(j => j.ToTable("BookUsers")); 
        }
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
        
    }
}
