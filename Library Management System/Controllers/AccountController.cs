using Library_Management_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;  
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, RoleManager<IdentityRole> roleManager)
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
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Register(Member member)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        IdentityUser identityUser = new IdentityUser();
        //        identityUser.UserName = member.Name;
        //        identityUser.Email = member.Email; 


        //        IdentityResult result= await userManager.CreateAsync(identityUser, member.Pass);
        //        if (result.Succeeded)
        //        {
        //            // Optionally, assign a role to the user
        //            if (!await roleManager.RoleExistsAsync("User"))
        //            {
        //                await roleManager.CreateAsync(new IdentityRole("User"));
        //            }
        //            await userManager.AddToRoleAsync(user, "User");
                    
        //            return RedirectToAction("Index", "Home");
        //        }
        //        foreach (var error in result.Errors)
        //        {
        //            ModelState.AddModelError(string.Empty, error.Description);
        //        }
        //    }
        //    return View(user);
        //}

    }
}
