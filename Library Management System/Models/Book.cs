using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library_Management_System.Models
{
    [Table("Books")]
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int PublishedYear { get; set; }
        public Category? Category { get; set; }
        public int CategoryId { get; set; }
        public Author? Author { get; set; }
        public int AuthorId { get; set; }
        public bool IsAvailable { get; set; } = true;
        public ICollection<BorrowedBook>? borrowedBooks{ get; set; }
    }
}
