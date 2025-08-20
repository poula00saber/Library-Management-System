using Microsoft.AspNetCore.Identity;

namespace Library_Management_System.Models
{
    public class Member : IdentityUser
    {
        // public int Id { get; set; }
        //public string Name { get; set; }
        // public string Email { get; set; }
        //public string PhoneNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime MembershipDate { get; set; }// = DateTime.Now;
        public DateTime ExpiaryDate { get; set; } //= DateTime.Now.AddMonths(3); 
        public bool IsActive { get; set; } = true;
        //navigation property
        public ICollection<BorrowedBook>? BorrowedBooks { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {UserName}, Email: {Email}, PhoneNumber: {PhoneNumber}, DateOfBirth: {DateOfBirth.ToShortDateString()}, MembershipDate: {MembershipDate.ToShortDateString()}, IsActive: {IsActive}, Number of Books: {BorrowedBooks.Count}.";
        }
        public Member()
        {
            //MembershipDate = DateTime.Now;
            //ExpiaryDate = DateTime.Now.AddMonths(3);
            BorrowedBooks = new List<BorrowedBook>();
        }
    }
}
