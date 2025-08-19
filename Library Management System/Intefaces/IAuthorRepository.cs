using Library_Management_System.Models;

namespace Library_Management_System.Intefaces
{
    public interface IAuthorRepository : IGenericRepo<Author>
    {
        IEnumerable<Author> GetAllAuthorsWithInclude();
    }
}
