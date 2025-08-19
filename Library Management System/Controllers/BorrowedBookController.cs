using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Library_Management_System.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Controllers
{
    public class BorrowedBookController : Controller
    {
        private readonly IBorrowedBooksRepository _borrowedBooksRepo;
        public BorrowedBookController(IBorrowedBooksRepository BorrowedBooksRepo)
        {
            _borrowedBooksRepo = BorrowedBooksRepo;

        }
        public IActionResult Index()
        {
            var borrowedBooks = _borrowedBooksRepo.GetAllWithIncludes();


            return View(borrowedBooks);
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
