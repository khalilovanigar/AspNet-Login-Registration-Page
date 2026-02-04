using LoginAndRegister.Models.Concretes;
using LoginAndRegister.Models.ViewModels;
using LoginAndRegister.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginAndRegister.Controllers
{
    public class AccountController : Controller
    {

        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            bool existUser = Database.Users.Any(x => x.Email == vm.Email);
            if (existUser)
            {
                ModelState.AddModelError("Email", "Bu email artiq movcuddur");
                return View(vm);
            }

            User user = new User
            {
                Id = Database.Users.Count + 1,
                Name = vm.Name,
                Surname = vm.Surname,
                Email = vm.Email,
                Password = vm.Password
            };

            Database.Users.Add(user);

            return RedirectToAction("Login");
        }


        public IActionResult Login()
        {
            return View();
        }

  
        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            User user = Database.Users
                .FirstOrDefault(x => x.Email == vm.Email && x.Password == vm.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Email ve ya sifre yanlisdir");
                return View(vm);
            }

            return Content("Login Ugurla Bas Tutdu ✅");
        }
    }
}
