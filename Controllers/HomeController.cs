using System.Diagnostics;
using AdminDashboardUi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminDashboardUi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
		public HomeController(ApplicationDbContext context)
        {
            _context = context;
		}
        public IActionResult Index()
        {
            return View();
        }


		public IActionResult Registration()
		{
			return View();
		}
		public IActionResult Dashboard()
        {
            var data =_context.Products.ToList();   
			return View(data);
		}
		public IActionResult PasswordIncorrect()
		{
			return View();
		}

		public IActionResult ExistingUser()
		{
			return View();
		}

		public IActionResult RegisterUser(string username, string email,string password,string confirmPassword)
        {
            if(confirmPassword != password)
            {
                ViewBag.ErrorMessage = "Passwords do not match.";
                return View("PasswordIncorrect");
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Name == username && u.Email == email);
            if (existingUser != null)
            {
                return View("ExistingUser");
            }
          
            _context.Users.Add(new Users
            {
                Name = username,
                Email = email,
                password = password,
                Role= "User"
			});
            _context.SaveChanges();

			return RedirectToAction("Index");
		}

        [HttpPost]
        public IActionResult Login(string username,string password)
        {
          var user=  _context.Users.FirstOrDefault(u => u.Name == username && u.password == password);
            if (user != null)
            {
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View("Index");
			}
		}
	}
}
