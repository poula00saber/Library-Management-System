using Library_Management_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Member> userManager;
        private readonly SignInManager<Member> signInManager;  
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(UserManager<Member> userManager, SignInManager<Member> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
        
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Member member= new Member();
                member.UserName = viewModel.Name;
                member.Email = viewModel.Email;
               member.PhoneNumber = viewModel.PhoneNumber;
                member.DateOfBirth = viewModel.DateOfBirth;


                IdentityResult result = await userManager.CreateAsync(member, viewModel.Password);
                if (result.Succeeded)
                {
                    // Optionally, assign a role to the user
                    await signInManager.SignInAsync(member, false);
                 //   await userManager.AddToRoleAsync(member, "User"); // Ensure the role exists
                    return RedirectToAction("Index", "Home");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Member? user = await userManager.FindByNameAsync(viewModel.Email);
                if (user != null)
                {
                    bool found = await userManager.CheckPasswordAsync(user, viewModel.Password);
                    if (found)
                    {
                        await signInManager.PasswordSignInAsync(user, viewModel.Password, viewModel.RememberMe, false);
                        return RedirectToAction("Index", "Home");
                    }

                    ModelState.AddModelError("password", "password is incorrect.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "User not found.");
                }
            }
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

    }
}
