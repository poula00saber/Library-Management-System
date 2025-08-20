namespace Library_Management_System.Models
{
    public class BorrowedBook
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public string? MemberId { get; set; }

        public Book? Book { get; set; }
        public Member? Member { get; set; }
        public DateTime BorrowDate { get; set; } //= DateTime.Now;
        public DateTime? ReturnDate { get; set; } = null;
        public bool IsReturned { get; set; } = false;
    }
}
