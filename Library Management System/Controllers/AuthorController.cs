using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    //[ValidateAntiForgeryToken]
    public class AuthorController : Controller
    {
        private readonly IAuthorRepository _authorsRepo;
        public AuthorController(IAuthorRepository authorsRepo)
        {
            _authorsRepo = authorsRepo;
        }
        public IActionResult Index()
        {
            var authors = _authorsRepo.GetAllAuthorsWithInclude();
            return View(authors);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author author) {

            if (ModelState.IsValid)
            {
                _authorsRepo.Add(author);


                return RedirectToAction("Index");
            }

            return View(author);
        }
        // /Author/Details/{id}
        [HttpGet]
        public IActionResult Details(int? id, string viewName = "Details")
        {
            ViewData["msg"] = "This is ViewData";
            if (id == null)
                return BadRequest(); //400

            var authors= _authorsRepo.GetAllAuthorsWithInclude();
            var author = authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                return NotFound(); //404

            return View(viewName,author);
        }
        [HttpGet]
        public IActionResult Update(int? id)
        {
            // if (id == null)
            //     return BadRequest(); //400
            // var authors = _authorsRepo.GetAllAuthorsWithInclude();
            // var author = authors.FirstOrDefault(a => a.Id == id);
            // if (author == null)
            //     return NotFound(); //404
            // return View(author); 

            return Details(id, "Update");

        }

        [HttpPost]
        [ValidateAntiForgeryToken] // To prevent CSRF attacks (edit happens inside the website not outer place like postman)
        public IActionResult Update([FromRoute]int id ,Author author)
        {

            if (id != author.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {


                try
                {
                    _authorsRepo.Update(author);
                    return RedirectToAction("Index");

                }

                catch (Exception ex)
                {

                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(author);
        }

        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute]int id, Author author)
        {
            if (id != author.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _authorsRepo.Delete(author);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(author);
        }
       
    }
}
