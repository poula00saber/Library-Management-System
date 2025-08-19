using Library_Management_System.Models;

namespace Library_Management_System.Intefaces
{
    public interface IBorrowedBooksRepository : IGenericRepo<BorrowedBook>
    {

        IEnumerable<BorrowedBook> GetAllWithIncludes();
        IEnumerable<BorrowedBook> GetBooksBorrowedByMember(int memberId);

    }
}
