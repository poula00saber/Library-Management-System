using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_Management_System.Contexts.Configurations
{
    public class AuthorConfigurations : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Authors");
            builder.HasKey(a => a.Id);
            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);


            builder.Property(a => a.Biography).IsRequired().HasMaxLength(1000);
            builder.Property(a => a.BirthYear)
                .IsRequired()
                .HasColumnType("int");



            builder.HasData(
            new Author { Id = 1, Name = "J.K. Rowling", Biography = "Creator of Harry Potter series", BirthYear = 1965 },
            new Author { Id = 2, Name = "Stephen King", Biography = "Master of horror fiction", BirthYear = 1947 },
            new Author { Id = 3, Name = "George Orwell", Biography = "Author of 1984 and Animal Farm", BirthYear = 1903 },
            new Author { Id = 4, Name = "Agatha Christie", Biography = "Queen of mystery novels", BirthYear = 1890 },
            new Author { Id = 5, Name = "J.R.R. Tolkien", Biography = "Lord of the Rings author", BirthYear = 1892 },
            new Author { Id = 6, Name = "Jane Austen", Biography = "English novelist", BirthYear = 1775 }
        );
        }


    }
}
