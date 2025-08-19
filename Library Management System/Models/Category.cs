    namespace Library_Management_System.Models
    {   
        public class Category
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public ICollection<Book>? Books { get; set; } = new List<Book>();

            public override string ToString()
            {
                return $"Id: {Id}, Name: {Name}, Description: {Description}, NumOfBooks: {Books.Count}.";
            }
        }
    }
