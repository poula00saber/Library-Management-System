using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_Management_System.Contexts.Configurations
{
    public class MemberConfigurations : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.ToTable("Members");
            builder.HasKey(m => m.Id);

            builder.Property(m => m.UserName)
              .IsRequired()
              .HasMaxLength(100);

            builder.Property(m => m.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(m => m.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(m => m.DateOfBirth)
                   .IsRequired();

            builder.Property(m => m.MembershipDate)
                   .IsRequired();

            builder.Property(m => m.ExpiaryDate)
                   .IsRequired();


            builder
    .Property(m => m.MembershipDate)
    .HasDefaultValueSql("GETDATE()");

            builder
                .Property(m => m.ExpiaryDate)
                .HasDefaultValueSql("DATEADD(MONTH, 3, GETDATE())");






            //    builder.HasData(
            //    new Member
            //    {
            //        UserName = "Sarah Johnson",
            //        Email = "sarah.johnson@example.com",
            //        PhoneNumber = "+1 (555) 123-4567",
            //        DateOfBirth = new DateTime(1985, 5, 15),
            //        MembershipDate = new DateTime(2025, 6, 19),
            //        ExpiaryDate = new DateTime(2025, 9, 19),
            //        IsActive = true,
            //    },
            //    new Member
            //    {
            //        UserName = "Michael Chen",
            //        Email = "michael.chen@example.com",
            //        PhoneNumber = "+1 (555) 987-6543",
            //        DateOfBirth = new DateTime(1992, 8, 22),
            //        MembershipDate = new DateTime(2025, 7, 19),
            //        ExpiaryDate = new DateTime(2025, 10, 19),
            //        IsActive = true,
            //    },
            //    new Member
            //    {
            //        UserName = "Emma Rodriguez",
            //        Email = "emma.rodriguez@example.com",
            //        PhoneNumber = "+1 (555) 456-7890",
            //        DateOfBirth = new DateTime(1978, 11, 3),
            //        MembershipDate = new DateTime(2025, 8, 19),
            //        ExpiaryDate = new DateTime(2025, 11, 19),
            //        IsActive = true,
            //    },
            //    new Member
            //    {
            //        UserName = "David Kim",
            //        Email = "david.kim@example.com",
            //        PhoneNumber = "+1 (555) 789-0123",
            //        DateOfBirth = new DateTime(1995, 2, 28),
            //        MembershipDate = new DateTime(2025, 8, 5),
            //        ExpiaryDate = new DateTime(2025, 11, 5),
            //        IsActive = true,
            //    },
            //    new Member
            //    {
            //        UserName = "Olivia Smith",
            //        Email = "olivia.smith@example.com",
            //        PhoneNumber = "+1 (555) 234-5678",
            //        DateOfBirth = new DateTime(1982, 7, 10),
            //        MembershipDate = new DateTime(2024, 6, 19),
            //        ExpiaryDate = new DateTime(2024, 8, 19),
            //        IsActive = false,
            //    },
            //    new Member
            //    {

            //        UserName = "James Wilson",
            //        Email = "james.wilson@example.com",
            //        PhoneNumber = "+1 (555) 876-5432",
            //        DateOfBirth = new DateTime(1990, 4, 5),
            //        MembershipDate = new DateTime(2024, 11, 11),
            //        ExpiaryDate = new DateTime(2025, 2, 11),
            //        IsActive = false,
            //    }
            //);

        }


    }
}
