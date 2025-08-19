using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_Management_System.Contexts.Configurations
{
    public class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);
            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasData(
           new Category { Id = 1, Name = "Fantasy", Description = "Magical worlds and creatures" },
           new Category { Id = 2, Name = "Horror", Description = "Scary stories and thrillers" },
           new Category { Id = 3, Name = "Science Fiction", Description = "Futuristic technology and space" },
           new Category { Id = 4, Name = "Mystery", Description = "Crime and detective stories" },
           new Category { Id = 5, Name = "Classic", Description = "Timeless literary works" },
           new Category { Id = 6, Name = "Romance", Description = "Love and relationships" }
       );

        }

        
    }
}
