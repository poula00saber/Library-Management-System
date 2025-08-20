using Library_Management_System.Contexts;
using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Repositories
{
    public class BorrowedBooksRepository : GenericRepo<BorrowedBook>, IBorrowedBooksRepository
    {
        private readonly LibraryDbContext _context;
        public BorrowedBooksRepository(LibraryDbContext context) : base(context)
        {
            _context = context;
        }

        
        public IEnumerable<BorrowedBook> GetAllWithIncludes()
        {
            return _context.BorrowedBooks
                .Include(bb => bb.Book)     
                .Include(bb => bb.Member)   
                .ToList();
        }

        public IEnumerable<BorrowedBook> GetBooksBorrowedByMember(int memberId)
        {
            return _context.BorrowedBooks
           .Include(bb => bb.Book)
           .Where(bb => bb.MemberId == memberId.ToString() && !bb.IsReturned)
           .ToList();
        }

      
    }
}
