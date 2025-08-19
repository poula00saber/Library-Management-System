using Library_Management_System.Contexts;
using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Repositories
{
    public class BookRepository : GenericRepo<Book>, IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAllBooksWithInclude()
        {
            return _context.Books.Include(b => b.Category) 
                .Include(b => b.Author)
                .ToList(); 
        }
    }
}
