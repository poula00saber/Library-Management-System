using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models
{
    public class Author
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "ERRORR")]
        [MaxLength( 100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        [MinLength(4,ErrorMessage = "Name must be at least 4 characters long.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Biography is requiredd.")]
        public string Biography { get; set; }  
        [Range(1900, 2100, ErrorMessage = "Birth year must be between 1900 and 2100.")]
        public int BirthYear{ get; set; }
        public ICollection<Book>? Books { get; set; } = new List<Book>();
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Biography:{Biography}, BirthYear: {BirthYear}, NumOfBooks{Books.Count}.";
        }
    }
}
