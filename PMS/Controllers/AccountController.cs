using Microsoft.AspNetCore.Mvc;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserId") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == password && u.IsActive);

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.UserId.ToString());
                HttpContext.Session.SetString("Role", user.Role);
                HttpContext.Session.SetString("FullName", user.FullName);
                user.LastLogin = DateTime.Now;
                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "اسم المستخدم أو كلمة المرور غير صحيحة";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();

        private bool IsManager() => HttpContext.Session.GetString("Role") == "Manager";

        public IActionResult Index()
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var users = _context.Users.ToList();

            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Create(User user, string password)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                if (_context.Users.Any(u => u.Username == user.Username))
                {
                    ModelState.AddModelError("Username", "اسم المستخدم موجود بالفعل");
                    return View(user);
                }

                user.PasswordHash = password;
                user.IsActive = true;

                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(user);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User user, string? newPassword)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var existing = _context.Users.Find(user.UserId);

            if (existing == null)
                return NotFound();

            existing.FullName = user.FullName;
            existing.Role = user.Role;
            existing.IsActive = user.IsActive;
            existing.Shift = user.Shift;

            if (!string.IsNullOrEmpty(newPassword))
                existing.PasswordHash = newPassword;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var user = _context.Users.Find(id);

            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}