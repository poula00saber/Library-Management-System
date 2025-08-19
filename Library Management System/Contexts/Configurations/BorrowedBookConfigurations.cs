using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_Management_System.Contexts.Configurations
{
    public class BorrowedBookConfigurations : IEntityTypeConfiguration<BorrowedBook>
    {
        public void Configure(EntityTypeBuilder<BorrowedBook> builder)
        {
            builder.ToTable("BorrowedBooks");

            builder.HasKey(x => x.Id);

            builder.Property(m => m.Id)
                .ValueGeneratedOnAdd();
            builder.Property(b => b.BorrowDate)
                .IsRequired()
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");
            builder.Property(b => b.IsReturned).HasDefaultValue(false);
            builder.Property(b => b.ReturnDate)
                .IsRequired(false)
                .HasColumnType("datetime")
                .HasDefaultValue(null);

            builder.HasOne(bb => bb.Book)
                .WithMany(b => b.borrowedBooks)
                .HasForeignKey(bb => bb.BookId)
                .OnDelete(DeleteBehavior.Cascade); // Delete borrowed records if the book is deleted

            builder.HasOne(bb => bb.Member)
                .WithMany(m => m.BorrowedBooks)
                .HasForeignKey(bb => bb.MemberId)
                .OnDelete(DeleteBehavior.Cascade); // Delete borrowed records if the member is deleted

            builder.HasData(
           new BorrowedBook { Id = 1, BookId = 1, MemberId = 1, BorrowDate =  new DateTime(2025, 8, 10), ReturnDate = null, IsReturned = false },
           new BorrowedBook { Id = 2, BookId = 3, MemberId = 2, BorrowDate =  new DateTime(2025, 8, 11), ReturnDate = null, IsReturned = false },
           new BorrowedBook { Id = 3, BookId = 6, MemberId = 4, BorrowDate =  new DateTime(2025, 8, 12), ReturnDate = null, IsReturned = false },
           new BorrowedBook { Id = 4, BookId = 2, MemberId = 3, BorrowDate =  new DateTime(2025, 8, 13), ReturnDate = new DateTime(2025, 8, 19), IsReturned = true },
           new BorrowedBook { Id = 5, BookId = 4, MemberId = 5, BorrowDate =  new DateTime(2025, 8, 14), ReturnDate = null, IsReturned = false },
           new BorrowedBook { Id = 6, BookId = 5, MemberId = 6, BorrowDate = new DateTime(2025, 8, 15), ReturnDate = new DateTime(2025, 8, 18), IsReturned = true }
       );
        }


    }
}
