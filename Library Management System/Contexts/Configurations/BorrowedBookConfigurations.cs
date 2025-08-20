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
            builder.Property(b => b.MemberId).HasColumnType("nvarchar(450)")
                .IsRequired(); // Assuming MemberId is a string, adjust as necessary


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

       //     builder.HasData(
       //    new BorrowedBook { BookId = 1,MemberId="38dac703-33e7-44c5-9169-d3400a675199",  Id = 1, BorrowDate = new DateTime(2025, 8, 10), ReturnDate = null, IsReturned = false },
       //    new BorrowedBook { BookId = 3,MemberId="603b9660-e7fa-488c-aeff-2041d4337379",  Id = 2, BorrowDate = new DateTime(2025, 8, 11), ReturnDate = null, IsReturned = false },
       //    new BorrowedBook { BookId = 6,MemberId="72eaba5f-6b50-4014-a651-671955e9e4ee",  Id = 4, BorrowDate = new DateTime(2025, 8, 12), ReturnDate = null, IsReturned = false },
       //    new BorrowedBook { BookId = 2,MemberId="a2bd19dd-e338-49e7-a5c0-d1b0d2c7d022",  Id = 3, BorrowDate = new DateTime(2025, 8, 13), ReturnDate = new DateTime(2025, 8, 19), IsReturned = true },
       //    new BorrowedBook { BookId = 4,MemberId="f29be013-e255-401d-ab68-fa7d417123c6",  Id = 5, BorrowDate = new DateTime(2025, 8, 14), ReturnDate = null, IsReturned = false },
       //    new BorrowedBook { BookId = 5,MemberId= "fcc7d9f3-39a9-4361-a08e-b3b3dca012aa",  Id = 6, BorrowDate = new DateTime(2025, 8, 15), ReturnDate = new DateTime(2025, 8, 18), IsReturned = true }
       //);
        }


    }
}
