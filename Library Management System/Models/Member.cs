using Microsoft.AspNetCore.Identity;

namespace Library_Management_System.Models
{
    public class Member// : IdentityUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime MembershipDate { get; set; } = DateTime.Now;
        public DateTime ExpiaryDate { get; set; } = DateTime.Now.AddMonths(3); 
        //navigation property
         public ICollection<BorrowedBook>? BorrowedBooks { get; set; } = new List<BorrowedBook>();

        public bool IsActive { get; set; } = true;
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Email: {Email}, PhoneNumber: {PhoneNumber}, DateOfBirth: {DateOfBirth.ToShortDateString()}, MembershipDate: {MembershipDate.ToShortDateString()}, IsActive: {IsActive}, Number of Books: {BorrowedBooks.Count}.";
        }
    }
}
