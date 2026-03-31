using BookAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Data;

public sealed class BookDbContext(DbContextOptions<BookDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("category");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Id)
                .ValueGeneratedOnAdd();
            entity.Property(category => category.Name)
                .HasMaxLength(120);

            entity.HasIndex(category => category.Name)
                .IsUnique();
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("book");
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Id)
                .ValueGeneratedOnAdd();
            entity.Property(book => book.Title)
                .HasMaxLength(200);

            entity.Property(book => book.Author)
                .HasMaxLength(120);

            entity.Property(book => book.Description)
                .HasMaxLength(1000);

            entity.Property(book => book.ImagePath)
                .HasMaxLength(260);

            entity.Property(book => book.Price)
                .HasPrecision(18, 2);

            entity.HasOne(book => book.Category)
                .WithMany(category => category.Books)
                .HasForeignKey(book => book.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
