using Library_Management_System.Contexts;
using Library_Management_System.Intefaces;

namespace Library_Management_System.Repositories
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {

        private readonly LibraryDbContext _context;

        public GenericRepo(LibraryDbContext context)
        {
            _context = context;
        }

        public int Add(T entity)
        {
         _context.Set<T>().Add(entity);
            return _context.SaveChanges();
        }

        public int Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            return _context.SaveChanges();
        }

        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T GetById(int id)
        {
            return _context.Set<T>().Find(id) ?? throw new KeyNotFoundException($"Entity of type {typeof(T).Name} with ID {id} not found.");


        }

        public int Update(T entity)
        {
            _context.Set<T>().Update(entity);
            return _context.SaveChanges();
        }
    }
}
