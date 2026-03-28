using Microsoft.AspNetCore.Mvc;
using Repository.Repos;
using Lmms.View_Models;

namespace mvc1.Controllers
{
    public class UserController : Controller
    {
        private readonly UserRepository _userRepo;

        public UserController(UserRepository userRepo)
        {
            _userRepo = userRepo;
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
        public async Task<IActionResult> Register(RegisterVM viewModel)
        {
            if (ModelState.IsValid)
            {
                var res = await _userRepo.Register(viewModel);
                if (res.Succeeded)
                {
                    return RedirectToAction("login");
                }
                else
                {
                    foreach (var item in res.Errors)
                    {
                        ModelState.AddModelError("all", item.Description);
                    }
                    return View(viewModel);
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
        public async Task<IActionResult> Login(LoginVM viewModel)
        {
            if (ModelState.IsValid)
            {
                var res = await _userRepo.Login(viewModel);
                if (res.Succeeded)
                {
                    return RedirectToAction("index", "Book");
                }
                else
                {
                    if (res.IsLockedOut) ModelState.AddModelError("all", "try again later");
                    else if (res.IsNotAllowed) ModelState.AddModelError("all", "Incorrect Email or Password!");
                    return View(viewModel);
                }
            }


            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _userRepo.Logout(); 
            return RedirectToAction("Login", "User");
        }
    }
}
