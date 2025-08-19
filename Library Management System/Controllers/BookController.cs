using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepository _booksRepo;
        public BookController(IBookRepository booksRepo)
        {
            _booksRepo = booksRepo;

        }
        public IActionResult Index()
        {
            var Books = _booksRepo.GetAllBooksWithInclude();
            return View(Books);
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Update()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
        public IActionResult Delete()
        {
            return View();
        }
    }
}
