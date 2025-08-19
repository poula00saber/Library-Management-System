using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IGenericRepo<Category> _categoryRepo;
        public CategoryController(IGenericRepo<Category> CategoryRepo)
        {
            _categoryRepo = CategoryRepo;

        }
        public IActionResult Index()
        {
            var Categories= _categoryRepo.GetAll();
            return View(Categories);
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
