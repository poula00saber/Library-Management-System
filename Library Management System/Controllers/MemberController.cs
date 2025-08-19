using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class MemberController : Controller
    {
        private readonly IGenericRepo<Member> _membersRepo;
        public MemberController(IGenericRepo<Member> MembersRepo)
        {
            _membersRepo = MembersRepo;

        }
        public IActionResult Index()
        {
            var members= _membersRepo.GetAll();
            return View(members);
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
