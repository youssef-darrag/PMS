using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class DamageController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DamageController(ApplicationDbContext context) => _context = context;
        private bool HasRole(string allowed) => allowed.Split(',').Contains(HttpContext.Session.GetString("Role"));

        public IActionResult Index()
        {
            if (HasRole("Cleaner"))
                return RedirectToAction("Index", "Home");

            if (!HasRole("Pharmacist,Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var damages = _context.DamageRecords
                .Include(d => d.Product)
                .Include(d => d.ReportedBy)
                .Include(d => d.ApprovedBy)
                .OrderByDescending(d => d.DamageDate)
                .ToList();

            return View(damages);
        }

        [HttpGet]
        public IActionResult Report()
        {
            if (!HasRole("Pharmacist,Manager,Cleaner"))
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.Products = _context.Products.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Report(DamageRecord damage)
        {
            if (!HasRole("Pharmacist,Manager,Cleaner"))
                return RedirectToAction("AccessDenied", "Account");

            damage.DamageDate = DateTime.Now;
            damage.ReportedByUserId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var role = HttpContext.Session.GetString("Role");

            if (role == "Pharmacist" || role == "Manager")
            {
                damage.Status = "Approved";
                damage.ApprovedByUserId = damage.ReportedByUserId;

                var p = _context.Products.Find(damage.ProductId);

                if (p != null)
                    p.Stock -= damage.Quantity;
            }
            else
            {
                damage.Status = "Pending";
            }

            _context.DamageRecords.Add(damage);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Approve(int id)
        {
            if (!HasRole("Pharmacist,Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var damage = _context.DamageRecords.Find(id);

            if (damage != null && damage.Status == "Pending")
            {
                damage.Status = "Approved";
                damage.ApprovedByUserId = int.Parse(HttpContext.Session.GetString("UserId")!);

                var p = _context.Products.Find(damage.ProductId);

                if (p != null)
                    p.Stock -= damage.Quantity;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Reject(int id)
        {
            if (!HasRole("Pharmacist,Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var damage = _context.DamageRecords.Find(id);

            if (damage != null && damage.Status == "Pending")
            {
                damage.Status = "Rejected";
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
