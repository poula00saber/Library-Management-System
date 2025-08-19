using Library_Management_System.Models;

namespace Library_Management_System.Intefaces
{
    public interface IBookRepository : IGenericRepo<Book>
    {
       IEnumerable<Book> GetAllBooksWithInclude();
    }
}
