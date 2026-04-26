using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using EquipmentRental.Models.Account;
using EquipmentRental.Models.Home;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Controllers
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
            var role = HttpContext.Session.GetString("Role");

            if (role == "Admin")
            {
                var model = new AdminDashboardViewModel
                {
                    UsersCount = _context.Users.Count(),
                    EquipmentCount = _context.EquipmentItems.Count(),
                    RequestsCount = _context.RentalRequests.Count(),
                    PendingCount = _context.RentalRequests.Count(r => r.Status == "В изчакване")
                };

                return View("AdminDashboard", model);
            }

            return View("UserHome");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.UserName == model.UserName && u.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Грешно потребителско име или парола.";
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", _context.Roles.Find(user.RoleId).Name);

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        public IActionResult Register()
        {
            ViewBag.Roles = _context.Roles.ToList();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            var user = new User
            {
                UserName = model.UserName,
                Password = model.Password,
                FirstName = model.FirstName,
                LastName = model.LastName,
                RoleId = model.RoleId
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", _context.Roles.Find(model.RoleId).Name);

            return RedirectToAction("Index");
        }
    }
}
