using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_Management_System.Contexts.Configurations
{
    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");

            builder.HasKey(b => b.Id);
            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();


            builder.Property(b => b.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(b => b.ISBN)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(b => b.PublishedYear)
                   .IsRequired();


            builder.Property(b => b.IsAvailable).IsRequired()
                   .HasDefaultValue(true);

            builder.HasOne(b => b.Category)
                   .WithMany(c => c.Books)
                   .HasForeignKey(b => b.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of categories if books exist
            builder.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);// Prevent deletion of authors if books exist



            builder.HasData(
              new Book { Id = 1, Title = "Harry Potter and the Philosopher's Stone", ISBN = "9780747532743", PublishedYear = 1997, CategoryId = 1, AuthorId = 1, IsAvailable = true },
              new Book { Id = 2, Title = "The Shining", ISBN = "9780307743657", PublishedYear = 1977, CategoryId = 2, AuthorId = 2, IsAvailable = true },
              new Book { Id = 3, Title = "1984", ISBN = "9780451524935", PublishedYear = 1949, CategoryId = 3, AuthorId = 3, IsAvailable = false },
              new Book { Id = 4, Title = "Murder on the Orient Express", ISBN = "9780062073501", PublishedYear = 1934, CategoryId = 4, AuthorId = 4, IsAvailable = true },
              new Book { Id = 5, Title = "The Hobbit", ISBN = "9780547928227", PublishedYear = 1937, CategoryId = 1, AuthorId = 5, IsAvailable = true },
              new Book { Id = 6, Title = "Pride and Prejudice", ISBN = "9781503290563", PublishedYear = 1813, CategoryId = 6, AuthorId = 6, IsAvailable = false }
          );

        }


    }
}
