using Library_Management_System.Contexts;
using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Repositories
{
    public class AuthorRepository : GenericRepo<Author>, IAuthorRepository
    {
        private readonly LibraryDbContext _context;
        public AuthorRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }
        public IEnumerable<Author> GetAllAuthorsWithInclude()
        {
            return _context.Authors
                .Include(a => a.Books) 
                .ToList();
        }
    }
}
